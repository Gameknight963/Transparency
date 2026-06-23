using System.ComponentModel;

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
            using Bitmap bmp = Glass.BuildSolidBitmap(Width, Height, Opacity, BackColor);
            Glass.AlphaBlendBitmap(e.Graphics, bmp, Width, Height);
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x00000020; // WS_EX_TRANSPARENT
                return cp;
            }
        }
    }
}
