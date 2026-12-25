using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ServiceBusExplorer.Forms
{
    public class MessageFormBase : ThemedForm
    {
        public MessageFormBase()
            : this(deferAutoScale: false)
        {
        }

        protected MessageFormBase(bool deferAutoScale)
        {
            if (deferAutoScale)
                return;

            // Visual Studio constructs the base class to render the design surface.
            SuspendLayout();
            ConfigureAutoScale();
            ResumeLayout(performLayout: false);
        }

        protected void ConfigureAutoScale()
        {
#if NETFRAMEWORK
            AutoScaleMode = AutoScaleMode.Font;
            AutoScaleDimensions = new SizeF(6F, 13F);
#else
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96F, 96F);
#endif
        }

        // Keep the target-specific scaling settings out of the property grid.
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
