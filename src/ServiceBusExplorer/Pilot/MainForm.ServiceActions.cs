using System;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ServiceBusExplorer.Helpers;

namespace ServiceBusExplorer.Forms
{
    public partial class MainForm
    {
        private readonly Func<HttpMessageHandler> createInspectionHandler = () => new HttpClientHandler { AllowAutoRedirect = false };

        internal MainForm(string logMessage, Func<HttpMessageHandler> createInspectionHandler) : this(logMessage)
        {
            this.createInspectionHandler = createInspectionHandler;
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

        private async Task InspectEventHubAsync(CancellationToken token)
        {
            using var prompt = ServicePrompt("Inspect Event Hub", "Namespace SAS key connection string", "Event Hub name");
            if (prompt.ShowDialog(this) != DialogResult.OK) return;
            using var http = new HttpClient(createInspectionHandler());
            var result = await PilotEventHubAdministration.InspectAsync(http, prompt.ParameterValues[0], prompt.ParameterValues[1], token);
            if (!closing) WriteToLog(result);
        }
    }
}
