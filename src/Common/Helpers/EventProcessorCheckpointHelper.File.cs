using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Threading;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
#if NETFRAMEWORK
using Microsoft.ServiceBus.Messaging;
#else
using Lease = ServiceBusExplorer.Helpers.PartitionCheckpoint;
#endif

namespace ServiceBusExplorer.Helpers
{
    public sealed class AmbiguousCheckpointException : IOException
    {
        internal AmbiguousCheckpointException()
            : base("The checkpoint file has conflicting records at the same sequence number. " +
                   "Stop other readers, back up the file, and reconcile it against the last confirmed position before retrying.")
        {
        }
    }

    public partial class EventProcessorCheckpointHelper
    {
        private static byte[] ReadFile(string path)
        {
            try
            {
                // A reader can finish reading the old file while a writer replaces it atomically.
                using (var file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete))
                using (var stream = new MemoryStream())
                {
                    file.CopyTo(stream);
                    return stream.ToArray();
                }
            }
            catch (FileNotFoundException) { return null; }
            catch (DirectoryNotFoundException) { return null; }
        }

#if NETFRAMEWORK
        // Preserve fields the released Lease type does not know about when Framework rewrites the file.
        private sealed class StoredLease : Lease
        {
            [JsonExtensionData]
            public IDictionary<string, Newtonsoft.Json.Linq.JToken> Extra { get; set; }
        }

        private sealed class LeaseConverter : Newtonsoft.Json.Converters.CustomCreationConverter<Lease>
        {
            public override Lease Create(Type objectType) => new StoredLease();
        }
#endif

        private static List<EventProcessorCheckpointInfo> ParseCheckpoints(byte[] fileBytes, out bool changed)
        {
            var loaded = new List<EventProcessorCheckpointInfo>();
            if (fileBytes != null)
            {
                var serializer = JsonSerializer.CreateDefault(new JsonSerializerSettings
                {
                    DateParseHandling = DateParseHandling.None,
                    CheckAdditionalContent = true
                });
#if NETFRAMEWORK
                serializer.Converters.Add(new LeaseConverter());
#endif
                using (var stream = new MemoryStream(fileBytes, writable: false))
                using (var reader = new StreamReader(stream))
                using (var json = new JsonTextReader(reader) { DateParseHandling = DateParseHandling.None })
                    loaded = serializer.Deserialize<List<EventProcessorCheckpointInfo>>(json) ?? new List<EventProcessorCheckpointInfo>();
            }
            changed = false;
            foreach (var item in loaded)
            {
                if (item == null) { changed = true; continue; }
                // Validate every candidate before duplicate resolution can hide a conflicting lease.
                ValidateLeases(item.Leases);
                var normalized = EventHubCheckpointIdentity.NormalizeStoredNamespace(item.Namespace);
                changed |= normalized != item.Namespace || normalized == null;
                item.Namespace = normalized;
            }
            var groups = loaded.Where(item => item?.Namespace != null).GroupBy(GroupKey).ToList();
            // Never silently choose between previously distinct case variants in one file.
            if (groups.Any(group => group.Select(item => item.EventHub).Distinct(StringComparer.Ordinal).Skip(1).Any()))
                throw new IOException("Checkpoint hub names differ only by case. Reconcile the entries before reloading.");
            return groups.Select(group => new EventProcessorCheckpointInfo
                {
                    Namespace = group.First().Namespace,
                    EventHub = group.First().EventHub,
                    ConsumerGroup = group.First().ConsumerGroup,
                    Leases = group.SelectMany(item => item.Leases ?? new Dictionary<string, Lease>())
                        .Where(pair => pair.Value != null)
                        .GroupBy(pair => pair.Key, pair => pair.Value)
                        .ToDictionary(partition => partition.Key, SelectNewestLease)
                }).ToList();
        }

        private static Lease SelectNewestLease(IEnumerable<Lease> leases)
        {
            // Only a tie at the maximum matters. Older records cannot determine where we resume.
            var highestSequence = leases.Max(lease => lease.SequenceNumber);
            using (var newest = leases.Where(lease => lease.SequenceNumber == highestSequence).GetEnumerator())
            {
                newest.MoveNext();
                var selected = newest.Current;
                if (!newest.MoveNext()) return selected;

                // Compare the typed leases, with partition IDs already normalized from their keys.
                // Object property order is immaterial; array order and extension data are retained.
                var selectedObject = JObject.FromObject(selected);
                do
                {
                    if (!JToken.DeepEquals(selectedObject, JObject.FromObject(newest.Current)))
                        throw new AmbiguousCheckpointException();
                } while (newest.MoveNext());
                return selected;
            }
        }

        internal static byte[] SaveSnapshot(string path, byte[] bytes, byte[] expectedHash,
            Func<byte[], byte[]> reconcile = null)
        {
            using (AcquireWriterLock(path))
                return SaveSnapshotUnderLock(path, bytes, expectedHash, reconcile);
        }

        private static byte[] SaveSnapshotUnderLock(string path, byte[] bytes, byte[] expectedHash,
            Func<byte[], byte[]> reconcile, Action<byte[]> validate = null)
        {
            var existing = ReadFile(path);
            validate?.Invoke(existing);
            var currentHash = Hash(existing);
            var toSave = bytes;
            if (existing == null ? expectedHash != null : expectedHash == null || !currentHash.SequenceEqual(expectedHash))
            {
                if (existing == null || reconcile == null)
                    throw new IOException("The checkpoint file changed since it was opened. Reload it before saving.");
                toSave = reconcile(existing);
            }
            if (existing != null && existing.SequenceEqual(toSave)) return currentHash;
            ReplaceSnapshot(path, toSave, existing);
            return Hash(toSave);
        }

        private static FileStream AcquireWriterLock(string path)
        {
            // Create a separate lock across Windows sessions, unaffected by atomic replacement.
            // Never change permissions or open an existing file for deletion.
            const int sharingViolation = 32, fileExists = 80, alreadyExists = 183;
            var timer = Stopwatch.StartNew();
            while (true)
            {
                try
                {
                    return new FileStream(path + ".lock", FileMode.CreateNew, FileAccess.ReadWrite,
                        FileShare.None, 1, FileOptions.DeleteOnClose);
                }
                catch (IOException ex) when ((ex.HResult & 0xffff) is sharingViolation or fileExists or alreadyExists &&
                    timer.Elapsed < TimeSpan.FromSeconds(2))
                {
                    Thread.Sleep(25);
                }
            }
        }

        private static void ReplaceSnapshot(string path, byte[] bytes, byte[] expected)
        {
            var temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                File.WriteAllBytes(temp, bytes);
                if (expected != null)
                {
                    // The sidecar lock protects cooperating writers. Check again after writing the
                    // temp file to catch external edits; it cannot make an uncooperative writer atomic.
                    var latest = ReadFile(path);
                    if (latest == null || !latest.SequenceEqual(expected))
                        throw new IOException("The checkpoint file changed while saving. Reload it before trying again.");
                    File.Replace(temp, path, null);
                }
                else File.Move(temp, path);
            }
            finally
            {
                if (File.Exists(temp)) File.Delete(temp);
            }
        }

        private static byte[] Hash(byte[] bytes)
        {
            if (bytes == null) return null;
            using (var sha = SHA256.Create()) return sha.ComputeHash(bytes);
        }
    }
}
