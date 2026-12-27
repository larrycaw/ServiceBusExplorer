using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Azure.Core.Amqp;
using Newtonsoft.Json;
using ServiceBusExplorer.Utilities.Helpers;

namespace ServiceBusExplorer.Helpers
{
    internal static class PilotMessageExport
    {
        private static readonly UTF8Encoding Utf8 = new UTF8Encoding(false, true);
        private static readonly HashSet<string> ReservedNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "CON", "PRN", "AUX", "NUL", "CONIN$", "CONOUT$"
        };

        internal static void Write(string path, IReadOnlyList<DesktopMessage> messages, bool overwrite, bool bodyOnly = false)
        {
            if (messages == null || messages.Count == 0) throw new ArgumentException("Select a message to save.");
            if (bodyOnly && messages.Count != 1)
                throw new NotSupportedException("Save one message at a time to export its binary body.");

            var destination = ValidatePath(path, bodyOnly ? ".bin" : ".json");
            WriteAtomically(destination, overwrite, output =>
            {
                if (bodyOnly) WriteBody(output, messages[0]);
                else WriteTemplates(output, messages);
            });
        }

        private static string ValidatePath(string path, string extension)
        {
            path = Path.GetFullPath(path);
            var name = Path.GetFileName(path);
            if (string.IsNullOrWhiteSpace(Path.GetFileNameWithoutExtension(name)) ||
                !extension.Equals(Path.GetExtension(name), StringComparison.OrdinalIgnoreCase) ||
                name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 ||
                path.AsSpan(Path.GetPathRoot(path).Length).Contains(':') ||
                path.StartsWith(@"\\.\", StringComparison.Ordinal) || path.StartsWith(@"\\?\", StringComparison.Ordinal) ||
                IsReservedName(name))
                throw new ArgumentException($"Choose a valid {extension} file name.");
            return path;
        }

        private static bool IsReservedName(string name)
        {
            // Windows recognizes device names before the first dot, even with intervening spaces.
            var stem = name.Split('.', 2)[0].TrimEnd(' ');
            if (ReservedNames.Contains(stem)) return true;
            return stem.Length == 4 && "0123456789¹²³".Contains(stem[3]) &&
                (stem.StartsWith("COM", StringComparison.OrdinalIgnoreCase) ||
                 stem.StartsWith("LPT", StringComparison.OrdinalIgnoreCase));
        }

        private static void WriteAtomically(string path, bool overwrite, Action<Stream> write)
        {
            var temporary = Path.Combine(Path.GetDirectoryName(path), Path.GetRandomFileName());
            // Only clean up a file that we created. Never truncate the destination on a failed batch.
            var output = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            try
            {
                using (output) write(output);
                if (overwrite && File.Exists(path)) File.Replace(temporary, path, null);
                else File.Move(temporary, path);
            }
            catch
            {
                File.Delete(temporary);
                throw;
            }
        }

        private static void WriteBody(Stream stream, DesktopMessage message)
        {
            if (!message.ToServiceBusMessage().GetRawAmqpMessage().Body.TryGetData(out var sections))
                throw new NotSupportedException("Only AMQP Data bodies can be exported.");
            foreach (var section in sections) stream.Write(section.Span);
        }

        private static string ReadText(DesktopMessage message)
        {
            // A UTF-8 code point can straddle AMQP Data sections. Never use the editor's display text.
            using var bytes = new MemoryStream();
            WriteBody(bytes, message);
            try { return Utf8.GetString(bytes.GetBuffer(), 0, (int)bytes.Length); }
            catch (DecoderFallbackException)
            {
                throw new NotSupportedException("JSON templates require UTF-8. Save a single binary body instead.");
            }
        }

        private static void WriteTemplates(Stream output, IReadOnlyList<DesktopMessage> messages)
        {
            using var writer = new JsonTextWriter(new StreamWriter(output, Utf8)) { Formatting = Formatting.Indented };
            var serializer = JsonSerializer.Create(new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
            if (messages.Count > 1) writer.WriteStartArray();
            foreach (var message in messages)
            {
                // SDK getters create missing AMQP sections. Leave those sections absent.
                var raw = message.ToServiceBusMessage().GetRawAmqpMessage();
                var fields = raw.HasSection(AmqpMessageSection.Properties) ? message : null;
                var delivery = message.GetReceivedAmqpMessage();
                var propertySource = delivery ?? raw;
                var annotations = delivery?.HasSection(AmqpMessageSection.MessageAnnotations) == true
                    ? delivery.MessageAnnotations : null;
                // Framework's JSON Template reader expects a string body, even for JSON payloads.
                serializer.Serialize(writer, new
                {
                    body = ReadText(message),
                    messageId = fields?.MessageId,
                    label = fields?.Label,
                    contentType = fields?.ContentType,
                    correlationId = fields?.CorrelationId,
                    sessionId = fields?.SessionId,
                    replyTo = fields?.ReplyTo,
                    replyToSessionId = fields?.ReplyToSessionId,
                    to = fields?.To,
                    partitionKey = raw.HasSection(AmqpMessageSection.MessageAnnotations) ? message.PartitionKey : null,
                    timeToLive = raw.HasSection(AmqpMessageSection.Header) ? FormatTimeToLive(message.TimeToLive) : null,
                    sequenceNumber = annotations?.ContainsKey("x-opt-sequence-number") == true ? message.SequenceNumber : null,
                    enqueuedTimeUtc = annotations?.ContainsKey("x-opt-enqueued-time") == true ? message.EnqueuedTimeUtc : null,
                    properties = propertySource.HasSection(AmqpMessageSection.ApplicationProperties)
                        ? propertySource.ApplicationProperties.Select(TemplateProperty).ToArray() : Array.Empty<MessagePropertyInfo>()
                });
            }
            if (messages.Count > 1) writer.WriteEndArray();
        }

        private static string FormatTimeToLive(TimeSpan ttl)
        {
            if (ttl == TimeSpan.MaxValue || ttl == TimeSpan.Zero) return null;
            // Framework applies only integer seconds. Retain other durations in its original display format.
            return ttl.Ticks % TimeSpan.TicksPerSecond == 0 && ttl.TotalSeconds <= int.MaxValue
                ? ttl.TotalSeconds.ToString(CultureInfo.InvariantCulture)
                : ttl.ToString("c", CultureInfo.InvariantCulture);
        }

        private static MessagePropertyInfo TemplateProperty(KeyValuePair<string, object> property)
        {
            const string error = "A custom property cannot be preserved by the Framework JSON template reader.";
            var value = property.Value;
            if (value == null || string.IsNullOrWhiteSpace(property.Key) || property.Key.Trim() != property.Key ||
                !(value.GetType().IsPrimitive || value is decimal || value is string || value is Guid ||
                  value is TimeSpan || value is DateTime))
                throw new NotSupportedException(error);

            var text = value switch
            {
                DateTime date => date.ToString("O", CultureInfo.InvariantCulture),
                TimeSpan interval => interval.ToString("c", CultureInfo.InvariantCulture),
                _ => Convert.ToString(value, CultureInfo.CurrentCulture)
            };
            var type = value.GetType().Name;
            // Check the same conversion used when reopening, including its trimming of strings.
            var reopened = ConversionHelper.MapStringTypeToCLRType(type, text);
            if (value is DateTime timestamp && timestamp.Kind == DateTimeKind.Utc)
                reopened = ((DateTime)reopened).ToUniversalTime();
            if (!value.Equals(reopened)) throw new NotSupportedException(error);
            return new MessagePropertyInfo(property.Key, type, text);
        }
    }
}
