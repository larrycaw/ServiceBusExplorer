using System;
using System.ComponentModel;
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
        private SortableBindingList<DesktopMessage> filteredMessages;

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
            lblAutoRenewTimeout.Text = "Auto-renew (sec):";
            repairAndResubmitMessageToolStripMenuItem.Text = "View selected message";
            repairAndResubmitMessageToolStripMenuItem.ToolTipText = "Open the received message in the read-only viewer.";
            messagesContextMenuStrip.Items.Remove(resubmitMessageToolStripMenuItem);
            messagesContextMenuStrip.Items.Remove(resubmitSelectedMessagesInBatchModeToolStripMenuItem);
            messagesContextMenuStrip.Items.Remove(saveSelectedMessageToolStripMenuItem);
            messagesContextMenuStrip.Items.Remove(saveSelectedMessagesToolStripMenuItem);
            messageBindingList.ListChanged += OnPilotMessageListChanged;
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

        private bool MatchesPilotMessageFilter(DesktopMessage message) =>
            message.MessageId?.IndexOf(messagesFilterExpression, StringComparison.OrdinalIgnoreCase) >= 0;

        private void OnPilotMessageListChanged(object sender, ListChangedEventArgs e)
        {
            if (filteredMessages == null) return;
            if (e.ListChangedType == ListChangedType.ItemAdded)
            {
                var message = messageBindingList[e.NewIndex];
                if (MatchesPilotMessageFilter(message)) filteredMessages.Add(message);
                return;
            }

            ApplyPilotMessageFilter(messagesFilterExpression);
        }

        internal void ApplyPilotMessageFilter(string filter)
        {
            messagesFilterExpression = filter;
            filteredMessages = string.IsNullOrEmpty(filter) ? null :
                new SortableBindingList<DesktopMessage>(messageBindingList.Where(MatchesPilotMessageFilter).ToList())
                {
                    AllowNew = false, AllowEdit = false, AllowRemove = false
                };
            messagesBindingSource.DataSource = filteredMessages ?? messageBindingList;
        }
    }
}
