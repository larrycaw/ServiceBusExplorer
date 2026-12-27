using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using ServiceBusExplorer.Helpers;
using Microsoft.Azure.NotificationHubs;
using Microsoft.Azure.NotificationHubs.Messaging;

namespace ServiceBusExplorer.Forms
{
    public partial class MainForm
    {
        internal Func<HttpMessageHandler> CreateServiceHandler { get; } =
            () => new HttpClientHandler { AllowAutoRedirect = false };

        internal MainForm(string logMessage, Func<HttpMessageHandler> createServiceHandler) : this(logMessage)
        {
            CreateServiceHandler = createServiceHandler;
        }

        private void AddPilotServiceAction(string title, Func<CancellationToken, Task> action)
        {
            var item = fileToolStripMenuItem.DropDownItems.Add(title);
            item.Click += async (_, __) =>
            {
                if (closing || !item.Enabled) return;
                item.Enabled = false;
                try { await action(lifetime.Token); }
                catch (Exception ex) { if (!closing) WriteToLog($"{title} failed ({ex.GetType().Name})."); }
                finally { if (!closing && !IsDisposed) item.Enabled = true; }
            };
        }

        private ParameterForm ServicePrompt(string title, params string[] fields)
        {
            var prompt = new ParameterForm(title, fields, new string[fields.Length], new bool[fields.Length]);
            try
            {
                ((TextBox)prompt.Controls.Find("txt" + fields[0], true).Single()).UseSystemPasswordChar = true;
                return prompt;
            }
            catch
            {
                prompt.Dispose();
                throw;
            }
        }

        private Task PublishEventGridEventAsync(CancellationToken token)
        {
            PilotEventGridPublisher publisher;
            using (var prompt = ServicePrompt("Publish Event Grid event", "Topic access key", "Namespace HTTPS endpoint", "Topic name"))
            {
                if (prompt.ShowDialog(this) != DialogResult.OK || token.IsCancellationRequested) return Task.CompletedTask;
                var values = prompt.ParameterValues;
                if (!PilotEventGridPublisher.TryCreate(values[1], values[2], values[0], out publisher, out var error))
                {
                    WriteToLog(error);
                    return Task.CompletedTask;
                }
            }

            using var editor = new EventGridPublishForm(publisher, CreateServiceHandler, token);
            editor.ShowDialog(this);
            if (editor.Outcome != null) WriteToLog(editor.Outcome);
            return Task.CompletedTask;
        }

        internal delegate Task<int> CheckpointReader(string connectionString, string hub, string group, string partitionId,
            int maxCount, Func<Azure.Messaging.EventHubs.EventData, Task> process, CancellationToken token,
            Func<string, Task<LegacyCheckpointChoice>> confirmShortNamespace);

        private readonly CheckpointReader readCheckpoint = DesktopEventHubReader.ReadAsync;

        internal MainForm(string logMessage, CheckpointReader readCheckpoint) : this(logMessage)
        {
            this.readCheckpoint = readCheckpoint;
        }

        private Uri ValidateCheckpointTarget(string connectionString, string hub)
        {
            try { return PilotEventHubAdministration.HubUri(connectionString, hub); }
            catch (Exception ex) when (ex is ArgumentException || ex is FormatException)
            {
                if (!closing) WriteToLog("Invalid Event Hub input. Enter a public namespace SAS key connection string and a single Event Hub name.");
                return null;
            }
        }

        private async Task ReadCheckpointEventAsync(CancellationToken token)
        {
            using var prompt = ServicePrompt("Read next event and advance checkpoint", "Namespace SAS key connection string",
                "Event Hub name", "Consumer group", "Partition ID");
            if (prompt.ShowDialog(this) != DialogResult.OK) return;
            var values = prompt.ParameterValues;
            var target = ValidateCheckpointTarget(values[0], values[1]);
            if (target == null) return;

            var outcome = await InspectCheckpointAsync(target, values, token);
            if (!closing) WriteToLog(outcome);
        }

        private Task PreviewCheckpointAsync(Azure.Messaging.EventHubs.EventData data, CancellationToken token) =>
            InvokeAsync(() =>
            {
                token.ThrowIfCancellationRequested();
                using var preview = new CheckpointEventForm(data);
                if (preview.ShowDialog(this) != DialogResult.OK) throw new OperationCanceledException();
            }, token);

        private async Task<string> InspectCheckpointAsync(Uri target, System.Collections.Generic.IList<string> values, CancellationToken token)
        {
            try
            {
                int count = await readCheckpoint(values[0], values[1], values[2], values[3], 1,
                    data => PreviewCheckpointAsync(data, token), token,
                    shortName => InvokeAsync(() => MessageBox.Show(this,
                        $"Use the checkpoint stored as '{shortName}' for {target.Host}/{values[1]} " +
                        $"(group {values[2]}, partition {values[3]})? The short name does not identify the cloud. " +
                        "Choose Yes only if this checkpoint belongs to this namespace. No uses the exact host checkpoint, or starts at the earliest event.",
                        "Confirm legacy checkpoint", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question,
                        MessageBoxDefaultButton.Button3) switch
                    {
                        DialogResult.Yes => LegacyCheckpointChoice.UseLegacy,
                        DialogResult.No => LegacyCheckpointChoice.UseExactHost,
                        _ => LegacyCheckpointChoice.Cancel
                    }, token));
                return count == 0 ? "No new event at this checkpoint." : "Event Hub checkpoint advanced.";
            }
            catch (UnauthorizedAccessException)
            {
                return "Event Hub access denied. Check that the SAS policy grants Listen for this Event Hub.";
            }
            catch (AmbiguousCheckpointException error) { return error.Message; }
            catch (Exception ex) when (ex is System.IO.IOException || ex is Newtonsoft.Json.JsonException)
            {
                return "Checkpoint access failed. Check file access, reconcile changes from other sessions and reopen the reader.";
            }
            catch (CheckpointConfirmationException error) { return error.Message; }
            catch (OperationCanceledException) { return "The checkpoint was not advanced."; }
        }

        private readonly Func<HttpClient> createRegistrationHttp = () =>
            new HttpClient(new HttpClientHandler { AllowAutoRedirect = false });
        private bool registrationUpdatePending;
        private bool closeAfterRegistrationUpdate;

        internal MainForm(string logMessage, Func<HttpClient> createRegistrationHttp) : this(logMessage)
        {
            this.createRegistrationHttp = createRegistrationHttp;
        }

        private async Task EditRegistrationAsync(CancellationToken token)
        {
            using var prompt = ServicePrompt("Open registration", "Notification Hubs connection string", "Hub name", "Registration ID");
            if (prompt.ShowDialog(this) != DialogResult.OK) return;
            var values = prompt.ParameterValues;
            using var http = createRegistrationHttp();
            var client = RegistrationTemplateEditor.CreateClient(values[0], values[1], http);
            await EditRegistrationAsync(client, values[2], token);
        }

        internal async Task EditRegistrationAsync(INotificationHubClient client, string registrationId, CancellationToken token)
        {
            var registration = await client.GetRegistrationAsync<RegistrationDescription>(registrationId, token);
            if (closing || token.IsCancellationRequested) return;
            var original = ReadRegistrationTemplate(registration, registrationId);
            if (original == null) return;
            using var editor = new TextForm($"Edit registration {registrationId}",
                "JSON body template (unsaved edits are lost on exit)", original, hideOpen: true);
            editor.ValidateJsonTemplateOnSave(original, RegistrationTemplateEditor.RequiresJsonObject(registration));
            if (editor.ShowDialog(this) != DialogResult.OK || editor.Content == original) return;
            await SaveRegistrationAsync(client, registration, editor.Content, token);
        }

        private string ReadRegistrationTemplate(RegistrationDescription registration, string registrationId)
        {
            if (!string.Equals(registration.RegistrationId, registrationId, StringComparison.Ordinal))
            {
                WriteToLog("The returned registration ID does not match. Reopen with the exact ID, including capitalization.");
                return null;
            }
            if (string.IsNullOrWhiteSpace(registration.ETag) || registration.ETag == "*")
            {
                WriteToLog("The registration has no usable version. Reload it before editing.");
                return null;
            }
            var original = RegistrationTemplateEditor.ReadBody(registration);
            if (!string.IsNullOrWhiteSpace(original) && !IsXmlTemplate(original))
                return original;

            WriteToLog("This registration has no existing JSON body template to edit.");
            return null;
        }

        private static bool IsXmlTemplate(string value)
        {
            if (!value.TrimStart().StartsWith("<", StringComparison.Ordinal)) return false;
            try
            {
                using var input = new StringReader(value);
                using var reader = XmlReader.Create(input, new XmlReaderSettings
                {
                    DtdProcessing = DtdProcessing.Prohibit,
                    XmlResolver = null
                });
                while (reader.Read()) { }
                return true;
            }
            catch (XmlException)
            {
                // Keep malformed content available for repair; saving still requires valid JSON.
                return false;
            }
        }

        private async Task SaveRegistrationAsync(INotificationHubClient client, RegistrationDescription registration,
            string content, CancellationToken token)
        {
            bool resumeClose = false;
            try
            {
                token.ThrowIfCancellationRequested();
                if (!RegistrationTemplateEditor.UpdateProperty(registration, "BodyTemplate", content))
                    throw new InvalidOperationException("The registration has no editable template.");
                registrationUpdatePending = true;
                await client.UpdateRegistrationAsync(registration, token);
                resumeClose = closeAfterRegistrationUpdate;
            }
            catch (Exception ex)
            {
                if (!closing && !IsDisposed)
                {
                    var reason = RegistrationFailureGuidance(ex, registrationUpdatePending);
                    TextForm.ShowRegistrationDraft(this, registration.RegistrationId, content);
                    if (closeAfterRegistrationUpdate)
                        WriteToLog("Close canceled because the registration update was not confirmed.");
                    WriteToLog(reason + " Your draft is open. Reopen the registration and compare your edits before saving.");
                }
                return;
            }
            finally
            {
                registrationUpdatePending = false;
                if (closeAfterRegistrationUpdate)
                {
                    closeAfterRegistrationUpdate = false;
                    if (!closing && !IsDisposed) Enabled = true;
                }
            }
            if (closing || IsDisposed) return;
            WriteToLog("Updated registration " + registration.RegistrationId + ".");
            if (resumeClose && OwnedForms.Length == 0) Close();
        }

        private static string RegistrationFailureGuidance(Exception error, bool reachedClient)
        {
            if (!reachedClient)
                return error is OperationCanceledException
                    ? "The update was canceled before sending."
                    : "The template could not be prepared. No update was sent.";

            // Once the SDK is called, an interruption cannot tell us whether a PUT took effect.
            return (error as MessagingException)?.Detail?.HttpStatusCode switch
            {
                HttpStatusCode.PreconditionFailed => "The registration version changed.",
                HttpStatusCode.Conflict => "HTTP 409. Registration updates may be rate limited. Wait before reopening.",
                HttpStatusCode.TooManyRequests => "The service is throttling updates. Wait before reopening.",
                _ => "The registration update could not be confirmed."
            };
        }

        private async Task InspectEventHubAsync(CancellationToken token)
        {
            using var prompt = ServicePrompt("Inspect Event Hub", "Namespace SAS key connection string", "Event Hub name");
            if (prompt.ShowDialog(this) != DialogResult.OK) return;
            using var http = new HttpClient(CreateServiceHandler());
            var result = await PilotEventHubAdministration.InspectAsync(http, prompt.ParameterValues[0], prompt.ParameterValues[1], token);
            if (!closing) WriteToLog(result);
        }
    }
}
