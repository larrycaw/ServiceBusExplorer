using System;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Azure;
using Azure.Messaging.ServiceBus;
using Azure.Messaging.ServiceBus.Administration;
using FastColoredTextBoxNS;
using ServiceBusExplorer.Controls;
using ServiceBusExplorer.Forms;
using ServiceBusExplorer.Helpers;
using Xunit;

namespace ServiceBusExplorer.Pilot.Tests;

public sealed class PilotQueueTests
{
    private const string NamespaceSas =
        "Endpoint=sb://pilot.servicebus.windows.net/;SharedAccessKeyName=offline;SharedAccessKey=b2ZmbGluZQ==";

    [Fact]
    public async Task AcceptsANamespaceKeyWithoutOpeningANetworkConnection()
    {
        await using var connection = new DesktopServiceBusConnection(NamespaceSas);
        Assert.Equal("pilot.servicebus.windows.net", connection.FullyQualifiedNamespace);
    }

    [Theory]
    [InlineData(NamespaceSas + ";EntityPath=queue")]
    [InlineData("Endpoint=sb://pilot.servicebus.windows.net/")]
    [InlineData("Endpoint=sb://pilot.servicebus.windows.net/queue;SharedAccessKeyName=offline;SharedAccessKey=b2ZmbGluZQ==")]
    public void RejectsCredentialsOutsideThePilotScope(string connectionString)
    {
        Assert.ThrowsAny<ArgumentException>(() => new DesktopServiceBusConnection(connectionString));
    }

    [Theory]
    [InlineData("session", typeof(InvalidOperationException))]
    [InlineData("unknown", typeof(RequestFailedException))]
    [InlineData("blocked", typeof(RequestFailedException))]
    public async Task RefusesUnsupportedOrUnverifiedQueuesBeforeOpeningDataLinks(string queue, Type expectedError)
    {
        var broker = new Broker();
        await using var connection = new DesktopServiceBusConnection(broker, new QueueCatalog());
        Assert.Equal(new[] { "primary", "secondary" }, await connection.GetQueuesAsync(default));
        var options = new ServiceBusProcessorOptions { ReceiveMode = ServiceBusReceiveMode.ReceiveAndDelete };

        await Assert.ThrowsAsync(expectedError, () => connection.PeekMessageAsync(queue, default));
        await Assert.ThrowsAsync(expectedError, () => connection.SendAsync(queue, new ServiceBusMessage("fresh"), default));
        await Assert.ThrowsAsync(expectedError, () => connection.CreateProcessorAsync(queue, options, default));
        Assert.Equal(0, broker.LinksOpened);
    }

    [Fact]
    public Task DisconnectedAndRootSelectionsCannotOpenMessageWindows() => OnDesktopThread(async () =>
    {
        using var main = new MainForm(null);
        main.Show();
        var actions = FindActions(main);
        Assert.False(actions.Enabled);
        await main.PeekMessageAsync();
        Assert.Empty(main.OwnedForms);

        await ConnectAsync(main, new Broker());
        var tree = Find<TreeView>(main, "serviceBusTreeView");
        tree.SelectedNode = tree.Nodes[0];
        Assert.False(actions.Enabled);
        await main.PeekMessageAsync();
        Assert.Empty(main.OwnedForms);
        await CloseAsync(main);
    });

    [Fact]
    public Task PeekIsReadOnlyAndASeparateComposerSendsOnlyToItsBoundQueue() => OnDesktopThread(async () =>
    {
        using var main = new MainForm(null);
        var broker = new Broker();
        main.Show();
        await ConnectAsync(main, broker);
        var tree = Find<TreeView>(main, "serviceBusTreeView");
        var queues = tree.Nodes[0].Nodes[0].Nodes;
        Assert.Equal(2, queues.Count);
        tree.SelectedNode = queues["primary"];
        await main.PeekMessageAsync();
        var viewer = Assert.IsType<MessageForm>(Assert.Single(main.OwnedForms));
        var preview = Find<FastColoredTextBox>(viewer, "txtMessageText");
        Assert.True(preview.ReadOnly);
        Assert.Equal("already queued", preview.Text);
        Assert.True(Find<DataGridView>(viewer, "propertiesDataGridView").ReadOnly);
        var headers = Find<PropertyGrid>(viewer, "messagePropertyGrid").SelectedObject;
        Assert.All(TypeDescriptor.GetProperties(headers).Cast<PropertyDescriptor>(), property => Assert.True(property.IsReadOnly));
        Assert.False(Find<Button>(viewer, "btnSubmit").Visible);
        Assert.Throws<InvalidOperationException>(() => viewer.CreateMessageForSend());
        await viewer.SendComposedMessageAsync();
        Assert.Equal(1, broker.Receiver.Peeks);
        Assert.Equal(0, broker.Receiver.Completions);
        Assert.Null(broker.Sent);

        FindActions(main).DropDownItems[0].PerformClick();
        var composer = Assert.IsType<MessageForm>(Assert.Single(main.OwnedForms, form => form != viewer));
        var editor = Find<FastColoredTextBox>(composer, "txtMessageText");
        Assert.Empty(editor.Text);
        Assert.False(editor.ReadOnly);
        editor.Text = "fresh";
        tree.SelectedNode = queues["secondary"];
        await composer.SendComposedMessageAsync();
        Assert.Equal("primary", broker.LastSenderQueue);
        Assert.Equal("fresh", broker.Sent.Body.ToString());
        Assert.NotEqual("received-id", broker.Sent.MessageId);
        Assert.Empty(broker.Sent.ApplicationProperties);

        var replacement = new Broker();
        await ConnectAsync(main, replacement);
        Assert.Equal(0, replacement.LinksOpened);
        Assert.False(broker.Disposed);
        composer.Close();
        viewer.Close();
        await CloseAsync(main);
        Assert.True(broker.Disposed);
    });

    [Fact]
    public Task ListenerStartsInPeekLockAndCompletesThroughTheReceivedDelivery() => OnDesktopThread(async () =>
    {
        using var main = new MainForm(null);
        var broker = new Broker();
        main.Show();
        await ConnectAsync(main, broker);
        var tree = Find<TreeView>(main, "serviceBusTreeView");
        tree.SelectedNode = tree.Nodes[0].Nodes[0].Nodes["primary"];
        FindActions(main).DropDownItems[1].PerformClick();
        var window = Assert.Single(main.OwnedForms);
        var listener = Assert.IsType<ListenerControl>(Assert.Single(window.Controls));
        var mode = Find<ComboBox>(listener, "cboReceivedMode");
        Assert.False(mode.Enabled);
        Assert.Equal("PeekLock", Assert.Single(mode.Items));
        Find<Button>(listener, "btnStart").PerformClick();
        Assert.NotNull(broker.Processor);
        Assert.Equal("primary", broker.ProcessorQueue);
        Assert.Equal(ServiceBusReceiveMode.PeekLock, broker.ProcessorOptions.ReceiveMode);
        Assert.False(broker.ProcessorOptions.AutoCompleteMessages);
        await broker.Processor.DeliverAsync(broker.Receiver);
        Assert.Equal(1, broker.Receiver.Completions);
        Assert.Equal("received-id", broker.Receiver.Completed.MessageId);
        await CloseAsync(window);
        await CloseAsync(main);
    });

    [Fact]
    public async Task QueueClientForcesPeekLockEvenWithAnUnsupportedCallerOption()
    {
        var broker = new Broker();
        await using var connection = new DesktopServiceBusConnection(broker, new QueueCatalog());
        await using var processor = await connection.CreateProcessorAsync("primary",
            new ServiceBusProcessorOptions { ReceiveMode = ServiceBusReceiveMode.ReceiveAndDelete }, default);
        Assert.Equal(ServiceBusReceiveMode.PeekLock, broker.ProcessorOptions.ReceiveMode);
    }

    private static T Find<T>(Control parent, string name) where T : Control =>
        Assert.IsType<T>(Assert.Single(parent.Controls.Find(name, true)));

    private static ToolStripMenuItem FindActions(Form form) =>
        Assert.IsType<ToolStripMenuItem>(Assert.Single(form.Controls.OfType<MenuStrip>()).Items["actionsToolStripMenuItem"]);

    private static Task ConnectAsync(MainForm main, Broker broker) =>
        main.ConnectAsync(() => new DesktopServiceBusConnection(broker, new QueueCatalog()),
            (connection, token) => connection.GetQueuesAsync(token));

    private static async Task CloseAsync(Form form)
    {
        var closed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        form.FormClosed += (_, _) => closed.TrySetResult();
        form.Close();
        await closed.Task.WaitAsync(TimeSpan.FromSeconds(5));
    }

    private static Task OnDesktopThread(Func<Task> action)
    {
        var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(() =>
        {
            using var dispatcher = new Control();
            dispatcher.CreateControl();
            dispatcher.BeginInvoke(new Action(async () =>
            {
                try { await action(); completion.SetResult(); }
                catch (Exception error) { completion.SetException(error); }
                finally { Application.ExitThread(); }
            }));
            Application.Run();
        }) { IsBackground = true };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        return completion.Task.WaitAsync(TimeSpan.FromSeconds(30));
    }

    private sealed class QueueCatalog : ServiceBusAdministrationClient
    {
        public override AsyncPageable<QueueProperties> GetQueuesAsync(CancellationToken cancellationToken = default) =>
            AsyncPageable<QueueProperties>.FromPages(new[] { Page<QueueProperties>.FromValues(
                new[] { Queue("primary"), Queue("session"), Queue("secondary") }, null, null) });

        public override AsyncPageable<QueueRuntimeProperties> GetQueuesRuntimePropertiesAsync(CancellationToken cancellationToken = default) =>
            AsyncPageable<QueueRuntimeProperties>.FromPages(Array.Empty<Page<QueueRuntimeProperties>>());

        public override Task<Response<QueueProperties>> GetQueueAsync(string name, CancellationToken cancellationToken = default)
        {
            return name switch
            {
                "primary" or "secondary" or "session" => Task.FromResult(Response.FromValue(Queue(name), null)),
                "blocked" => Task.FromException<Response<QueueProperties>>(new RequestFailedException(403, "Forbidden")),
                _ => Task.FromException<Response<QueueProperties>>(new RequestFailedException(404, "Unknown queue"))
            };
        }

        private static QueueProperties Queue(string name) => ServiceBusModelFactory.QueueProperties(name,
            TimeSpan.FromMinutes(1), 1024, false, name == "session", TimeSpan.FromDays(1), TimeSpan.MaxValue, false,
            TimeSpan.FromMinutes(10), 10, true, EntityStatus.Active, null, null, userMetadata: "", enablePartitioning: false);
    }

    private sealed class Broker : ServiceBusClient
    {
        internal readonly RecordingReceiver Receiver = new();
        internal ServiceBusMessage Sent;
        internal string LastSenderQueue;
        internal string ProcessorQueue;
        internal ServiceBusProcessorOptions ProcessorOptions;
        internal RecordingProcessor Processor;
        internal int LinksOpened;
        internal bool Disposed;

        public override string FullyQualifiedNamespace => "pilot.servicebus.windows.net";

        public override ServiceBusReceiver CreateReceiver(string queueName)
        {
            LinksOpened++;
            return Receiver;
        }

        public override ServiceBusSender CreateSender(string queueName)
        {
            LinksOpened++;
            LastSenderQueue = queueName;
            return new RecordingSender(message => Sent = message);
        }

        public override ServiceBusProcessor CreateProcessor(string queueName, ServiceBusProcessorOptions options = default)
        {
            LinksOpened++;
            ProcessorQueue = queueName;
            ProcessorOptions = options;
            return Processor = new RecordingProcessor();
        }

        public override ValueTask DisposeAsync()
        {
            Disposed = true;
            return ValueTask.CompletedTask;
        }
    }

    private sealed class RecordingSender(Action<ServiceBusMessage> record) : ServiceBusSender
    {
        public override Task SendMessageAsync(ServiceBusMessage message, CancellationToken cancellationToken = default)
        {
            record(message);
            return Task.CompletedTask;
        }

        public override ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }

    private sealed class RecordingReceiver : ServiceBusReceiver
    {
        internal readonly ServiceBusReceivedMessage Message = ServiceBusModelFactory.ServiceBusReceivedMessage(
            body: BinaryData.FromString("already queued"), messageId: "received-id", lockTokenGuid: Guid.NewGuid());
        internal int Peeks;
        internal int Completions;
        internal ServiceBusReceivedMessage Completed;

        public override Task<ServiceBusReceivedMessage> PeekMessageAsync(long? fromSequenceNumber = null,
            CancellationToken cancellationToken = default)
        {
            Peeks++;
            return Task.FromResult(Message);
        }

        public override Task CompleteMessageAsync(ServiceBusReceivedMessage message, CancellationToken cancellationToken = default)
        {
            Completions++;
            Completed = message;
            return Task.CompletedTask;
        }

        public override ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }

    private sealed class RecordingProcessor : ServiceBusProcessor
    {
        internal Task DeliverAsync(RecordingReceiver receiver) =>
            OnProcessMessageAsync(new ProcessMessageEventArgs(receiver.Message, receiver, default));

        public override Task StartProcessingAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
        public override Task StopProcessingAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
        public override Task CloseAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
    }
}
