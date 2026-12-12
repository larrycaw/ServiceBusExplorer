using System;
using System.Linq;
using System.Threading;
using Azure.Messaging.ServiceBus;
using System.Threading.Tasks;
using System.Windows.Forms;
using ServiceBusExplorer.Forms;
using ServiceBusExplorer.Helpers;

namespace ServiceBusExplorer.Controls
{
    public partial class ListenerControl
    {
        private int refreshing;

        private async void timer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            if (stopping || Interlocked.Exchange(ref refreshing, 1) != 0) return;
            try
            {
                var stats = await serviceBusHelper.GetQueueRuntimePropertiesAsync(queueName, cancellationTokenSource.Token);
                if (!IsDisposed && !Disposing && !stopping)
                    BeginInvoke(new Action(() =>
                    {
                        if (shuttingDown || stopping) return;
                        propertyListView.Items.Clear();
                        propertyListView.Items.Add(new ListViewItem(new[] { MessageCount, stats.TotalMessageCount.ToString() }));
                        propertyListView.Items.Add(new ListViewItem(new[] { ActiveMessageCount, stats.ActiveMessageCount.ToString() }));
                        propertyListView.Items.Add(new ListViewItem(new[] { DeadletterCount, stats.DeadLetterMessageCount.ToString() }));
                        propertyListView.Items.Add(new ListViewItem(new[] { ScheduledMessageCount, stats.ScheduledMessageCount.ToString() }));
                    }));
            }
            catch (Exception ex) { if (!shuttingDown && !stopping) HandleException(ex); }
            finally { Interlocked.Exchange(ref refreshing, 0); }
        }

        private void ConfigurePilotListener()
        {
            btnStart.Enabled = serviceBusHelper != null && queueName != null;
            cboReceiverInspector.Enabled = false;
            cboReceivedMode.Items.Clear();
            cboReceivedMode.Items.Add("PeekLock");
            cboReceivedMode.SelectedIndex = 0;
            cboReceivedMode.Enabled = false;
            checkBoxAutoComplete.Visible = false;
            repairAndResubmitMessageToolStripMenuItem.Text = "View selected message";
            repairAndResubmitMessageToolStripMenuItem.ToolTipText = "Open the received message in the read-only viewer.";
            messagesContextMenuStrip.Items.Remove(resubmitMessageToolStripMenuItem);
            messagesContextMenuStrip.Items.Remove(resubmitSelectedMessagesInBatchModeToolStripMenuItem);
            messagesContextMenuStrip.Items.Remove(saveSelectedMessageToolStripMenuItem);
            messagesContextMenuStrip.Items.Remove(saveSelectedMessagesToolStripMenuItem);
            messageBindingList.ListChanged += (_, __) =>
            {
                if (!string.IsNullOrEmpty(messagesFilterExpression)) ApplyPilotMessageFilter(messagesFilterExpression);
            };
        }

        private async Task StartPilotQueueProcessorAsync(CancellationToken cancellationToken)
        {
            processor = await serviceBusHelper.CreateProcessorAsync(queueName,
                GetProcessorOptions(ServiceBusReceiveMode.PeekLock), cancellationToken);
            processor.ProcessMessageAsync += OnMessageAsync;
            processor.ProcessErrorAsync += OnProcessorErrorAsync;
            await processor.StartProcessingAsync(cancellationToken);
        }

        private void pictFindMessages_Click(object sender, EventArgs e)
        {
            using var dialog = new ParameterForm("Filter messages", new[] { "Message ID contains" }, new[] { messagesFilterExpression ?? "" }, new[] { true });
            if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;
            ApplyPilotMessageFilter(dialog.ParameterValues[0]);
        }

        internal void ApplyPilotMessageFilter(string filter)
        {
            messagesFilterExpression = filter;
            if (string.IsNullOrEmpty(messagesFilterExpression)) messagesBindingSource.DataSource = messageBindingList;
            else messagesBindingSource.DataSource = new SortableBindingList<DesktopMessage>(messageBindingList.Where(message =>
                message.MessageId?.IndexOf(messagesFilterExpression, StringComparison.OrdinalIgnoreCase) >= 0).ToList())
            {
                AllowNew = false, AllowEdit = false, AllowRemove = false
            };
        }
    }
}
