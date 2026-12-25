using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ServiceBusExplorer.Helpers
{
    // The names and types are the JSON contract of the original Event Hubs Lease.
    public sealed class PartitionCheckpoint
    {
        public string PartitionId { get; set; }
        public string Owner { get; set; }
        public string Token { get; set; }
        public long Epoch { get; set; }
        public string Offset { get; set; }
        public long SequenceNumber { get; set; }

        internal void ValidatePartition(string partitionId)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(partitionId);
            // Older records can omit the ID inside the lease. The dictionary key still identifies it.
            if (PartitionId != null && PartitionId != partitionId)
                throw new InvalidOperationException("The stored checkpoint belongs to a different partition.");
        }

        internal PartitionCheckpoint WithPosition(string partitionId, string offset, long sequenceNumber)
        {
            ValidatePartition(partitionId);
            var next = (PartitionCheckpoint)MemberwiseClone();
            next.AdditionalProperties = AdditionalProperties?.ToDictionary(pair => pair.Key, pair => pair.Value?.DeepClone());
            next.PartitionId ??= partitionId;
            next.Offset = offset;
            next.SequenceNumber = sequenceNumber;
            return next;
        }

        [JsonExtensionData]
        public IDictionary<string, JToken> AdditionalProperties { get; set; }
    }
}
