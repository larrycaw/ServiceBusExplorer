using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ServiceBusExplorer.Forms;
using Xunit;
using static ServiceBusExplorer.Pilot.Tests.EventGridPublisherTests;

namespace ServiceBusExplorer.Pilot.Tests;

public sealed partial class PilotQueueTests
{
    [Fact]
    public Task DefaultEventGridHandlerDisablesAutomaticRedirects() => OnDesktopThread(() =>
    {
        using var main = new MainForm("");
        using var handler = main.CreateServiceHandler();
        using var next = main.CreateServiceHandler();
        Assert.NotSame(handler, next);
        Assert.False(Assert.IsType<HttpClientHandler>(handler).AllowAutoRedirect);
        Assert.False(Assert.IsType<HttpClientHandler>(next).AllowAutoRedirect);
        return Task.CompletedTask;
    });

    [Fact]
    public Task ReopeningMainFormStartsWithEmptyEventGridFieldsAndNoSensitiveLogEntries() => OnDesktopThread(async () =>
    {
        await RunEventGridMenuAsync("publish");
        await RunEventGridMenuAsync("cancel");
    });

    [Fact]
    public Task FileMenuReportsNoSendWhenCreatingThePublishHandlerFails() =>
        OnDesktopThread(() => RunEventGridMenuAsync("factory failure"));

    [Theory]
    [InlineData("cancel")]
    [InlineData("publish")]
    [InlineData("cancel pending")]
    public Task FileMenuPublishesOnlyOnExplicitActionAndAllowsCancellation(string action) =>
        OnDesktopThread(() => RunEventGridMenuAsync(action));

    private static async Task RunEventGridMenuAsync(string action)
    {
        var transports = new List<Transport>();
        bool failCreation = false;
        int failedCreations = 0;
        using var main = new MainForm("", () =>
        {
            if (failCreation)
            {
                failedCreations++;
                throw new InvalidOperationException("private factory failure " + Key);
            }
            var handler = new Transport(pause: action == "cancel pending");
            transports.Add(handler);
            return handler;
        });
        main.Show();
        var command = FileMenu(main).DropDownItems.Cast<ToolStripItem>().Single(item => item.Text == "Publish Event Grid event");
        var log = Find<ListBox>(main, "lstLog");
        Assert.DoesNotContain(log.Items.Cast<string>(), line => line.Contains(Key) || line.Contains("private"));
        var before = log.Items.Count;
        bool opened = false, canceled = false;
        SubmitEventGridParameters(main, command, editor =>
        {
            var publish = Find<Button>(editor, "btnPublish");
            if (!opened)
            {
                opened = true;
                Assert.False(command.Enabled);
                Assert.Null(editor.AcceptButton);
                Assert.Contains("pilot.westus-1.eventgrid.azure.net/orders", Find<Label>(editor, "lblDestination").Text);
                var source = Find<TextBox>(editor, "txtSource");
                var type = Find<TextBox>(editor, "txtType");
                var data = Find<TextBox>(editor, "txtData");
                Assert.Empty(source.Text);
                Assert.Empty(type.Text);
                Assert.Empty(data.Text);
                source.Text = "/pilot/orders";
                type.Text = "Order.Created";
                data.Text = "{private";
                publish.PerformClick();
                Assert.Equal(DialogResult.None, editor.DialogResult);
                Assert.Equal("{private", data.Text);
                Assert.Contains("JSON", Find<Label>(editor, "lblStatus").Text);
                Assert.False(data.ReadOnly);
                data.Text = Data;
                failCreation = action == "factory failure";
                Assert.All(transports, handler => Assert.Equal(0, handler.Count));
                Find<Button>(editor, action == "cancel" ? "btnCancel" : "btnPublish").PerformClick();
            }
            if (action == "cancel pending" && !canceled && transports.Last().Started.Task.IsCompleted)
            {
                canceled = true;
                Assert.False(publish.Enabled);
                Assert.True(Find<TextBox>(editor, "txtData").ReadOnly);
                Find<Button>(editor, "btnCancel").PerformClick();
            }
        });
        Assert.True(opened);
        Assert.True(command.Enabled);
        Assert.Empty(main.OwnedForms);
        AssertEventGridOutcome(action, transports, failedCreations, log.Items.Cast<string>().Skip(before));
        await CloseAsync(main);
    }

    private static void SubmitEventGridParameters(MainForm main, ToolStripItem command, Action<EventGridPublishForm> driveEditor)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(5));
        using var driver = new System.Windows.Forms.Timer { Interval = 10 };
        ExceptionDispatchInfo error = null;
        driver.Tick += (_, _) =>
        {
            var modal = main.OwnedForms.FirstOrDefault(form => form.Modal && form.Visible);
            if (modal == null) return;
            try
            {
                timeout.Token.ThrowIfCancellationRequested();
                driveEditor(Assert.IsType<EventGridPublishForm>(modal));
            }
            catch (Exception ex)
            {
                error ??= ExceptionDispatchInfo.Capture(ex);
                modal.DialogResult = DialogResult.Cancel;
            }
        };
        SubmitParameters(main, command, prompt =>
        {
            var key = Find<TextBox>(prompt, "txtTopic access key");
            var endpoint = Find<TextBox>(prompt, "txtNamespace HTTPS endpoint");
            var topic = Find<TextBox>(prompt, "txtTopic name");
            Assert.True(key.UseSystemPasswordChar);
            Assert.Empty(key.Text);
            Assert.Empty(endpoint.Text);
            Assert.Empty(topic.Text);
            key.Text = Key;
            endpoint.Text = Endpoint;
            topic.Text = "orders";
            driver.Start();
        });
        driver.Stop();
        error?.Throw();
    }

    private static void AssertEventGridOutcome(string action, List<Transport> transports, int failedCreations, IEnumerable<string> messages)
    {
        if (action == "cancel")
        {
            Assert.Empty(messages);
            Assert.All(transports, handler => Assert.Equal(0, handler.Count));
        }
        else if (action == "factory failure")
        {
            Assert.Equal(1, failedCreations);
            Assert.All(transports, handler => Assert.Equal(0, handler.Count));
            var message = Assert.Single(messages);
            Assert.Contains("No event was sent", message);
            Assert.DoesNotContain("confirm", message, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain(Key, message);
            Assert.DoesNotContain("private", message);
        }
        else
        {
            var request = Assert.Single(transports, handler => handler.Count != 0);
            Assert.Equal(1, request.Count);
            Assert.Equal(action == "cancel pending", request.Canceled);
            var message = Assert.Single(messages);
            Assert.Contains(request.Event.GetProperty("id").GetString(), message);
            Assert.Contains(request.Canceled ? "canceled" : "accepted", message, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain(Key, message);
            Assert.DoesNotContain("private", message);
        }
    }
}
