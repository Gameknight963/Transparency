using System.ComponentModel;
using System.Windows.Forms;

namespace Transparency
{
    public class GlassPanel : Control
    {
        [Category("Appearance")]
        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public byte Opacity { get; set; } = 128;

        protected override void OnPaint(PaintEventArgs e)
        {
            Glass.DrawRectangle(e.Graphics, e.ClipRectangle, BackColor, Opacity);
        }
    }
}
