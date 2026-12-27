using System;
using System.Net.Http;
using System.Reflection;
using System.Text.Json;
using Microsoft.Azure.NotificationHubs;
using Microsoft.Azure.NotificationHubs.Messaging;

namespace ServiceBusExplorer.Helpers
{
    internal static class RegistrationTemplateEditor
    {
        internal static NotificationHubClient CreateClient(string connection, string hub, HttpClient http) =>
            new NotificationHubClient(connection, hub, new NotificationHubSettings
            {
                HttpClient = http,
                // A failed PUT may have reached the hub. Reconcile explicitly before another write.
                RetryOptions = new NotificationHubRetryOptions { MaxRetries = 0 }
            });

        internal static bool RequiresJsonObject(RegistrationDescription registration) =>
            registration is FcmV1TemplateRegistrationDescription or AppleTemplateRegistrationDescription
                or AdmTemplateRegistrationDescription or WindowsTemplateRegistrationDescription
                or MpnsTemplateRegistrationDescription;

        internal static string JsonError(string content, bool requireObject = false)
        {
            if (string.IsNullOrWhiteSpace(content)) return "Enter a JSON body template before saving.";
            try
            {
                using var document = JsonDocument.Parse(content);
                if (requireObject && document.RootElement.ValueKind != JsonValueKind.Object)
                    return "Enter a JSON object for this registration template.";
                return null;
            }
            catch (JsonException error)
            {
                return $"Invalid JSON. Check line {(error.LineNumber ?? 0) + 1}, byte {(error.BytePositionInLine ?? 0) + 1}.";
            }
        }

        public static string ReadBody(RegistrationDescription registration)
        {
            var property = EditableProperty(registration, "BodyTemplate", typeof(CDataMember));
            return ((CDataMember)property?.GetValue(registration))?.Value;
        }

        public static bool UpdateProperty(RegistrationDescription registration, string propertyName, object value)
        {
            Type propertyType;
            object propertyValue;
            if (propertyName == "BodyTemplate" && value is string body)
            {
                propertyType = typeof(CDataMember);
                propertyValue = new CDataMember(body);
            }
            else if (propertyName == "TemplateName" && (value == null || value is string))
            {
                propertyType = typeof(string);
                propertyValue = value;
            }
            else
            {
                return false;
            }

            var property = EditableProperty(registration, propertyName, propertyType);
            if (property == null) return false;
            property.SetValue(registration, propertyValue);
            return true;
        }

        private static PropertyInfo EditableProperty(RegistrationDescription registration, string name, Type type)
        {
            var property = registration?.GetType().GetProperty(name,
                BindingFlags.Instance | BindingFlags.Public, null, type, Type.EmptyTypes, null);
            return property?.GetSetMethod() == null ? null : property;
        }
    }
}
