using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ServiceBusExplorer.Controls;
using ServiceBusExplorer.Enums;
using ServiceBusExplorer.Helpers;
using ServiceBusExplorer.UIHelpers;
using ServiceBusExplorer.UIHelpers.Theming;

namespace ServiceBusExplorer.Forms
{
    public partial class MainForm
    {
        private DesktopServiceBusConnection connection;
        private readonly CancellationTokenSource lifetime = new CancellationTokenSource();
        private readonly List<string> queues = new List<string>();
        private readonly HashSet<Task> pendingConnectionReads = new HashSet<Task>();
        private Task pendingConnectionChange = Task.CompletedTask;
        private bool closing;
        private bool readyToClose;

        public static MainForm SingletonMainForm => mainSingletonMainForm;
        public BodyType MessageBodyType => BodyType.String;
        private string SelectedQueue => serviceBusTreeView.SelectedNode?.Tag as string;

        public MainForm(string logMessage) : this()
        {
            ThemeManager.RegisterComponents(components);
            connectUsingEntraToolStripMenuItem.Visible = false;
            savedConnectionsToolStripMenuItem.Visible = false;
            logOutFromEntraToolStripMenuItem.Visible = false;
            manageArmEventHubMenuItem.Visible = false;
            optionsToolStripMenuItem.Visible = false;
            linkLabelNewVersionAvailable.Visible = false;
            actionsToolStripMenuItem.DropDownItems.Clear();
            actionsToolStripMenuItem.DropDownItems.Add("Compose message", null, sendMessage_Click);
            actionsToolStripMenuItem.DropDownItems.Add("Open queue listener", null, createEntityListenerMenuItem_Click);
            var theme = new ToolStripMenuItem("Theme");
            foreach (ThemeMode mode in Enum.GetValues(typeof(ThemeMode)))
                theme.DropDownItems.Add(mode.ToString(), null, (_, __) => ThemeManager.SetThemeMode(mode));
            viewToolStripMenuItem.DropDownItems.Add(theme);
            queueContextMenuStrip.Items.Clear();
            queueContextMenuStrip.Items.Add("Peek message", null, async (_, __) => await PeekMessageAsync());
            serviceBusTreeView.AfterSelect += (_, __) => UpdateQueueActions();
            queueContextMenuStrip.Items.Add("Compose message", null, sendMessage_Click);
            queueContextMenuStrip.Items.Add("Create listener", null, createEntityListenerMenuItem_Click);
            serviceBusTreeView.NodeMouseDoubleClick += async (_, e) =>
            {
                if (e.Node.Tag is string)
                {
                    serviceBusTreeView.SelectedNode = e.Node;
                    await PeekMessageAsync();
                }
            };
            dashboardControl.OnRefreshRequested = RefreshQueuesAsync;
            dashboardControl.OnSyncWithTreeViewChanged = () => dashboardControl.ApplyFilter(filterTreeViewTextBox.Text);
            dashboardControl.OnRowSelected = dashboardControl.OnRowDoubleClicked = (name, type) =>
            {
                var node = serviceBusTreeView.Nodes.Find(name, true).FirstOrDefault();
                if (node == null && !string.IsNullOrEmpty(filterTreeViewTextBox.Text))
                {
                    filterTreeViewTextBox.Text = string.Empty;
                    node = serviceBusTreeView.Nodes.Find(name, true).FirstOrDefault();
                }
                serviceBusTreeView.SelectedNode = node;
                // Clearing SelectedNode does not raise AfterSelect.
                UpdateQueueActions();
            };
            toolStripStatusLabel.Text = ".NET 10 Windows pilot";
            UpdateQueueActions();
            WriteToLog(logMessage);
            WriteToLog("Use File > Connect with a namespace SAS connection string, then select a non-session queue.");
        }

        public void WriteToLog(string message, bool async = true)
        {
            if (string.IsNullOrWhiteSpace(message) || IsDisposed) return;
            if (InvokeRequired) { BeginInvoke(new Action(() => WriteToLog(message))); return; }
            lstLog.Items.Add(message);
            lstLog.TopIndex = lstLog.Items.Count - 1;
        }

        private void MainForm_Shown(object sender, EventArgs e) { }

        private async void connectUsingSASToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string connectionString;
            using (var prompt = new ParameterForm("Connect to Service Bus", new[] { "Namespace SAS connection string" },
                       new[] { "" }, new[] { false }))
            {
                foreach (TextBox input in prompt.Controls.Find("mainPanel", true).SelectMany(c => c.Controls.OfType<TextBox>()))
                    input.UseSystemPasswordChar = true;
                if (prompt.ShowDialog(this) != DialogResult.OK) return;
                connectionString = prompt.ParameterValues[0];
            }
            await ConnectAsync(connectionString);
        }

        private Task ConnectAsync(string connectionString)
        {
            return ConnectAsync(() => new DesktopServiceBusConnection(connectionString),
                (candidate, token) => candidate.GetQueuesAsync(token));
        }

        internal Task ConnectAsync(Func<DesktopServiceBusConnection> createConnection,
            Func<DesktopServiceBusConnection, CancellationToken, Task<IReadOnlyList<string>>> discoverQueues)
        {
            if (closing)
                return Task.CompletedTask;
            if (!pendingConnectionChange.IsCompleted)
            {
                WriteToLog("A connection change is already in progress. Wait for it to finish before connecting again.");
                return Task.CompletedTask;
            }
            if (HasOpenConnectionWindows())
                return Task.CompletedTask;
            return pendingConnectionChange = SwitchConnectionAsync(createConnection, discoverQueues);
        }

        private bool HasOpenConnectionWindows()
        {
            if (OwnedForms.Length == 0) return false;
            WriteToLog("Close the open message or listener windows before switching connections.");
            return true;
        }

        private async Task SwitchConnectionAsync(Func<DesktopServiceBusConnection> createConnection,
            Func<DesktopServiceBusConnection, CancellationToken, Task<IReadOnlyList<string>>> discoverQueues)
        {
            DesktopServiceBusConnection release = null;
            Task[] readsToDrain = Array.Empty<Task>();
            try
            {
                var candidate = release = createConnection();
                var names = await discoverQueues(candidate, lifetime.Token);
                // Discovery yields the UI thread. A peek, editor or listener can open on the old connection.
                if (closing || HasOpenConnectionWindows()) return;
                release = connection;
                readsToDrain = pendingConnectionReads.ToArray();
                connection = candidate;
                serviceBusTreeView.SelectedNode = null;
                dashboardControl.ShowQueues(Array.Empty<Azure.Messaging.ServiceBus.Administration.QueueRuntimeProperties>(), filterTreeViewTextBox.Text);
                ShowQueueTree(names);
                await RefreshDashboardAsync();
            }
            catch (ArgumentException)
            {
                if (!closing) WriteToLog("Enter a namespace SAS connection string with a shared access key name and key.");
            }
            catch (FormatException)
            {
                if (!closing) WriteToLog("Enter a valid namespace SAS connection string.");
            }
            catch (Azure.RequestFailedException ex)
            {
                if (!closing) WriteToLog($"Queue discovery failed (HTTP {ex.Status}). Check the namespace and SAS policy permissions.");
            }
            catch (Exception ex)
            {
                if (!closing) WriteToLog($"Connection failed ({ex.GetType().Name}).");
            }
            finally
            {
                if (release != null)
                {
                    try { await Task.WhenAll(readsToDrain); }
                    catch { /* The original read handlers report errors for the active connection. */ }
                    await release.DisposeAsync();
                }
            }
        }

        private void ShowQueueTree(IEnumerable<string> names)
        {
            queues.Clear();
            queues.AddRange(names);
            filterTreeViewTextBox_TextChanged(this, EventArgs.Empty);
            UpdateQueueActions();
            SetTitle(connection.FullyQualifiedNamespace, "Service Bus");
        }

        private void filterTreeViewTextBox_TextChanged(object sender, EventArgs e)
        {
            if (connection == null) return;
            var selected = SelectedQueue;
            serviceBusTreeView.BeginUpdate();
            try
            {
                serviceBusTreeView.Nodes.Clear();
                var root = serviceBusTreeView.Nodes.Add(connection.FullyQualifiedNamespace);
                var group = root.Nodes.Add("Queues");
                foreach (string queue in queues.Where(name => name.Contains(filterTreeViewTextBox.Text, StringComparison.OrdinalIgnoreCase)))
                    group.Nodes.Add(new TreeNode(queue) { Name = queue, Tag = queue, ContextMenuStrip = queueContextMenuStrip });
                root.ExpandAll();
                if (selected != null) serviceBusTreeView.SelectedNode = group.Nodes[selected];
                UpdateQueueActions();
                dashboardControl.ApplyFilter(filterTreeViewTextBox.Text);
            }
            finally { serviceBusTreeView.EndUpdate(); }
        }

        private async Task<T> TrackConnectionReadAsync<T>(Task<T> read)
        {
            pendingConnectionReads.Add(read);
            try { return await read; }
            finally { pendingConnectionReads.Remove(read); }
        }

        private async Task RefreshDashboardAsync()
        {
            var current = connection;
            if (current == null) return;
            try
            {
                var stats = await TrackConnectionReadAsync(current.GetQueueRuntimePropertiesAsync(queues.ToArray(), lifetime.Token));
                if (!closing && current == connection) dashboardControl.ShowQueues(stats, filterTreeViewTextBox.Text);
            }
            catch (Exception ex) { if (!closing && current == connection) HandleException(ex); }
        }

        private async Task RefreshQueuesAsync()
        {
            var current = connection;
            if (current == null) return;
            try
            {
                var names = await TrackConnectionReadAsync(current.GetQueuesAsync(lifetime.Token));
                if (!closing && current == connection) { ShowQueueTree(names); await RefreshDashboardAsync(); }
            }
            catch (Exception ex) { if (!closing && current == connection) HandleException(ex); }
        }

        private async void refreshEntity_Click(object sender, EventArgs e) => await RefreshQueuesAsync();
        private async void refreshEntityMenuItem_Click(object sender, EventArgs e) => await RefreshQueuesAsync();
        private void serviceBusTreeView_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e) => serviceBusTreeView.SelectedNode = e.Node;

        private void UpdateQueueActions()
        {
            actionsToolStripMenuItem.Enabled = !closing && connection != null && SelectedQueue != null;
        }

        internal async Task PeekMessageAsync()
        {
            var current = connection;
            var queue = SelectedQueue;
            if (closing || current == null || queue == null) return;
            try
            {
                var message = await TrackConnectionReadAsync(current.PeekMessageAsync(queue, lifetime.Token));
                if (closing || current != connection) return;
                if (message == null) WriteToLog($"Queue {queue} has no messages to peek.");
                else MessageForm.CreatePeekViewer(queue, message, WriteToLog).Show(this);
            }
            catch (Exception ex) { if (!closing && current == connection) HandleException(ex); }
        }

        private void sendMessage_Click(object sender, EventArgs e)
        {
            var queue = SelectedQueue;
            if (closing || connection == null || queue == null) return;
            MessageForm.CreateComposer(queue, connection, WriteToLog).Show(this);
        }

        private void createEntityListenerMenuItem_Click(object sender, EventArgs e)
        {
            var queue = SelectedQueue;
            if (closing || connection == null || queue == null) return;
            var listener = new ListenerControl(WriteToLog, null, null, connection, queue) { Dock = DockStyle.Fill };
            var window = new ThemedForm { Text = $"Listener for queue {queue}", Icon = Icon, ClientSize = listener.Size };
            window.Controls.Add(listener);
            var shutdownPending = false;
            var readyToCloseListener = false;
            window.FormClosing += async (_, args) =>
            {
                if (args.Cancel || readyToCloseListener ||
                    args.CloseReason == CloseReason.WindowsShutDown ||
                    args.CloseReason == CloseReason.TaskManagerClosing)
                    return;

                args.Cancel = true;
                if (shutdownPending) return;
                shutdownPending = true;
                try { await listener.ShutdownAsync(); }
                catch (Exception ex) { HandleException(ex); }
                finally
                {
                    readyToCloseListener = true;
                    if (!window.IsDisposed && window.IsHandleCreated) window.BeginInvoke(new Action(window.Close));
                }
            };
            window.Show(this);
        }

        private async void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (readyToClose) return;
            if (e.CloseReason == CloseReason.WindowsShutDown || e.CloseReason == CloseReason.TaskManagerClosing)
            {
                closing = true;
                try { lifetime.Cancel(); }
                catch (Exception ex) { HandleException(ex); }
                ListenerShutdownCoordinator.Shared.StopForSystemShutdown(() => { }, HandleException);
                return;
            }

            e.Cancel = true;
            if (OwnedForms.OfType<MessageForm>().Any(form => form.IsSending))
            {
                WriteToLog("Wait for the active message send to finish before closing.");
                return;
            }
            if (closing) return;
            closing = true;
            foreach (var form in OwnedForms.OfType<MessageForm>()) form.SetOwnerClosing(true);
            UpdateQueueActions();
            lifetime.Cancel();
            try
            {
                await pendingConnectionChange;
                await ListenerShutdownCoordinator.Shared.StopAndPersistAsync(() => { }, HandleException);
                if (connection != null) await connection.DisposeAsync();
                connection = null;
                readyToClose = true;
                BeginInvoke(new Action(Close));
            }
            catch (Exception ex)
            {
                closing = false;
                foreach (var form in OwnedForms.OfType<MessageForm>()) form.SetOwnerClosing(false);
                UpdateQueueActions();
                HandleException(ex);
            }
        }
    }
}
