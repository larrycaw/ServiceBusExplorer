using System;
using System.Data.Common;
using System.Globalization;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using Azure.Messaging.ServiceBus;

namespace ServiceBusExplorer.Helpers
{
    internal static class PilotEventHubAdministration
    {
        internal static Uri HubUri(string connectionString, string hub)
        {
            var raw = new DbConnectionStringBuilder { ConnectionString = connectionString };
            var settings = ServiceBusConnectionStringProperties.Parse(connectionString);
            if (!raw.TryGetValue("Endpoint", out var value) || !Uri.TryCreate(value as string, UriKind.Absolute, out var endpoint) ||
                endpoint.Scheme != "sb" || endpoint.AbsolutePath != "/" || endpoint.Query.Length != 0 ||
                endpoint.Fragment.Length != 0 || endpoint.UserInfo.Length != 0 || !endpoint.IsDefaultPort ||
                !endpoint.Host.EndsWith(".servicebus.windows.net", StringComparison.OrdinalIgnoreCase) ||
                string.IsNullOrWhiteSpace(settings.SharedAccessKeyName) || string.IsNullOrWhiteSpace(settings.SharedAccessKey) ||
                settings.SharedAccessSignature != null || settings.EntityPath != null)
                throw new ArgumentException("Enter a public Azure namespace SAS key connection string.");
            if (string.IsNullOrEmpty(hub) || !System.Text.RegularExpressions.Regex.IsMatch(hub, @"\A[A-Za-z0-9][A-Za-z0-9._-]{0,255}\z"))
                throw new ArgumentException("Enter a single Event Hub name.");
            return new UriBuilder("https", endpoint.Host) { Path = hub }.Uri;
        }

        internal static async Task<string> InspectAsync(HttpClient http, string connectionString, string hub, CancellationToken token)
        {
            var target = HubUri(connectionString, hub);
            var settings = ServiceBusConnectionStringProperties.Parse(connectionString);
            var resource = Uri.EscapeDataString(target.AbsoluteUri);
            var expiry = DateTimeOffset.UtcNow.AddMinutes(5).ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture);
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(settings.SharedAccessKey));
            var signature = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(resource + "\n" + expiry)));
            using var request = new HttpRequestMessage(HttpMethod.Get, target.AbsoluteUri + "?api-version=2014-01");
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("SharedAccessSignature",
                $"sr={resource}&sig={Uri.EscapeDataString(signature)}&se={expiry}&skn={Uri.EscapeDataString(settings.SharedAccessKeyName)}");
            using var response = await http.SendAsync(request, token).ConfigureAwait(false);
            response.EnsureSuccessStatusCode();
            var entry = XElement.Parse(await response.Content.ReadAsStringAsync(token).ConfigureAwait(false));
            XNamespace atom = "http://www.w3.org/2005/Atom";
            XNamespace sb = "http://schemas.microsoft.com/netservices/2010/10/servicebus/connect";
            var description = entry.Element(atom + "content")?.Element(sb + "EventHubDescription");
            if (entry.Name != atom + "entry" || !string.Equals((string)entry.Element(atom + "title"), hub, StringComparison.OrdinalIgnoreCase) ||
                description == null || !int.TryParse((string)description.Element(sb + "PartitionCount"), out int partitions) || partitions <= 0)
                throw new FormatException("Unexpected Event Hub description.");
            return $"{target.Host}/{hub}: {partitions} partitions; status {(string)description.Element(sb + "Status")}.";
        }
    }
}
