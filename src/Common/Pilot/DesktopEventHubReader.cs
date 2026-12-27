using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Azure.Messaging.EventHubs;
using Azure.Messaging.EventHubs.Consumer;

namespace ServiceBusExplorer.Helpers
{
    internal sealed class CheckpointConfirmationException(string message) : InvalidOperationException(message) { }

    public static class DesktopEventHubReader
    {
        private static readonly SemaphoreSlim readGate = new SemaphoreSlim(1, 1);

        // A bounded partition read using SAS data-plane access and the same on-disk resume
        // position as the Framework listener. An idle partition completes the read after 5s.
        public static async Task<int> ReadAsync(string connectionString, string hub, string group, string partitionId,
            int maxCount, Func<EventData, Task> process, CancellationToken cancellationToken = default,
            Func<string, Task<LegacyCheckpointChoice>> confirmShortNamespace = null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(group);
            ArgumentException.ThrowIfNullOrWhiteSpace(partitionId);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxCount);
            ArgumentNullException.ThrowIfNull(process);

            var properties = EventHubsConnectionStringProperties.Parse(connectionString);
            if (properties.EventHubName != null && !string.Equals(properties.EventHubName, hub, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("The hub is outside the connection's entity scope.", nameof(hub));

            await using var consumer = properties.EventHubName == null
                ? new EventHubConsumerClient(group, connectionString, hub)
                : new EventHubConsumerClient(group, connectionString);
            return await ReadAsync(consumer, partitionId, maxCount, process, cancellationToken, confirmShortNamespace);
        }

        // Accept an existing consumer to reuse its configured credential and transport; caller
        // retains ownership. Older Framework checkpoints used the first DNS label.
        public static async Task<int> ReadAsync(EventHubConsumerClient consumer, string partitionId, int maxCount,
            Func<EventData, Task> process, CancellationToken cancellationToken = default,
            Func<string, Task<LegacyCheckpointChoice>> confirmShortNamespace = null)
        {
            ArgumentNullException.ThrowIfNull(consumer);
            ArgumentException.ThrowIfNullOrWhiteSpace(partitionId);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxCount);
            ArgumentNullException.ThrowIfNull(process);
            // The desktop action is a single interactive read. Nested or overlapping callers
            // must not queue behind a callback that may itself be awaiting them.
            if (!await readGate.WaitAsync(0, cancellationToken))
                throw new InvalidOperationException("A checkpoint read is already active.");
            try
            {
                var host = consumer.FullyQualifiedNamespace;
                ArgumentException.ThrowIfNullOrWhiteSpace(host);
                AccessCheckpointFile(EventProcessorCheckpointHelper.ReadCheckpoints);
                var hub = consumer.EventHubName;
                var group = consumer.ConsumerGroup;
                var reader = EventProcessorCheckpointHelper.CaptureReaderCheckpoint(host, host.Split('.')[0], hub, group, partitionId);
                var ns = await ConfirmNamespaceAsync(host, reader.Candidate, confirmShortNamespace, cancellationToken);
                reader.SelectNamespace(ns == host ? LegacyCheckpointChoice.UseExactHost : LegacyCheckpointChoice.UseLegacy);
                AccessCheckpointFile(() => reader.ValidateSelection(refreshFromFile: true));
                var lease = reader.Position();
                lease.ValidatePartition(partitionId);
                var position = EventHubCheckpointIdentity.ResumeAfter(lease);
                var options = new ReadEventOptions { MaximumWaitTime = TimeSpan.FromSeconds(5) };
                var events = consumer.ReadEventsFromPartitionAsync(partitionId, position, options, cancellationToken);
                return await ProcessEventsAsync(events, maxCount, process, data =>
                {
                    var next = lease.WithPosition(partitionId, data.OffsetString, data.SequenceNumber);
                    AccessCheckpointFile(() => reader.Persist(next));
                    lease = next;
                }, cancellationToken);
            }
            finally { readGate.Release(); }
        }

        // Azure reads can also throw UnauthorizedAccessException. Classify local denials
        // only around the two file operations, never around SDK enumeration or the preview.
        private static void AccessCheckpointFile(Action operation)
        {
            try { operation(); }
            catch (UnauthorizedAccessException ex)
            {
                throw new IOException("Access to the checkpoint file was denied.", ex);
            }
        }

        internal static async Task<int> ProcessEventsAsync(IAsyncEnumerable<PartitionEvent> events, int maxCount,
            Func<EventData, Task> process, Action<EventData> save, CancellationToken cancellationToken)
        {
            var count = 0;
            await foreach (var item in events)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (item.Data == null) break;
                await process(item.Data);
                // Returning successfully confirms this event. Persist it before honoring
                // cancellation of the next read. Keep/close and failed callbacks throw.
                save(item.Data);
                if (++count == maxCount) break;
                cancellationToken.ThrowIfCancellationRequested();
            }
            return count;
        }

        internal static async Task<string> ConfirmNamespaceAsync(string host, string selected,
            Func<string, Task<LegacyCheckpointChoice>> confirmShortNamespace, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (selected == host) return host;
            if (confirmShortNamespace == null)
                throw new CheckpointConfirmationException("A legacy checkpoint requires explicit namespace confirmation.");
            var confirmed = await confirmShortNamespace(selected);
            cancellationToken.ThrowIfCancellationRequested();
            if (confirmed == LegacyCheckpointChoice.Cancel)
                throw new CheckpointConfirmationException("Legacy checkpoint selection was canceled. No event was read.");
            return confirmed == LegacyCheckpointChoice.UseLegacy ? selected : host;
        }
    }
}
