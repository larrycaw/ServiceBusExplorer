using System.ComponentModel;
using FastColoredTextBoxNS;

namespace ServiceBusExplorer.Controls
{
    [ToolboxItem(false)]
    public sealed class MessageBodyEditor : FastColoredTextBox
    {
        // Use the editor's default folding colors without writing a binary RESX entry.
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new ServiceColors ServiceColors
        {
            get => base.ServiceColors;
            set => base.ServiceColors = value;
        }
    }
}
