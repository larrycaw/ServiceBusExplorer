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
