using System;
using System.Drawing;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ServiceBusExplorer.Helpers;

namespace ServiceBusExplorer.Forms
{
    internal sealed class EventGridPublishForm : ThemedForm
    {
        private readonly TextBox source = new TextBox { Name = "txtSource", Dock = DockStyle.Fill, MaxLength = 0, PlaceholderText = "/pilot" };
        private readonly TextBox type = new TextBox { Name = "txtType", Dock = DockStyle.Fill, MaxLength = 0, PlaceholderText = "Pilot.Example" };
        private readonly TextBox data = new TextBox
        {
            Name = "txtData", Dock = DockStyle.Fill, Multiline = true, AcceptsReturn = true,
            ScrollBars = ScrollBars.Vertical, MaxLength = 0
        };
        private readonly Label status = new Label { Name = "lblStatus", AutoSize = true };
        private readonly Button publish = new Button { Name = "btnPublish", Text = "&Publish", AutoSize = true };
        private readonly Button cancel = new Button { Name = "btnCancel", Text = "Cancel", AutoSize = true, DialogResult = DialogResult.Cancel };
        private CancellationTokenSource pending;

        internal string Outcome { get; private set; }

        internal EventGridPublishForm(PilotEventGridPublisher publisher, Func<HttpMessageHandler> createHandler, CancellationToken token)
        {
            Text = "Publish Event Grid event";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(660, 470);
            MinimumSize = new Size(450, 360);

            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 1 };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            var buttons = new FlowLayoutPanel { AutoSize = true, Anchor = AnchorStyles.Right };
            buttons.Controls.Add(publish);
            buttons.Controls.Add(cancel);
            AddRow(new Label { Name = "lblDestination", AutoSize = true, Text = "Publish to " + publisher.Destination });
            AddRow(new Label { AutoSize = true, Text = "&Source (URI reference)" });
            AddRow(source);
            AddRow(new Label { AutoSize = true, Text = "&Type" });
            AddRow(type);
            AddRow(new Label { AutoSize = true, Text = "&Data (JSON object)" });
            AddRow(data, true);
            AddRow(status);
            AddRow(buttons);
            Controls.Add(layout);
            CancelButton = cancel;
            publish.Click += async (_, __) => await PublishAsync(publisher, createHandler, token);

            void AddRow(Control control, bool fill = false)
            {
                layout.RowStyles.Add(fill ? new RowStyle(SizeType.Percent, 100) : new RowStyle(SizeType.AutoSize));
                layout.Controls.Add(control, 0, layout.RowCount++);
            }
        }

        private async Task PublishAsync(PilotEventGridPublisher publisher, Func<HttpMessageHandler> createHandler, CancellationToken token)
        {
            if (pending != null || Outcome != null || token.IsCancellationRequested) return;
            using var operation = CancellationTokenSource.CreateLinkedTokenSource(token);
            pending = operation;
            source.ReadOnly = type.ReadOnly = data.ReadOnly = true;
            publish.Enabled = false;
            status.Text = "Publishing…";
            HttpMessageHandler handler = null;
            try
            {
                handler = createHandler() ?? throw new InvalidOperationException();
                var result = await publisher.PublishAsync(handler, source.Text, type.Text, data.Text, operation.Token);
                if (result.Attempted) Outcome = result.Message;
                else if (TryResumeEditing(result.Message, operation.Token)) return;
            }
            catch (Exception) when (handler == null)
            {
                Outcome = "The Event Grid HTTP client could not start. No event was sent. Restart the pilot and try again.";
            }
            catch (Exception)
            {
                Outcome = "Event Grid publish could not be confirmed. Check the subscription before publishing again.";
            }
            finally
            {
                pending = null;
            }

            ScheduleClose();
        }

        private bool TryResumeEditing(string message, CancellationToken token)
        {
            if (token.IsCancellationRequested || IsDisposed) return false;
            status.Text = message;
            source.ReadOnly = type.ReadOnly = data.ReadOnly = false;
            publish.Enabled = true;
            return true;
        }

        private void ScheduleClose()
        {
            // Cancellation may finish inline during FormClosing. Let that close attempt unwind first.
            if (!IsDisposed && IsHandleCreated) BeginInvoke(new Action(Close));
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (pending == null) return;
            e.Cancel = e.CloseReason != CloseReason.WindowsShutDown && e.CloseReason != CloseReason.TaskManagerClosing;
            cancel.Enabled = false;
            status.Text = "Canceling… Waiting for the publish result.";
            try { pending.Cancel(); }
            catch (AggregateException) { status.Text = "Waiting for the publish result. Check the subscription before retrying."; }
        }
    }
}
