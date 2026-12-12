using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ServiceBusExplorer.Forms
{
    public class MessageFormBase : ThemedForm
    {
        public MessageFormBase()
        {
            SuspendLayout();
#if NETFRAMEWORK
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
#else
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
#endif
            ResumeLayout(performLayout: false);
        }

        // The two targets use different baselines, so a designer save must not replace them.
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new SizeF AutoScaleDimensions
        {
            get => base.AutoScaleDimensions;
            set => base.AutoScaleDimensions = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new AutoScaleMode AutoScaleMode
        {
            get => base.AutoScaleMode;
            set => base.AutoScaleMode = value;
        }
    }
}
