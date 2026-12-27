using System;
using System.Buffers.Text;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Azure;
using Azure.Core.Pipeline;
using Azure.Messaging;
using Azure.Messaging.EventGrid.Namespaces;

namespace ServiceBusExplorer.Helpers
{
    internal sealed class PilotEventGridPublisher
    {
        private const int MaxEventBytes = 1024 * 1024;
        private const string TooLarge = "Reduce the event size to 1 MiB or less, including CloudEvent metadata.";
        private static readonly UTF8Encoding StrictUtf8 = new(false, true);
        private readonly Uri endpoint;
        private readonly string topic;
        private readonly AzureKeyCredential credential;

        private PilotEventGridPublisher(Uri endpoint, string topic, string key)
        {
            this.endpoint = endpoint;
            this.topic = topic;
            credential = new AzureKeyCredential(key);
        }

        internal string Destination => $"{endpoint.Host}/{topic}";

        internal static bool TryCreate(string endpoint, string topic, string key,
            out PilotEventGridPublisher publisher, out string error)
        {
            publisher = null;
            // Check the raw text before Uri can normalize paths, escapes or alternate separators.
            const string namespaceEndpoint = @"\Ahttps://[a-z0-9][a-z0-9-]{1,48}[a-z0-9]\." +
                @"[a-z0-9](?:[a-z0-9-]{0,61}[a-z0-9])?\.eventgrid\.azure\.net/?\z";
            if (endpoint == null || !Ascii.IsValid(endpoint) || !Regex.IsMatch(endpoint, namespaceEndpoint,
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(100)))
            {
                error = "Enter the HTTPS namespace endpoint, e.g. https://example.westus-1.eventgrid.azure.net/";
                return false;
            }
            if (topic == null || !Regex.IsMatch(topic, @"\A[A-Za-z0-9-]{3,50}\z",
                RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(100)))
            {
                error = "Enter a single namespace topic name (3–50 letters, digits or hyphens).";
                return false;
            }
            if (string.IsNullOrEmpty(key) || key.Any(char.IsWhiteSpace) || !Base64.IsValid(key))
            {
                error = "Enter the topic access key only, in Base64 without spaces or line breaks.";
                return false;
            }

            publisher = new PilotEventGridPublisher(new Uri(endpoint), topic, key);
            error = null;
            return true;
        }

        // Each call takes ownership of a fresh handler. HttpClient disposes it even if validation fails.
        internal async Task<(bool Attempted, string Message)> PublishAsync(HttpMessageHandler handler,
            string source, string type, string data, CancellationToken token, TimeProvider clock = null)
        {
            using var http = new HttpClient(handler);
            if (token.IsCancellationRequested) return (false, "Publish canceled before sending.");
            var error = PrepareEvent(source, type, data, out var cloudEvent);
            if (error != null) return (false, error);

            using var transport = new HttpClientTransport(http);
            var options = new EventGridSenderClientOptions
            {
                Transport = transport,
                Retry = { MaxRetries = 0 },
                Diagnostics = { IsLoggingEnabled = false, IsDistributedTracingEnabled = false }
            };
            var client = new EventGridSenderClient(endpoint, topic, credential, options);
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30), clock ?? TimeProvider.System);
            using var send = CancellationTokenSource.CreateLinkedTokenSource(token, timeout.Token);
            if (token.IsCancellationRequested) return (false, "Publish canceled before sending.");

            try
            {
                using var response = await client.SendAsync(cloudEvent, send.Token).ConfigureAwait(false);
                return (true, $"Event Grid accepted event {cloudEvent.Id}. Verify receipt independently on the subscription.");
            }
            catch (Exception ex)
            {
                // Once the request starts, a lost response cannot establish whether the event was accepted.
                return (true, $"Publish unconfirmed for event {cloudEvent.Id}. {Guidance(ex, token)} " +
                    "Check the subscription for this ID before retrying.");
            }
        }

        private static string PrepareEvent(string source, string type, string data, out CloudEvent cloudEvent)
        {
            cloudEvent = null;
            if (source?.Length > MaxEventBytes || type?.Length > MaxEventBytes || data?.Length > MaxEventBytes)
                return TooLarge;
            var error = ValidateMetadata(source, type);
            if (error != null) return error;
            return CreateJsonEvent(source, type, data, out cloudEvent);
        }

        private static string ValidateMetadata(string source, string type)
        {
            if (string.IsNullOrEmpty(source) || source.Any(c => char.IsWhiteSpace(c) || char.IsControl(c)) ||
                !Uri.IsWellFormedUriString(source, UriKind.RelativeOrAbsolute))
                return "Enter an event source URI reference, e.g. /pilot.";
            if (string.IsNullOrWhiteSpace(type) || type.Any(char.IsControl))
                return "Enter an event type without control characters.";
            return null;
        }

        private static string CreateJsonEvent(string source, string type, string data, out CloudEvent cloudEvent)
        {
            cloudEvent = null;
            const string invalidJson = "Enter one valid JSON object without duplicate properties.";
            if (string.IsNullOrWhiteSpace(data)) return invalidJson;
            try
            {
                // Reject invalid UTF-16 before the serializer can silently replace part of the metadata.
                if (StrictUtf8.GetByteCount(source) + StrictUtf8.GetByteCount(type) > MaxEventBytes) return TooLarge;
                using var json = JsonDocument.Parse(data, new JsonDocumentOptions { AllowDuplicateProperties = false });
                if (json.RootElement.ValueKind != JsonValueKind.Object) return invalidJson;
                cloudEvent = new CloudEvent(source, type, json.RootElement);
                // Include the generated ID, timestamp and any escaping in the wire-size check.
                return JsonSerializer.SerializeToUtf8Bytes(cloudEvent).Length > MaxEventBytes ? TooLarge : null;
            }
            catch (EncoderFallbackException)
            {
                return "Enter valid Unicode text for the event source and type.";
            }
            catch (Exception ex) when (ex is JsonException or ArgumentException or InvalidOperationException)
            {
                return invalidJson;
            }
        }

        private static string Guidance(Exception error, CancellationToken token)
        {
            if (token.IsCancellationRequested) return "Publish canceled.";
            if (error is OperationCanceledException) return "Publish timed out. Check network access.";
            if (error is not RequestFailedException { Status: > 0 } failure)
                return "Check the namespace endpoint and network access.";

            var advice = failure.Status switch
            {
                400 or 413 => "Check the event format and size.",
                401 or 403 => "Check the topic key, local authentication and quota.",
                404 or 410 => "Check the namespace endpoint and topic name.",
                429 => "Wait for throttling to clear.",
                >= 300 and < 400 => "Redirect refused. Check the namespace endpoint.",
                _ => "Check Event Grid service availability."
            };
            return $"HTTP {failure.Status}. {advice}";
        }
    }
}
