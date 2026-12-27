using System;
using System.IO;
using EventPosition = Azure.Messaging.EventHubs.Consumer.EventPosition;
#if NETFRAMEWORK
using Microsoft.ServiceBus.Messaging;
#else
using Lease = ServiceBusExplorer.Helpers.PartitionCheckpoint;
#endif

namespace ServiceBusExplorer.Helpers
{
    internal sealed class StaleCheckpointException : IOException
    {
        public StaleCheckpointException()
            : base("The checkpoint changed while this reader was active. Restart the listener to use the current position.") { }
    }

    public enum LegacyCheckpointChoice { UseLegacy, UseExactHost, Cancel }

    public static class EventHubCheckpointIdentity
    {
        public static EventPosition ResumeAfter(Lease lease) =>
            string.IsNullOrWhiteSpace(lease?.Offset) || lease.Offset == "-1"
                ? EventPosition.Earliest : EventPosition.FromOffset(lease.Offset, false);

        // New checkpoints use the exact host. Only consider a legacy key that the caller
        // used for this connection. In particular, IoT never falls back to a DNS label.
        internal static string SelectNamespace(string host, string legacyName, Func<string, long?> sequence)
        {
            if (host == null) throw new ArgumentNullException(nameof(host));
            if (string.IsNullOrWhiteSpace(host)) throw new ArgumentException("A checkpoint host is required.", nameof(host));
            if (string.IsNullOrEmpty(legacyName) ||
                !host.StartsWith(legacyName + ".", StringComparison.OrdinalIgnoreCase)) return host;
            var exact = sequence(host);
            var legacy = sequence(legacyName);
            return legacy.HasValue && (!exact.HasValue || legacy.Value > exact.Value) ? legacyName : host;
        }

        // Only extract public identity fields. Never retain/log credentials from old namespace keys.
        public static string NormalizeStoredNamespace(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return null;
            if (!value.Contains("=")) return value;
            string endpoint = null, hostName = null;
            foreach (var field in value.Split(';'))
            {
                var separator = field.IndexOf('=');
                if (separator < 0) continue;
                var name = field.Substring(0, separator).Trim();
                if (name.Equals("Endpoint", StringComparison.OrdinalIgnoreCase)) endpoint = field.Substring(separator + 1).Trim();
                if (name.Equals("HostName", StringComparison.OrdinalIgnoreCase)) hostName = field.Substring(separator + 1).Trim();
            }
            if (Uri.TryCreate(endpoint, UriKind.Absolute, out var uri) &&
                (uri.Scheme == "sb" || uri.Scheme == "amqps") && !string.IsNullOrEmpty(uri.Host))
                return uri.DnsSafeHost.ToLowerInvariant();
            // IoT HostName does not identify its Event Hubs-compatible endpoint. Keep a sanitized
            // legacy identity for manual recovery, never guess a mapping to a different stream.
            if (Uri.CheckHostName(hostName ?? "") == UriHostNameType.Dns)
                return "legacy-iot:" + hostName.ToLowerInvariant();
            return null;
        }
    }
}
