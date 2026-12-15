using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using Azure.Messaging.ServiceBus;
using ServiceBusExplorer.Helpers;
using ServiceBusExplorer.UIHelpers.Theming;
using ServiceBusExplorer.Utilities.Helpers;

namespace ServiceBusExplorer.Forms
{
    public partial class MessageForm
    {
        private string entityName;
        private bool composingForTopic;
        private bool sending;
        private bool ownerClosing;
        internal bool IsSending => sending;

        internal void SetOwnerClosing(bool value)
        {
            ownerClosing = value;
            if (serviceBusHelper != null && !IsDisposed) btnSubmit.Enabled = !value && !sending;
        }

        internal static MessageForm CreateComposer(string queue, DesktopServiceBusConnection connection, WriteToLogDelegate log)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(queue);
            ArgumentNullException.ThrowIfNull(connection);
            return new MessageForm(new DesktopMessage(new ServiceBusMessage()), connection, log, queue);
        }

        internal static MessageForm CreateTopicComposer(string topic, DesktopServiceBusConnection connection, WriteToLogDelegate log)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(topic);
            ArgumentNullException.ThrowIfNull(connection);
            return new MessageForm(new DesktopMessage(new ServiceBusMessage()), connection, log, topic, forTopic: true);
        }

        internal static MessageForm CreatePeekViewer(string queue, ServiceBusReceivedMessage message, WriteToLogDelegate log) =>
            CreateViewer(queue, new DesktopMessage(message), log);

        internal static MessageForm CreateViewer(string queue, DesktopMessage message, WriteToLogDelegate log) =>
            new MessageForm(message, null, log, queue);

        private void ConfigurePilotEditor(string entity, bool forTopic)
        {
            entityName = entity;
            composingForTopic = forTopic;
            var composing = serviceBusHelper != null;
            Text = forTopic ? $"Compose message for topic {entity}" :
                composing ? $"Compose message for {entity}" : $"View message from {entity}";
            ConfigureEditorLayout();
            cboSenderInspector.Visible = false;
            lblReceiverInspector.Visible = false;
            chkRemove.Visible = false;
            btnSave.Visible = false;
            cboBodyType.Enabled = false;
            btnSubmit.Text = "Send";
            btnSubmit.Visible = composing;
            btnSubmit.Enabled = composing;
            chkNewMessageId.Visible = composing;
            chkAutoindent.Enabled = false;
            chkAutoindent.Paint += PaintDisabledAutoindent;
            if (!composing)
            {
                legend.Visible = false;
                txtMessageText.ReadOnly = true;
                propertiesDataGridView.ReadOnly = true;
                propertiesDataGridView.AllowUserToAddRows = false;
                propertiesDataGridView.AllowUserToDeleteRows = false;
                messagePropertyGrid.SelectedObject = new
                {
                    brokeredMessage.MessageId,
                    brokeredMessage.Label,
                    brokeredMessage.ContentType,
                    brokeredMessage.CorrelationId,
                    brokeredMessage.SessionId,
                    brokeredMessage.ReplyTo,
                    brokeredMessage.ReplyToSessionId,
                    brokeredMessage.To,
                    brokeredMessage.PartitionKey,
                    brokeredMessage.TimeToLive,
                    brokeredMessage.SequenceNumber,
                    brokeredMessage.EnqueuedTimeUtc
                };
            }
            FormClosing += (_, args) =>
            {
                if (sending && args.CloseReason == CloseReason.UserClosing) args.Cancel = true;
            };
        }

        private void PaintDisabledAutoindent(object sender, PaintEventArgs e)
        {
            if (chkAutoindent.Enabled || !ThemeManager.IsDark) return;

            // WinForms substitutes a shadow of BackColor for disabled checkbox text.
            // Repaint only the caption, leaving the native check mark and padding intact.
            var glyph = CheckBoxRenderer.GetGlyphSize(e.Graphics, CheckBoxState.CheckedDisabled).Width;
            if (!Application.RenderWithVisualStyles) glyph = chkAutoindent.LogicalToDeviceUnits(glyph);
            var padding = chkAutoindent.Padding;
            var rtl = chkAutoindent.RightToLeft == RightToLeft.Yes;
            var caption = new Rectangle(padding.Left + (rtl ? 0 : glyph), padding.Top,
                chkAutoindent.ClientSize.Width - padding.Horizontal - glyph,
                chkAutoindent.ClientSize.Height - padding.Vertical);
            if (caption.Width <= 0 || caption.Height <= 0) return;

            using var background = new SolidBrush(chkAutoindent.BackColor);
            e.Graphics.FillRectangle(background, caption);
            var flags = TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.PreserveGraphicsClipping;
            if (rtl) flags |= TextFormatFlags.RightToLeft | TextFormatFlags.Right;
            TextRenderer.DrawText(e.Graphics, chkAutoindent.Text, chkAutoindent.Font, caption, chkAutoindent.ForeColor, flags);
        }

        private void ConfigureEditorLayout()
        {
            // Dock to the final splitter panels. Anchoring these children records provisional
            // distances while the nested split containers are still being scaled.
            grouperMessageText.Padding = new Padding(LogicalToDeviceUnits(16), LogicalToDeviceUnits(32),
                LogicalToDeviceUnits(18), LogicalToDeviceUnits(17));
            txtMessageText.Dock = DockStyle.Fill;

            grouperMessageProperties.Padding = new Padding(LogicalToDeviceUnits(16), LogicalToDeviceUnits(32),
                LogicalToDeviceUnits(16), LogicalToDeviceUnits(16));
            messagePropertyGrid.Dock = DockStyle.Fill;
            // Older WinForms defaults leave the property-name column too narrow in the pilot.
            var divider = messagesSplitContainer.ClientSize.Width - messagesSplitContainer.SplitterWidth
                - LogicalToDeviceUnits(360);
            if (divider >= messagesSplitContainer.Panel1MinSize &&
                divider < messagesSplitContainer.SplitterDistance)
            {
                messagesSplitContainer.SplitterDistance = divider;
            }

            grouperMessageCustomProperties.Padding = new Padding(LogicalToDeviceUnits(16), LogicalToDeviceUnits(32),
                LogicalToDeviceUnits(16), 0);
            propertiesDataGridView.Dock = DockStyle.Fill;
            propertiesDataGridView.BringToFront(); // Reserve the bottom-docked legend before filling the panel.
            propertiesDataGridView.Resize += (sender, args) => AlignFooterControlsWithPropertiesGrid();
            AlignFooterControlsWithPropertiesGrid();

            chkAutoindent.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            grouperMessageText.Layout += (sender, args) =>
                chkAutoindent.Left = grouperMessageText.ClientSize.Width - LogicalToDeviceUnits(32) - chkAutoindent.Width;
            grouperMessageText.PerformLayout();
        }

        private void AlignFooterControlsWithPropertiesGrid()
        {
            var gridLeft = propertiesDataGridView.Left;
            var gridRight = propertiesDataGridView.Right;
            for (var parent = propertiesDataGridView.Parent; parent != null && parent != this; parent = parent.Parent)
            {
                gridLeft += parent.Left;
                gridRight += parent.Left;
            }

            var spacing = LogicalToDeviceUnits(12);
            lblReceiverInspector.Left = gridLeft;
            cboSenderInspector.Left = lblReceiverInspector.Right + spacing;
            cboBodyType.Left = gridRight - cboBodyType.Width;
            lblBody.Left = cboBodyType.Left - spacing - lblBody.Width;
        }

        private async void btnSubmit_Click(object sender, EventArgs e) => await SendComposedMessageAsync();

        internal async Task SendComposedMessageAsync()
        {
            if (serviceBusHelper == null || sending || ownerClosing) return;
            sending = true;
            btnSubmit.Enabled = false;
            try
            {
                var message = CreateMessageForSend().ToServiceBusMessage();
                if (composingForTopic)
                    await serviceBusHelper.SendToTopicAsync(entityName, message, default);
                else
                    await serviceBusHelper.SendAsync(entityName, message, default);
                writeToLog($"Sent message to {entityName}.");
            }
            catch (Exception ex) { HandleException(ex); }
            finally
            {
                sending = false;
                if (!IsDisposed) btnSubmit.Enabled = !ownerClosing;
            }
        }

        internal DesktopMessage CreateMessageForSend()
        {
            if (serviceBusHelper == null) throw new InvalidOperationException("This message is read-only.");
            bindingSource.EndEdit();
            var outgoing = brokeredMessage.CopyForSend();
            outgoing.Properties.Clear();
            foreach (MessagePropertyInfo property in bindingSource.List)
            {
                if (string.IsNullOrWhiteSpace(property.Key))
                {
                    if (property.Value != null)
                        throw new FormatException("Enter a name for each custom property with a value.");
                    continue;
                }
                if (outgoing.Properties.ContainsKey(property.Key))
                    throw new FormatException($"A custom property named '{property.Key}' already exists. Use a unique name for each property.");
                if (!Types.Contains(property.Type)) throw new FormatException($"Unknown property type for {property.Key}.");
                var type = Type.GetType("System." + property.Type, throwOnError: true);
                outgoing.Properties.Add(property.Key, type.IsInstanceOfType(property.Value) ? property.Value :
                    TypeDescriptor.GetConverter(type).ConvertFromString(property.ValueAsString));
            }
            if (txtMessageText.Text != initialMessageText) outgoing.BodyText = txtMessageText.Text;
            if (chkNewMessageId.Checked) outgoing.MessageId = Guid.NewGuid().ToString();
            return outgoing;
        }
    }
}
