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
        private DesktopMessage[] menuSelection = Array.Empty<DesktopMessage>();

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
            messageBindingList.ListChanged += OnPilotMessageListChanged;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        internal Func<bool, (string Path, bool Overwrite, bool BodyOnly)> ChooseExportFile { get; set; }

        private DesktopMessage[] SelectedDeliveries() =>
            messagesDataGridView.SelectedRows.Cast<DataGridViewRow>()
                .Where(row => row.Visible && !row.IsNewRow)
                .OrderBy(row => row.Index)
                .Select(row => row.DataBoundItem)
                .OfType<DesktopMessage>()
                .ToArray();

        private void ShowPilotMessageMenu(int rowIndex)
        {
            menuSelection = Array.Empty<DesktopMessage>();
            if (shuttingDown || !messagesDataGridView.Visible || rowIndex >= messagesDataGridView.RowCount) return;
            var row = messagesDataGridView.Rows[rowIndex];
            if (!row.Visible || !(row.DataBoundItem is DesktopMessage)) return;
            if (!row.Selected)
            {
                messagesDataGridView.ClearSelection();
                messagesDataGridView.CurrentCell = row.Cells[0];
                row.Selected = true;
            }

            menuSelection = SelectedDeliveries();
            if (menuSelection.Length == 0) return;
            var single = menuSelection.Length == 1;
            repairAndResubmitMessageToolStripMenuItem.Visible = single;
            toolStripSeparator1.Visible = single;
            saveSelectedMessageToolStripMenuItem.Visible = single;
            saveSelectedMessagesToolStripMenuItem.Visible = !single;
            messagesContextMenuStrip.Show(Cursor.Position);
        }

        // Filtering, sorting or a nested modal message loop can rebind an index to another delivery.
        private bool StillSelected(DesktopMessage[] selection) =>
            !shuttingDown && messagesDataGridView.Visible && selection.SequenceEqual(SelectedDeliveries());

        private void ViewSelectedMessage()
        {
            if (menuSelection.Length != 1 || !StillSelected(menuSelection)) return;
            using var viewer = MessageForm.CreateViewer(queueName, menuSelection[0], writeToLog);
            viewer.ShowDialog(FindForm());
        }

        private void saveSelectedMessageToolStripMenuItem_Click(object sender, EventArgs e) => SaveSelection(batch: false);

        private void saveSelectedMessagesToolStripMenuItem_Click(object sender, EventArgs e) => SaveSelection(batch: true);

        private void SaveSelection(bool batch)
        {
            var selection = menuSelection;
            if (selection.Length == 0 || (selection.Length > 1) != batch || !StillSelected(selection)) return;
            MessageExportDialog.Save(this, saveFileDialog, selection, ChooseExportFile,
                writeToLog, () => StillSelected(selection));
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
            if (e.ListChangedType == ListChangedType.Reset) menuSelection = Array.Empty<DesktopMessage>();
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
