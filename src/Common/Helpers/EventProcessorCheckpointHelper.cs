#region Copyright
//=======================================================================================
// Microsoft Azure Customer Advisory Team
//
// This sample is supplemental to the technical guidance published on my personal
// blog at http://blogs.msdn.com/b/paolos/.
//
// Author: Paolo Salvatori
//=======================================================================================
// Copyright (c) Microsoft Corporation. All rights reserved.
//
// LICENSED UNDER THE APACHE LICENSE, VERSION 2.0 (THE "LICENSE"); YOU MAY NOT USE THESE
// FILES EXCEPT IN COMPLIANCE WITH THE LICENSE. YOU MAY OBTAIN A COPY OF THE LICENSE AT
// http://www.apache.org/licenses/LICENSE-2.0
// UNLESS REQUIRED BY APPLICABLE LAW OR AGREED TO IN WRITING, SOFTWARE DISTRIBUTED UNDER THE
// LICENSE IS DISTRIBUTED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
// KIND, EITHER EXPRESS OR IMPLIED. SEE THE LICENSE FOR THE SPECIFIC LANGUAGE GOVERNING
// PERMISSIONS AND LIMITATIONS UNDER THE LICENSE.
//=======================================================================================
#endregion

#region Using Directives

using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using ServiceBusExplorer.Utilities.Helpers;
#if NETFRAMEWORK
using Microsoft.ServiceBus.Messaging;
using EventPosition = Azure.Messaging.EventHubs.Consumer.EventPosition;
#else
using Lease = ServiceBusExplorer.Helpers.PartitionCheckpoint;
#endif
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

#endregion

namespace ServiceBusExplorer.Helpers
{
    public partial class EventProcessorCheckpointHelper
    {
        #region Private Constants
        //***************************
        // Constants
        //***************************
        private const string FileName = "EventHubPartitionCheckpoints.json";
        // Hyphens are valid in each identity component. Length prefixes keep tuples distinct.
        private static string Key(string ns, string hub, string group) =>
            string.Concat(ns?.Length ?? -1, ":", ns, hub?.Length ?? -1, ":", hub?.ToLowerInvariant(), group);

        #endregion

        #region Private Static Fields
        // A reload must not replace pending changes while a save waits for another process.
        // When both locks are needed, always acquire the persistence gate before the map.
        private static readonly object persistenceGate = new object();
        private static readonly Dictionary<string, EventProcessorCheckpointInfo> mapDictionary = new Dictionary<string, EventProcessorCheckpointInfo>();
        private static string filePath = Path.Combine(DesktopPackage.IsPackaged
            ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Service Bus Explorer")
            : Environment.CurrentDirectory, FileName);
        private static List<EventProcessorCheckpointInfo> itemList;
        private static bool canWriteCheckpoints;
        private static bool pendingSanitizedWrite;
        private static byte[] lastReadHash;
        // Leases are mutable. Keep the original values independently for three-way comparisons.
        private static Dictionary<(string Group, string Partition), string> lastReadLeases;
        // A group can exist on disk without any leases.
        private static HashSet<string> lastReadGroups;
        // Framework can stage batches now and save them only on application close.
        // A changed alias must not escape the reader's comparison at that later write.
        private static Dictionary<(string Group, string Partition), ReaderCheckpoint> pendingReaderChecks =
            new Dictionary<(string Group, string Partition), ReaderCheckpoint>();
        #endregion

        #region Public Static Methods
        /// <summary>
        /// Reads the checkpoints for event hub partitions from a JSON file in the current directory.
        /// </summary>
        public static void ReadCheckpoints()
        {
            lock (persistenceGate)
            lock (mapDictionary)
                ReadCheckpointsUnderLock(requireExistingFile: false);
        }

        private static void ReadCheckpointsUnderLock(bool requireExistingFile)
        {
            // An unreadable file must never authorize a write. A merge conflict leaves
            // the previous snapshot and its original comparison values intact.
            var writable = canWriteCheckpoints;
            canWriteCheckpoints = false;
            var bytes = ReadFile(filePath);
            if (requireExistingFile && bytes == null)
                throw new IOException("The checkpoint file disappeared since it was opened.");
            var loaded = ParseCheckpoints(bytes, out var changed);
            var diskGroups = new HashSet<string>(loaded.Select(GroupKey));
            var stale = StalePendingKeys(CaptureLeases(loaded.ToDictionary(GroupKey)));
            ApplyLocalChanges(loaded, out var conflicts, out var disk, stale);
            if (conflicts)
            {
                canWriteCheckpoints = writable;
                throw new IOException("A partition checkpoint changed in another session. Reconcile the pending change before reloading.");
            }
            InstallSnapshot(loaded, Hash(bytes), disk, diskGroups);
            pendingSanitizedWrite = changed;
            canWriteCheckpoints = true;
            if (stale.Count != 0)
            {
                foreach (var key in stale) pendingReaderChecks.Remove(key);
                // Only superseded reader edits are discarded; unrelated pending edits survive.
                throw new StaleCheckpointException();
            }
        }

        // The dictionary key is authoritative for older files that omit the embedded ID.
        // Never let a conflicting ID redirect an update to another partition.
        private static Lease ValidateLease(string partitionId, Lease lease)
        {
            if (lease == null) return null;
            if (string.IsNullOrWhiteSpace(partitionId) || (lease.PartitionId != null && lease.PartitionId != partitionId))
                throw new IOException("A checkpoint partition ID does not match its dictionary key.");
            lease.PartitionId ??= partitionId;
            return lease;
        }

        private static void ValidateLeases(Dictionary<string, Lease> leases)
        {
            if (leases == null) return;
            foreach (var pair in leases) ValidateLease(pair.Key, pair.Value);
        }

        private static string GroupKey(EventProcessorCheckpointInfo item) =>
            Key(item.Namespace, item.EventHub, item.ConsumerGroup);

        private static void InstallSnapshot(List<EventProcessorCheckpointInfo> items, byte[] hash,
            Dictionary<(string Group, string Partition), string> disk = null, HashSet<string> diskGroups = null)
        {
            mapDictionary.Clear();
            itemList = items;
            foreach (var item in items)
                mapDictionary.Add(Key(item.Namespace, item.EventHub, item.ConsumerGroup), item);
            lastReadHash = hash;
            // A reload may include unsaved edits. Only the disk values are a new baseline.
            lastReadLeases = disk ?? CaptureLeases(mapDictionary);
            lastReadGroups = diskGroups ?? new HashSet<string>(mapDictionary.Keys);
        }

        private static Dictionary<(string Group, string Partition), string> CaptureLeases(
            Dictionary<string, EventProcessorCheckpointInfo> groups) =>
            groups.SelectMany(group => group.Value.Leases.Select(pair =>
                (Key: (group.Key, pair.Key), Value: Fingerprint(ValidateLease(pair.Key, pair.Value)))))
                .ToDictionary(pair => pair.Key, pair => pair.Value);

        /// <summary>
        /// Writes the checkpoints for event hub partitions to a JSON file in the current directory.
        /// </summary>
        public static void WriteCheckpoints() => SaveChanges(null, null);

        public static void WriteCheckpointsOnClose()
        {
            lock (persistenceGate)
            {
                lock (mapDictionary)
                {
                    if (!canWriteCheckpoints && itemList != null)
                    {
                        // Retry a failed refresh against the original baseline. Never turn
                        // memory-only leases or a vanished file into permission to overwrite.
                        if (lastReadLeases == null)
                            throw new IOException("The checkpoint file could not be loaded safely.");
                        ReadCheckpointsUnderLock(requireExistingFile: lastReadHash != null);
                    }
                }
                WriteCheckpoints();
            }
        }

        private static void SaveChanges(string stagedGroup, Lease staged, ReaderCheckpoint reader = null)
        {
            lock (persistenceGate)
            {
                lock (mapDictionary)
                    if (staged == null && !CanSave()) return;

                if (Directory.Exists(filePath)) throw new IOException("The checkpoint path is a directory.");
                if (DesktopPackage.IsPackaged)
                    Directory.CreateDirectory(Path.GetDirectoryName(filePath));

                // Lease operations can continue during lock-file contention. Capture only
                // after acquiring the file lock, then reconcile and install under the map lock.
                using (AcquireWriterLock(filePath))
                lock (mapDictionary)
                {
                    if (staged == null && !CanSave()) return;
                    if (staged != null && !IsStillPending(stagedGroup, staged))
                        throw new IOException("The pending checkpoint changed before saving.");
                    if (reader != null && !reader.MapMatches(staged))
                        throw new StaleCheckpointException();
                    if (pendingReaderChecks != null && pendingReaderChecks.Values.Any(check => !check.MapMatches()))
                        throw new StaleCheckpointException();
                    // Public getters expose mutable leases. Recheck before serializing even on the unchanged-file path.
                    foreach (var item in itemList) ValidateLeases(item.Leases);
                    WriteFileUnderLock(filePath, JsonSerializerHelper.Serialize(itemList, Formatting.Indented), stagedGroup, staged, reader);
                    pendingSanitizedWrite = false;
                }
            }
        }

        private static bool IsStillPending(string key, Lease staged) =>
            mapDictionary.TryGetValue(key, out var group) &&
            group.Leases.TryGetValue(staged.PartitionId, out var pending) && ReferenceEquals(pending, staged);

        // The interactive reader must only resume past a durable Advance. Stage a separate
        // lease and undo just that change on failure, leaving other pending edits alone.
        internal static void WriteCheckpoint(string ns, string hub, string group, Lease next, string fullHost = null)
        {
            var reader = CaptureReaderCheckpoint(fullHost ?? ns, fullHost == ns ? null : ns, hub, group, next.PartitionId);
            if (reader.SelectNamespace(fullHost != null && fullHost != ns ? LegacyCheckpointChoice.UseLegacy : LegacyCheckpointChoice.UseExactHost) != ns)
                throw new StaleCheckpointException();
            WriteCheckpoint(reader, next);
        }

        private static void WriteCheckpoint(ReaderCheckpoint reader, Lease next)
        {
            var ns = reader.Namespace;
            var hub = reader.Hub;
            var group = reader.ConsumerGroup;
            lock (persistenceGate)
            {
                var partition = next.PartitionId;
                var key = Key(ns, hub, group);
                EventProcessorCheckpointInfo createdGroup = null;
                Lease previous = null;
                lock (mapDictionary)
                {
                    if (!canWriteCheckpoints) throw new IOException("Read the checkpoint file before advancing.");
                    reader.Validate(next);
                    mapDictionary.TryGetValue(key, out var existing);
                    existing?.Leases?.TryGetValue(partition, out previous);
                    SetLease(ns, hub, group, partition, next);
                    if (existing == null) mapDictionary.TryGetValue(key, out createdGroup);
                }
                try
                {
                    SaveChanges(key, next, reader);
                    reader.AcceptCommitted(next);
                }
                catch
                {
                    lock (mapDictionary)
                    {
                        if (ReferenceEquals(GetLease(ns, hub, group, partition), next))
                        {
                            SetLease(ns, hub, group, partition, previous);
                            // Other writers can add partitions or replace the group during the save.
                            if (createdGroup?.Leases.Count == 0 && ReferenceEquals(mapDictionary[key], createdGroup))
                                SetLease(ns, hub, group, null);
                        }
                    }
                    throw;
                }
            }
        }

        private static bool CanSave() => canWriteCheckpoints && itemList != null &&
            (itemList.Count != 0 || pendingSanitizedWrite || lastReadHash != null);

        public static string GetCheckpointNamespace(string host, string legacyName, string eventHub, string consumerGroup, string partitionId)
        {
            lock (mapDictionary)
            {
                return EventHubCheckpointIdentity.SelectNamespace(host, legacyName, name =>
                    FindLease(Key(name, eventHub, consumerGroup), partitionId)?.SequenceNumber);
            }
        }

        // Preserve the API used by the released Framework checkpoint chooser.
        public static string SelectCheckpointNamespace(string host, string legacyName, string eventHub, string consumerGroup, string partitionId) =>
            GetCheckpointNamespace(host, legacyName, eventHub, consumerGroup, partitionId);

        public static ReaderCheckpoint CaptureReaderCheckpoint(string host, string legacyName, string hub, string group, string partitionId)
        {
            lock (mapDictionary)
                return new ReaderCheckpoint(host, legacyName, hub, group, partitionId);
        }

        public static Dictionary<string, ReaderCheckpoint> CaptureReaderCheckpoints(string host, string legacyName, string hub, string group, IEnumerable<string> partitions)
        {
            lock (mapDictionary)
                return partitions.ToDictionary(id => id, id => new ReaderCheckpoint(host, legacyName, hub, group, id));
        }

        // Property order is not significant, but array order and all extension fields are.
        private static string Fingerprint(Lease lease) => lease == null ? null : NormalizeToken(JObject.FromObject(lease)).ToString(Formatting.None);
        private static JToken NormalizeToken(JToken token)
        {
            if (token is JObject obj)
                return new JObject(obj.Properties().OrderBy(property => property.Name, StringComparer.Ordinal)
                    .Select(property => new JProperty(property.Name, NormalizeToken(property.Value))));
            if (token is JArray array)
                return new JArray(array.Select(NormalizeToken));
            return token.DeepClone();
        }

        private static string DiskFingerprint(Dictionary<(string Group, string Partition), string> snapshot, string key, string partition) =>
            key != null && snapshot != null && snapshot.TryGetValue((key, partition), out var value) ? value : null;

        // Captured before asking the operator. Each reader owns its snapshot; even a reload
        // by another reader must not authorize an older pending checkpoint.
        public sealed class ReaderCheckpoint
        {
            private readonly string host, legacyName, partition;
            private readonly string hostKey, legacyKey;
            private string hostExpected, legacyExpected;
            private string diskHost, diskLegacy;
            private readonly string candidate;
            public string Namespace { get; private set; }
            internal string Hub { get; }
            internal string ConsumerGroup { get; }
            public string Candidate => candidate;
            private string SelectedKey => Namespace == host ? hostKey : legacyKey;

            internal ReaderCheckpoint(string host, string legacyName, string hub, string group, string partition)
            {
                this.host = host;
                Hub = hub;
                ConsumerGroup = group;
                this.partition = partition;
                hostKey = Key(host, hub, group);
                if (!string.IsNullOrWhiteSpace(legacyName) && host != null &&
                    host.StartsWith(legacyName + ".", StringComparison.OrdinalIgnoreCase))
                {
                    this.legacyName = legacyName;
                    legacyKey = Key(legacyName, hub, group);
                }
                var exact = FindLease(hostKey, partition);
                var legacy = legacyKey == null ? null : FindLease(legacyKey, partition);
                hostExpected = Fingerprint(exact);
                legacyExpected = Fingerprint(legacy);
                diskHost = DiskFingerprint(lastReadLeases, hostKey, partition);
                diskLegacy = DiskFingerprint(lastReadLeases, legacyKey, partition);
                candidate = EventHubCheckpointIdentity.SelectNamespace(host, this.legacyName,
                    name => name == host ? exact?.SequenceNumber : legacy?.SequenceNumber);
            }

            public string SelectNamespace(LegacyCheckpointChoice choice)
            {
                lock (mapDictionary)
                {
                    if (choice == LegacyCheckpointChoice.Cancel) return null;
                    if (!MapMatches()) throw new StaleCheckpointException();
                    Namespace = choice == LegacyCheckpointChoice.UseLegacy ? candidate : host;
                    return Namespace;
                }
            }

            // Recheck both entries, including the absence of a previously missing entry.
            // An older exact-host entry that was present before confirmation is not a conflict.
            internal bool MapMatches(Lease staged = null)
            {
                var expectedHost = staged != null && Namespace == host ? Fingerprint(staged) : hostExpected;
                var expectedLegacy = staged != null && Namespace != host ? Fingerprint(staged) : legacyExpected;
                return Fingerprint(FindLease(hostKey, partition)) == expectedHost &&
                    (legacyKey == null || Fingerprint(FindLease(legacyKey, partition)) == expectedLegacy);
            }

            internal bool DiskMatches(Dictionary<(string Group, string Partition), string> disk) =>
                DiskFingerprint(disk, hostKey, partition) == diskHost &&
                (legacyKey == null || DiskFingerprint(disk, legacyKey, partition) == diskLegacy);

            public void ValidateSelection(bool refreshFromFile)
            {
                if (refreshFromFile) ReadCheckpoints();
                lock (mapDictionary)
                {
                    if (Namespace == null || !MapMatches() || !DiskMatches(lastReadLeases))
                        throw new StaleCheckpointException();
                }
            }

            internal Lease Position()
            {
                lock (mapDictionary)
                {
                    if (Namespace == null || !MapMatches()) throw new StaleCheckpointException();
                    return FindLease(SelectedKey, partition) ?? GetDefaultLease(partition);
                }
            }

            internal void Validate(Lease next)
            {
                if (Namespace == null || !MapMatches() || !DiskMatches(lastReadLeases))
                    throw new StaleCheckpointException();
                ValidateLease(partition, next);
            }

            private void Accept(Lease next)
            {
                if (Namespace == host) hostExpected = Fingerprint(next);
                else legacyExpected = Fingerprint(next);
            }

            internal void AcceptCommitted(Lease next)
            {
                lock (mapDictionary)
                {
                    Accept(next);
                    AcceptDisk(lastReadLeases);
                }
            }

            internal void AcceptDisk(Dictionary<(string Group, string Partition), string> disk)
            {
                diskHost = DiskFingerprint(disk, hostKey, partition);
                diskLegacy = DiskFingerprint(disk, legacyKey, partition);
            }

            internal void Persist(Lease next) => WriteCheckpoint(this, next);

#if NETFRAMEWORK
            public (EventPosition StartingPosition, Func<Lease, Task> CheckpointAsync) OpenFrameworkReader()
            {
                lock (mapDictionary)
                {
                    var initial = Position();
                    Task Advance(Lease next)
                    {
                        lock (persistenceGate)
                        lock (mapDictionary)
                        {
                            Validate(next);
                            // A file change can occur before any other listener refreshes the map.
                            if (canWriteCheckpoints && !DiskMatches(CaptureLeases(ParseCheckpoints(ReadFile(filePath), out _).ToDictionary(GroupKey))))
                                throw new StaleCheckpointException();
                            StageCheckpoint(Namespace, Hub, ConsumerGroup, next, next.Offset);
                            Accept(FindLease(SelectedKey, partition));
                            if (pendingReaderChecks == null)
                                pendingReaderChecks = new Dictionary<(string Group, string Partition), ReaderCheckpoint>();
                            pendingReaderChecks[(SelectedKey, partition)] = this;
                            return Task.CompletedTask;
                        }
                    }
                    return (EventHubCheckpointIdentity.ResumeAfter(initial), Advance);
                }
            }
#endif
        }

        private static HashSet<(string Group, string Partition)> StalePendingKeys(Dictionary<(string Group, string Partition), string> disk) =>
            pendingReaderChecks == null
                ? new HashSet<(string Group, string Partition)>()
                : new HashSet<(string Group, string Partition)>(pendingReaderChecks.Where(pair =>
                    !pair.Value.DiskMatches(disk) || !pair.Value.MapMatches()).Select(pair => pair.Key));

        // Requires the map lock. A missing entry is distinct from a stored default lease.
        private static Lease FindLease(string key, string partitionId) =>
            mapDictionary.TryGetValue(key, out var item) && item.Leases.TryGetValue(partitionId, out var lease)
                ? ValidateLease(partitionId, lease) : null;

        /// <summary>
        /// Gets the Leases, if any persisted to file, for an event hub partitions in the current namespace.
        /// </summary>
        /// <param name="ns">Namespace name.</param>
        /// <param name="eventHub">Event hub name.</param>
        /// <param name="consumerGroup"></param>
        /// <returns>The in-memory or persisted lease for the event hub partition.</returns>
        public static Dictionary<string, Lease> GetLease(string ns, string eventHub, string consumerGroup)
        {
            lock (mapDictionary)
            {
                if (string.IsNullOrWhiteSpace(ns) ||
                    string.IsNullOrWhiteSpace(eventHub) ||
                    string.IsNullOrWhiteSpace(consumerGroup))
                {
                    return null;
                }
                var key = Key(ns, eventHub, consumerGroup);
                if (!mapDictionary.TryGetValue(key, out var item)) return null;
                ValidateLeases(item.Leases);
                return item.Leases;
            }
        }

        /// <summary>
        /// Gets the Lease, if any persisted to file, for an event hub partition in the current namespace.
        /// </summary>
        /// <param name="ns">Namespace name.</param>
        /// <param name="eventHub">Event hub name.</param>
        /// <param name="consumerGroup">Consumer group</param>
        /// <param name="partitionId">Partition Id.</param>
        /// <returns>The in-memory or persisted lease for the event hub partition.</returns>
        public static Lease GetLease(string ns, string eventHub, string consumerGroup, string partitionId)
        {
            lock (mapDictionary)
            {
                if (string.IsNullOrWhiteSpace(ns) ||
                    string.IsNullOrWhiteSpace(eventHub) ||
                    string.IsNullOrWhiteSpace(consumerGroup) ||
                    string.IsNullOrWhiteSpace(partitionId))
                {
                    return null;
                }
                return FindLease(Key(ns, eventHub, consumerGroup), partitionId) ?? GetDefaultLease(partitionId);
            }
        }

        /// <summary>
        /// Replaces a consumer group's checkpoint leases. A null dictionary removes the
        /// group record. An empty dictionary keeps the group without any leases.
        /// </summary>
        /// <param name="ns">Namespace name.</param>
        /// <param name="eventHub">Event hub name.</param>
        /// <param name="consumerGroup">Consumer group</param>
        /// <param name="leases">A dictionary of partition leases.</param>
        public static void SetLease(string ns, string eventHub, string consumerGroup, Dictionary<string, Lease> leases)
        {
            lock (mapDictionary)
            {
                if (string.IsNullOrWhiteSpace(ns) ||
                    string.IsNullOrWhiteSpace(eventHub) ||
                    string.IsNullOrWhiteSpace(consumerGroup))
                {
                    return;
                }
                ValidateLeases(leases);
                var key = Key(ns, eventHub, consumerGroup);
                if (mapDictionary.ContainsKey(key))
                {
                    if (leases != null)
                    {
                        mapDictionary[key].Leases = leases;
                    }
                    else
                    {
                        lock (mapDictionary)
                        {
                            itemList.RemoveAll(item => ReferenceEquals(item, mapDictionary[key]));
                            mapDictionary.Remove(key);
                        }
                    }
                }
                else
                {
                    if (leases == null)
                    {
                        return;
                    }

                    var item = new EventProcessorCheckpointInfo
                    {
                        Namespace = ns,
                        EventHub = eventHub,
                        ConsumerGroup =  consumerGroup,
                        Leases = leases
                    };
                    lock (mapDictionary)
                    {
                        // In-memory checkpointing also works when file persistence is disabled.
                        // This does not authorize writing a file that was never successfully read.
                        if (itemList == null) itemList = new List<EventProcessorCheckpointInfo>();
                        itemList.Add(item);
                        mapDictionary.Add(key, item);
                    }
                }
            }
        }

        /// <summary>
        /// Sets one partition's checkpoint. A null lease removes only that partition,
        /// even when it is the last one in the group.
        /// </summary>
        /// <param name="ns">Namespace name.</param>
        /// <param name="eventHub">Event hub name.</param>
        /// <param name="consumerGroup"></param>
        /// <param name="partitionId">Partition Id.</param>
        /// <param name="lease">The lease for the event hub partition.</param>
        public static void SetLease(string ns, string eventHub, string consumerGroup, string partitionId, Lease lease)
        {
            lock (mapDictionary)
            {
                if (string.IsNullOrWhiteSpace(ns) ||
                    string.IsNullOrWhiteSpace(eventHub) ||
                    string.IsNullOrWhiteSpace(consumerGroup) ||
                    string.IsNullOrWhiteSpace(partitionId))
                {
                    return;
                }
                ValidateLease(partitionId, lease);
                var key = Key(ns, eventHub, consumerGroup);
                if (mapDictionary.ContainsKey(key))
                {
                    if (lease != null)
                    {
                        ValidateLeases(mapDictionary[key].Leases);
                        if (mapDictionary[key].Leases == null)
                        {
                            mapDictionary[key].Leases = new Dictionary<string, Lease>();
                        }
                        mapDictionary[key].Leases[partitionId] = lease;
                    }
                    else
                    {
                        if (mapDictionary[key].Leases == null ||
                            !mapDictionary[key].Leases.ContainsKey(partitionId))
                        {
                            return;
                        }
                        mapDictionary[key].Leases.Remove(partitionId);
                    }
                }
                else
                {
                    if (lease == null)
                    {
                        return;
                    }
                    var item = new EventProcessorCheckpointInfo
                    {
                        Namespace = ns,
                        EventHub = eventHub,
                        ConsumerGroup = consumerGroup,
                        Leases = new Dictionary<string, Lease> { { partitionId, lease } }
                    };
                    lock (mapDictionary)
                    {
                        // In-memory checkpointing also works when file persistence is disabled.
                        // This does not authorize writing a file that was never successfully read.
                        if (itemList == null) itemList = new List<EventProcessorCheckpointInfo>();
                        itemList.Add(item);
                        if (mapDictionary.ContainsKey(key))
                        {
                            mapDictionary[key].Leases[partitionId] = lease;
                        }
                        else
                        {
                            mapDictionary.Add(key, item);
                        }
                    }
                }
                if (lease != null)
                {
                    mapDictionary[key].Leases[partitionId] = lease;
                }
                else
                {
                    mapDictionary[key].Leases.Remove(partitionId);
                }
            }
        }

#if NETFRAMEWORK
        // Retain for callers that already resolved the identity. Production callers use
        // the capture made before the modal confirmation, not a fresh snapshot afterward.
        public static (EventPosition StartingPosition, Func<Lease, Task> CheckpointAsync) OpenReaderCheckpoint(
            string ns, string eventHub, string consumerGroup, string partitionId, string fullHost = null)
        {
            var reader = CaptureReaderCheckpoint(fullHost ?? ns, fullHost == ns ? null : ns, eventHub, consumerGroup, partitionId);
            if (reader.SelectNamespace(fullHost != null && fullHost != ns ? LegacyCheckpointChoice.UseLegacy : LegacyCheckpointChoice.UseExactHost) != ns)
                throw new StaleCheckpointException();
            return reader.OpenFrameworkReader();
        }
#endif

        public static Task CheckpointAsync(string ns, string eventHub, string consumerGroup, Lease lease, string offset)
        {
            lock (mapDictionary)
            {
                StageCheckpoint(ns, eventHub, consumerGroup, lease, offset);
                return Task.CompletedTask;
            }
        }

        private static void StageCheckpoint(string ns, string eventHub, string consumerGroup, Lease lease, string offset)
        {
            if (string.IsNullOrWhiteSpace(ns) ||
                string.IsNullOrWhiteSpace(eventHub) ||
                string.IsNullOrWhiteSpace(consumerGroup) ||
                lease == null ||
                string.IsNullOrWhiteSpace(offset))
                return;

            // Reject a live lease whose ID changed after retrieval before updating any stored metadata.
            if (mapDictionary.TryGetValue(Key(ns, eventHub, consumerGroup), out var item))
                ValidateLeases(item.Leases);
#if NETFRAMEWORK
            if (GetLease(ns, eventHub, consumerGroup, lease.PartitionId) is StoredLease stored && stored.Extra != null)
            {
                stored.SequenceNumber = lease.SequenceNumber;
                lease = stored;
            }
#endif
            lease.Offset = offset;
            SetLease(ns, eventHub, consumerGroup, lease.PartitionId, lease);
        }
        #endregion

        #region Private Static Methods
        private static void WriteFileUnderLock(string path, string content, string stagedGroup, Lease staged, ReaderCheckpoint reader)
        {
            var conflicts = false;
            List<EventProcessorCheckpointInfo> merged = null;
            var hash = SaveSnapshotUnderLock(path, Encoding.UTF8.GetBytes(content), lastReadHash, existing =>
            {
                bool sanitize;
                try { merged = ParseCheckpoints(existing, out sanitize); }
                catch (JsonException) { throw new IOException("The changed checkpoint file could not be read. It was not overwritten."); }
                var changed = ApplyLocalChanges(merged, out conflicts, out _);
                return changed || sanitize ? Encoding.UTF8.GetBytes(JsonSerializerHelper.Serialize(merged, Formatting.Indented)) : existing;
            }, bytes =>
            {
                if (reader == null && (pendingReaderChecks == null || pendingReaderChecks.Count == 0)) return;
                var disk = CaptureLeases(ParseCheckpoints(bytes, out _).ToDictionary(GroupKey));
                if ((reader != null && !reader.DiskMatches(disk)) || StalePendingKeys(disk).Count != 0)
                    throw new StaleCheckpointException();
            });

            if (conflicts)
            {
                var persisted = RebaseCommittedChanges(merged);
                CompletePendingReaderChecks(persisted);
                if (staged != null && persisted.TryGetValue((stagedGroup, staged.PartitionId), out var saved) &&
                    saved == Fingerprint(staged)) return;
                throw new IOException("A partition checkpoint changed in another session. Its saved value was kept. Other changes were saved. Reconcile the pending change before reloading.");
            }
            InstallSnapshot(merged ?? itemList, hash);
            CompletePendingReaderChecks(lastReadLeases);
        }

        private static void CompletePendingReaderChecks(Dictionary<(string Group, string Partition), string> persisted)
        {
            if (pendingReaderChecks == null) return;
            foreach (var pair in pendingReaderChecks.ToArray())
            {
                if (DiskFingerprint(persisted, pair.Key.Group, pair.Key.Partition) !=
                    Fingerprint(FindLease(pair.Key.Group, pair.Key.Partition))) continue;
                pair.Value.AcceptDisk(persisted);
                pendingReaderChecks.Remove(pair.Key);
            }
        }

        private static Dictionary<(string Group, string Partition), string> RebaseCommittedChanges(
            List<EventProcessorCheckpointInfo> merged)
        {
            var groups = merged.ToDictionary(GroupKey);
            var persisted = CaptureLeases(groups);
            var local = CaptureLeases(mapDictionary);
            // Only move a baseline when memory and the committed file agree. Unresolved
            // edits and external-only updates still need their original comparison.
            foreach (var key in lastReadLeases.Keys.Union(local.Keys).ToArray())
            {
                local.TryGetValue(key, out var pending);
                persisted.TryGetValue(key, out var saved);
                if (pending != saved) continue;
                if (saved == null) lastReadLeases.Remove(key);
                else lastReadLeases[key] = saved;
            }
            lastReadGroups.RemoveWhere(key => !groups.ContainsKey(key) && !mapDictionary.ContainsKey(key));
            lastReadGroups.UnionWith(groups.Keys.Intersect(mapDictionary.Keys));
            // This mixed baseline never represents a whole file. Force reconciliation
            // even if the file later returns to its original bytes or disappears.
            lastReadHash = Array.Empty<byte>();
            return persisted;
        }

        private static bool ApplyLocalChanges(List<EventProcessorCheckpointInfo> items, out bool conflicts,
            out Dictionary<(string Group, string Partition), string> disk,
            HashSet<(string Group, string Partition)> disregard = null)
        {
            var groups = items.ToDictionary(GroupKey);
            disk = CaptureLeases(groups);
            var baseline = lastReadLeases ?? new Dictionary<(string Group, string Partition), string>();
            var local = CaptureLeases(mapDictionary);
            conflicts = false;
            var changed = false;
            foreach (var key in baseline.Keys.Union(local.Keys))
            {
                if (disregard != null && disregard.Contains(key)) continue;
                baseline.TryGetValue(key, out var original);
                local.TryGetValue(key, out var pending);
                disk.TryGetValue(key, out var saved);
                if (pending == original || pending == saved) continue;
                if (saved != original)
                {
                    conflicts = true;
                    continue;
                }

                changed = true;
                if (pending == null)
                {
                    groups[key.Group].Leases.Remove(key.Partition);
                    continue;
                }
                var source = mapDictionary[key.Group];
                if (!groups.TryGetValue(key.Group, out var target))
                {
                    target = new EventProcessorCheckpointInfo
                    {
                        Namespace = source.Namespace, EventHub = source.EventHub,
                        ConsumerGroup = source.ConsumerGroup, Leases = new Dictionary<string, Lease>()
                    };
                    items.Add(target);
                    groups.Add(key.Group, target);
                }
                target.Leases[key.Partition] = source.Leases[key.Partition];
            }
            changed |= ApplyGroupChanges(items, groups);
            return changed;
        }

        private static bool ApplyGroupChanges(List<EventProcessorCheckpointInfo> items,
            Dictionary<string, EventProcessorCheckpointInfo> groups)
        {
            var baseline = lastReadGroups ?? new HashSet<string>();
            // Only an explicit group deletion removes its record. Keep any partitions
            // added or changed on disk, even if the local group was removed.
            var changed = items.RemoveAll(item =>
            {
                var key = GroupKey(item);
                return item.Leases.Count == 0 && baseline.Contains(key) && !mapDictionary.ContainsKey(key);
            }) != 0;
            foreach (var pair in mapDictionary)
            {
                if (pair.Value.Leases.Count != 0 || baseline.Contains(pair.Key) || groups.ContainsKey(pair.Key)) continue;
                items.Add(pair.Value);
                changed = true;
            }
            return changed;
        }

        #endregion

        #region Private Static Methods
        private static Lease GetDefaultLease(string partitionId)
        {
            return new Lease
            {
                PartitionId = partitionId,
                SequenceNumber = 0,
                Offset = null,
                Owner = "ServiceBusExplorer",
                Token = null
            };
        }
        #endregion
    }
}
