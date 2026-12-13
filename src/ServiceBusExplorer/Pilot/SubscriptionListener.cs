using System;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Azure.Messaging.ServiceBus;
using ServiceBusExplorer.Helpers;
using ServiceBusExplorer.UIHelpers;

namespace ServiceBusExplorer.Controls
{
    internal sealed class SubscriptionListener : UserControl
    {
        private sealed class Delivery
        {
            public Delivery(ProcessMessageEventArgs owner) => Owner = owner;
            public ProcessMessageEventArgs Owner { get; }
            public TaskCompletionSource Complete { get; } = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            public override string ToString() => $"{Owner.Message.SequenceNumber}   {Owner.Message.MessageId}";
        }

        private readonly DesktopServiceBusConnection connection;
        private readonly string topic;
        private readonly string subscription;
        private readonly CancellationTokenSource lifetime = new CancellationTokenSource();
        private readonly ListBox deliveries = new ListBox() { Name = "deliveries", Dock = DockStyle.Fill };
        private readonly Button start = new Button() { Name = "start", Text = "Start", AutoSize = true };
        private readonly Button complete = new Button() { Name = "complete", Text = "Complete selected", AutoSize = true, Enabled = false };
        private readonly Label status = new Label() { Text = "Start to receive locked deliveries.", Dock = DockStyle.Bottom, AutoSize = true };
        private ServiceBusProcessor processor;
        private Task starting = Task.CompletedTask;
        private Task shutdown;

        internal SubscriptionListener(DesktopServiceBusConnection connection, string topic, string subscription)
        {
            this.connection = connection;
            this.topic = topic;
            this.subscription = subscription;
            Size = new Size(540, 320);
            Dock = DockStyle.Fill;
            var actions = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Top };
            actions.Controls.AddRange(new Control[] { start, complete });
            Controls.AddRange(new Control[] { deliveries, actions, status });
            start.Click += async (_, __) => await (starting = StartAsync());
            deliveries.SelectedIndexChanged += (_, __) => UpdateAction();
            complete.Click += (_, __) =>
            {
                if (deliveries.SelectedItem is Delivery delivery && IsLocked(delivery))
                    delivery.Complete.TrySetResult();
                UpdateAction();
            };
            ListenerShutdownCoordinator.Shared.Register(ShutdownAsync);
        }

        private async Task StartAsync()
        {
            start.Enabled = false;
            try
            {
                processor = await connection.CreateSubscriptionProcessorAsync(topic, subscription, lifetime.Token);
                processor.ProcessMessageAsync += ReceiveAsync;
                processor.ProcessErrorAsync += args => ReportAsync(args.Exception.Message);
                await processor.StartProcessingAsync(lifetime.Token);
                status.Text = "Listening. Select a locked delivery to complete it. Close to stop.";
            }
            catch (Exception ex)
            {
                if (processor != null) await processor.DisposeAsync();
                processor = null;
                if (!lifetime.IsCancellationRequested)
                {
                    status.Text = ex.Message;
                    start.Enabled = true;
                }
            }
        }

        private bool IsLocked(Delivery delivery) => !lifetime.IsCancellationRequested &&
            !delivery.Owner.CancellationToken.IsCancellationRequested &&
            delivery.Owner.Message.LockedUntil > DateTimeOffset.UtcNow;

        private void UpdateAction() => complete.Enabled = deliveries.SelectedItem is Delivery delivery &&
            IsLocked(delivery) && !delivery.Complete.Task.IsCompleted;

        private Task ReportAsync(string message) => InvokeAsync(() => { status.Text = message; });

        private async Task ReceiveAsync(ProcessMessageEventArgs args)
        {
            if (!string.Equals(args.EntityPath, $"{topic}/Subscriptions/{subscription}", StringComparison.OrdinalIgnoreCase) ||
                !string.Equals(args.FullyQualifiedNamespace, connection.FullyQualifiedNamespace, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Received a delivery from an unexpected subscription.");

            var delivery = new Delivery(args);
            var remaining = args.Message.LockedUntil - DateTimeOffset.UtcNow;
            if (remaining <= TimeSpan.Zero) return;
            using var lockLifetime = CancellationTokenSource.CreateLinkedTokenSource(lifetime.Token, args.CancellationToken);
            lockLifetime.CancelAfter(remaining);
            try
            {
                await InvokeAsync(() => { deliveries.Items.Add(delivery); }, lockLifetime.Token);
                await delivery.Complete.Task.WaitAsync(lockLifetime.Token);
                await connection.RequireNonSessionSubscriptionAsync(topic, subscription, lockLifetime.Token);
                if (IsLocked(delivery))
                {
                    await args.CompleteMessageAsync(args.Message, lockLifetime.Token);
                    await ReportAsync($"Completed delivery {args.Message.SequenceNumber}.");
                }
            }
            catch (OperationCanceledException) when (lockLifetime.IsCancellationRequested) { }
            finally
            {
                await InvokeAsync(() => { deliveries.Items.Remove(delivery); UpdateAction(); });
            }
        }

        internal Task ShutdownAsync() => shutdown ??= StopAsync();

        private async Task StopAsync()
        {
            Enabled = false;
            lifetime.Cancel();
            await starting;
            if (processor != null)
            {
                try { await processor.StopProcessingAsync(); }
                finally { await processor.DisposeAsync(); }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                ListenerShutdownCoordinator.Shared.Unregister(ShutdownAsync);
                lifetime.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
