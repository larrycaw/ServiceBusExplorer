using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;
using ServiceBusExplorer.Controls;
using ServiceBusExplorer.Forms;
using ServiceBusExplorer.Helpers;
using ServiceBusExplorer.Utilities.Helpers;
using Xunit;

namespace ServiceBusExplorer.Pilot.Tests;

public sealed partial class PilotQueueTests
{
    [Fact]
    public Task PeekSaveCancelsReportsErrorsAndExportsTheUnmodifiedDelivery() => OnDesktopThread(async () =>
    {
        using var main = new MainForm(null);
        var broker = new Broker();
        main.Show();
        await ConnectAsync(main, broker);
        var tree = Find<TreeView>(main, "serviceBusTreeView");
        tree.SelectedNode = tree.Nodes[0].Nodes[0].Nodes["primary"];
        await main.PeekMessageAsync();
        var viewer = Assert.IsType<MessageForm>(Assert.Single(main.OwnedForms));
        var save = Find<Button>(viewer, "btnSave");
        Assert.True(save.Visible);
        Find<MessageBodyEditor>(viewer, "txtMessageText").Text = "different display text";
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(directory.FullName, "message.json");
            File.WriteAllText(path, "previous");
            var prompts = new List<bool>();
            viewer.ChooseExportFile = batch =>
            {
                prompts.Add(batch);
                return prompts.Count == 1 ? default : (path, prompts.Count == 3, false);
            };

            save.PerformClick(); // Cancel.
            Assert.Equal("previous", File.ReadAllText(path));
            save.PerformClick(); // An unconfirmed file already exists.
            Assert.Equal("previous", File.ReadAllText(path));
            Assert.StartsWith("Cannot save", Find<ListBox>(main, "lstLog").Items.Cast<string>().Last());
            save.PerformClick(); // Confirmed overwrite.
            Assert.Equal(new[] { false, false, false }, prompts);
            var template = JsonSerializerHelper.Deserialize<BrokeredMessageTemplate>(File.ReadAllText(path));
            Assert.Equal("already queued", template.Message);
            Assert.Equal("received-id", template.MessageId);
            Assert.Equal("fixture-property", Assert.Single(template.Properties).Key);
            Assert.Single(directory.GetFiles());
        }
        finally { directory.Delete(recursive: true); }

        Assert.Equal(1, broker.Receiver.Peeks);
        Assert.Equal(0, broker.Receiver.Completions);
        Assert.Null(broker.Sent);
        viewer.Close();
        FindActions(main).DropDownItems[0].PerformClick();
        var composer = Assert.IsType<MessageForm>(Assert.Single(main.OwnedForms));
        Assert.False(Find<Button>(composer, "btnSave").Visible);
        composer.Close();
        await CloseAsync(main);
    });

    [Fact]
    public Task SubscriptionPeekSaveUsesTheOpenDeliveryAfterTopicSelectionChanges() => OnDesktopThread(async () =>
    {
        using var main = new MainForm(null);
        var broker = new Broker();
        main.Show();
        await ConnectAsync(main, broker, new SubscriptionCatalog());
        var tree = Find<TreeView>(main, "serviceBusTreeView");
        tree.SelectedNode = ExpandTopic(tree, "refunds").Nodes["shared"];
        var menu = tree.SelectedNode.ContextMenuStrip;
        menu.Show(tree, tree.SelectedNode.Bounds.Location);
        menu.Items[0].PerformClick();
        var viewer = Assert.IsType<MessageForm>(Assert.Single(main.OwnedForms));
        tree.SelectedNode = ExpandTopic(tree, "orders").Nodes["shared"];

        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(directory.FullName, "subscription.json");
            viewer.ChooseExportFile = batch => batch ? default : (path, false, false);
            Find<Button>(viewer, "btnSave").PerformClick();
            var saved = JsonSerializerHelper.Deserialize<BrokeredMessageTemplate>(File.ReadAllText(path));
            Assert.Equal(broker.Receiver.Message.MessageId, saved.MessageId);
            Assert.Equal(broker.Receiver.Message.Body.ToString(), saved.Message);
        }
        finally { directory.Delete(recursive: true); }

        Assert.Equal(("refunds", "shared"), Assert.Single(broker.Subscriptions));
        Assert.Equal(1, broker.LinksOpened);
        Assert.Equal(1, broker.Receiver.Peeks);
        Assert.Equal(0, broker.Receiver.Completions);
        Assert.Null(broker.Sent);
        viewer.Close();
        await CloseAsync(main);
    });

    [Fact]
    public Task ListenerSaveTracksVisibleDeliveriesAcrossRightClickSortFilterAndClear() => OnDesktopThread(async () =>
    {
        using var main = new MainForm(null);
        var broker = new Broker();
        var (window, listener) = await OpenListenerAsync(main, broker);
        Find<Button>(listener, "btnStart").PerformClick();
        listener.mainTabControl.SelectedIndex = 1;
        var grid = Find<DataGridView>(listener, "messagesDataGridView");
        await broker.Processor.DeliverAsync(broker.Receiver, "hidden");
        await broker.Processor.DeliverAsync(broker.Receiver);
        await broker.Processor.DeliverAsync(broker.Receiver, "received-id"); // Same ID, different body.
        await broker.Processor.DeliverAsync(broker.Receiver, "received-z");
        await broker.Processor.DeliverAsync(broker.Receiver, "received-a");
        listener.ApplyPilotMessageFilter("received");
        Assert.Equal(4, grid.Rows.Count);

        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var single = Path.Combine(directory.FullName, "single.json");
            var batch = Path.Combine(directory.FullName, "batch.json");
            listener.ChooseExportFile = multiple => (multiple ? batch : single, false, false);
            grid.CurrentCell = grid.Rows[0].Cells[0];
            grid.ClearSelection();
            grid.Rows[0].Selected = true;
            ClickListenerSave(listener, grid, 1, multiple: false);
            var item = JsonSerializerHelper.Deserialize<BrokeredMessageTemplate>(File.ReadAllText(single));
            Assert.Equal("received-id", item.MessageId);
            Assert.Equal("body", item.Message);

            // Changing to the other delivery with the same ID while Save As is open invalidates the snapshot.
            var stale = Path.Combine(directory.FullName, "stale.json");
            listener.ChooseExportFile = _ =>
            {
                grid.ClearSelection();
                grid.Rows[0].Selected = true;
                return (stale, false, false);
            };
            ClickListenerSave(listener, grid, 1, multiple: false);
            Assert.True(grid.Rows[0].Selected);
            Assert.False(File.Exists(stale));

            grid.Sort(grid.Columns[0], ListSortDirection.Ascending);
            grid.ClearSelection();
            grid.Rows[0].Selected = true;
            grid.Rows[3].Selected = true;
            listener.ChooseExportFile = multiple => (multiple ? batch : single, false, false);
            ClickListenerSave(listener, grid, 3, multiple: true);
            var items = JsonSerializerHelper.Deserialize<List<BrokeredMessageTemplate>>(File.ReadAllText(batch));
            Assert.Equal(new[] { "received-a", "received-z" }, items.Select(t => t.MessageId));

            listener.ChooseExportFile = _ =>
            {
                Find<Button>(listener, "btnClear").PerformClick();
                return (stale, false, false);
            };
            ClickListenerSave(listener, grid, 3, multiple: true);
            Assert.Empty(grid.Rows.Cast<DataGridViewRow>());
            Assert.False(File.Exists(stale));
        }
        finally { directory.Delete(recursive: true); }

        Assert.Equal(5, broker.Receiver.Completions); // Only the normal listener delivery acknowledgements.
        Assert.Equal(0, broker.Receiver.Peeks);
        Assert.Null(broker.Sent);
        await CloseAsync(window);
        await CloseAsync(main);
    });

    private static void ClickListenerSave(ListenerControl listener, DataGridView grid, int row, bool multiple)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var menu = (ContextMenuStrip)typeof(ListenerControl).GetField("messagesContextMenuStrip", flags).GetValue(listener);
        var mouse = new MouseEventArgs(MouseButtons.Right, 1, 1, 1, 0);
        typeof(DataGridView).GetMethod("OnCellMouseDown", flags, [typeof(DataGridViewCellMouseEventArgs)])
            .Invoke(grid, [new DataGridViewCellMouseEventArgs(0, row, 1, 1, mouse)]);
        try
        {
            var single = menu.Items["saveSelectedMessageToolStripMenuItem"];
            var batch = menu.Items["saveSelectedMessagesToolStripMenuItem"];
            Assert.Equal(!multiple, single.Visible);
            Assert.Equal(multiple, batch.Visible);
            (multiple ? batch : single).PerformClick();
        }
        finally { menu.Close(); }
    }
}
