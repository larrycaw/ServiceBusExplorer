using System;
using System.Text;
using System.Windows.Forms;
using Azure.Messaging.EventHubs;
using Newtonsoft.Json;

namespace ServiceBusExplorer.Forms
{
    internal sealed class CheckpointEventForm : ThemedForm
    {
        internal CheckpointEventForm(EventData data)
        {
            Text = $"Inspect event {data.SequenceNumber}, offset {data.OffsetString}";
            Width = 760;
            Height = 520;
            StartPosition = FormStartPosition.CenterParent;
            var advance = new Button { Text = "Advance checkpoint", AutoSize = true, DialogResult = DialogResult.OK };
            var keep = new Button { Text = "Keep checkpoint", AutoSize = true, DialogResult = DialogResult.Cancel };
            var buttons = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true };
            buttons.Controls.Add(keep);
            buttons.Controls.Add(advance);
            string body;
            var bytes = data.EventBody.ToArray();
            try { body = new UTF8Encoding(false, true).GetString(bytes); }
            catch (DecoderFallbackException) { body = null; }
            if (body == null || body.Contains('\0')) body = "Base64: " + Convert.ToBase64String(bytes);
            Controls.Add(new TextBox
            {
                Name = "eventPreview", ReadOnly = true, Multiline = true, ScrollBars = ScrollBars.Both, WordWrap = false, Dock = DockStyle.Fill,
                Text = "Application properties" + Environment.NewLine + JsonConvert.SerializeObject(data.Properties, Formatting.Indented) +
                    Environment.NewLine + "System properties" + Environment.NewLine + JsonConvert.SerializeObject(data.SystemProperties, Formatting.Indented) +
                    Environment.NewLine + "Body" + Environment.NewLine + body
            });
            Controls.Add(buttons);
            AcceptButton = CancelButton = keep;
        }
    }
}
