using System;
using System.Data.Common;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using Azure.Messaging.ServiceBus;

namespace ServiceBusExplorer.Helpers
{
    internal static class PilotEventHubAdministration
    {
        private static bool IsNamespaceEndpoint(Uri endpoint) =>
            endpoint.Scheme == "sb" && endpoint.AbsolutePath == "/" && endpoint.Query.Length == 0 &&
            endpoint.Fragment.Length == 0 && endpoint.UserInfo.Length == 0 &&
            (endpoint.IsDefaultPort || endpoint.Port == 5671) &&
            endpoint.Host.EndsWith(".servicebus.windows.net", StringComparison.OrdinalIgnoreCase);

        internal static Uri HubUri(string connectionString, string hub)
        {
            var raw = new DbConnectionStringBuilder { ConnectionString = connectionString };
            var settings = ServiceBusConnectionStringProperties.Parse(connectionString);
            if (!raw.TryGetValue("Endpoint", out var value) || !Uri.TryCreate(value as string, UriKind.Absolute, out var endpoint) ||
                !IsNamespaceEndpoint(endpoint) ||
                string.IsNullOrWhiteSpace(settings.SharedAccessKeyName) || string.IsNullOrWhiteSpace(settings.SharedAccessKey) ||
                settings.SharedAccessSignature != null || settings.EntityPath != null)
                throw new ArgumentException("Enter a public Azure namespace SAS key connection string.");
            if (string.IsNullOrEmpty(hub) || !System.Text.RegularExpressions.Regex.IsMatch(hub, @"\A[A-Za-z0-9][A-Za-z0-9._-]{0,255}\z",
                System.Text.RegularExpressions.RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(100)))
                throw new ArgumentException("Enter a single Event Hub name.");
            // 5671 belongs to AMQP. Sign and send the management request on standard HTTPS.
            return new UriBuilder("https", endpoint.Host) { Path = hub }.Uri;
        }

        internal static async Task<string> InspectAsync(HttpClient http, string connectionString, string hub, CancellationToken token,
            TimeProvider clock = null)
        {
            token.ThrowIfCancellationRequested();
            Uri target;
            try { target = HubUri(connectionString, hub); }
            catch (Exception ex) when (ex is ArgumentException or FormatException)
            {
                return "Invalid Event Hub input. Enter a public namespace SAS key connection string and a single Event Hub name.";
            }
            using var request = new HttpRequestMessage(HttpMethod.Get, new UriBuilder(target) { Query = "api-version=2014-01" }.Uri);
            request.Headers.Authorization = CreateAuthorization(connectionString, target, clock ?? TimeProvider.System);
            try
            {
                using var response = await http.SendAsync(request, token).ConfigureAwait(false);
                if (!response.IsSuccessStatusCode) return HttpGuidance(response.StatusCode);
                return DescribeHub(await response.Content.ReadAsStringAsync(token).ConfigureAwait(false), target.Host, hub);
            }
            catch (OperationCanceledException ex) when (!token.IsCancellationRequested && ex.InnerException is TimeoutException)
            {
                return "Event Hub inspection timed out. Check your connection and try again.";
            }
            catch (HttpRequestException)
            {
                token.ThrowIfCancellationRequested();
                return "Could not reach the Event Hub. Check the namespace, network and proxy settings before trying again.";
            }
        }

        private static AuthenticationHeaderValue CreateAuthorization(string connectionString, Uri target, TimeProvider clock)
        {
            var settings = ServiceBusConnectionStringProperties.Parse(connectionString);
            var resource = Uri.EscapeDataString(target.AbsoluteUri);
            var expiry = clock.GetUtcNow().AddMinutes(5).ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture);
            // Event Hubs signs with the UTF-8 key text, even when it looks like Base64.
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(settings.SharedAccessKey));
            var signature = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(resource + "\n" + expiry)));
            return new AuthenticationHeaderValue("SharedAccessSignature",
                $"sr={resource}&sig={Uri.EscapeDataString(signature)}&se={expiry}&skn={Uri.EscapeDataString(settings.SharedAccessKeyName)}");
        }

        private static string HttpGuidance(HttpStatusCode status)
        {
            var advice = status switch
            {
                HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden =>
                    "Access denied. Check the SAS policy and its permissions for this hub.",
                HttpStatusCode.NotFound => "Event Hub not found. Check the namespace and hub name.",
                _ => "The Event Hub service could not complete the inspection."
            };
            return $"HTTP {(int)status}. {advice}";
        }

        private static string DescribeHub(string body, string host, string hub)
        {
            XElement entry;
            try { entry = XElement.Parse(body); }
            catch (XmlException) { return "The Event Hub response was not valid XML. Check the namespace endpoint."; }

            XNamespace atom = "http://www.w3.org/2005/Atom";
            XNamespace sb = "http://schemas.microsoft.com/netservices/2010/10/servicebus/connect";
            var description = entry.Element(atom + "content")?.Element(sb + "EventHubDescription");
            if (entry.Name != atom + "entry" || !string.Equals((string)entry.Element(atom + "title"), hub, StringComparison.OrdinalIgnoreCase) ||
                description == null || !int.TryParse((string)description.Element(sb + "PartitionCount"), out int partitions) || partitions <= 0)
                return "The response did not contain a valid description for the requested Event Hub. Check the namespace and hub name.";

            // Only report known service states, never arbitrary response text.
            var status = ((string)description.Element(sb + "Status"))?.Trim();
            if (status is not ("Active" or "Disabled" or "Restoring" or "SendDisabled" or "ReceiveDisabled" or
                "Creating" or "Deleting" or "Renaming" or "Unknown"))
                status = "unavailable";
            return $"{host}/{hub}: {partitions} partitions; status {status}.";
        }
    }
}
