using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;
using System;

namespace Transparency
{
    public class GlassLabel : Control
    {
        [Category("Appearance")]
        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public byte Opacity { get; set; } = 255;
        [Category("Appearance")]
        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int GlowSize { get; set; } = 0;
        [Category("Appearance")]
        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public ContentAlignment TextAlign { get; set; } = ContentAlignment.MiddleCenter;

        public GlassLabel()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.UserPaint |
                ControlStyles.SupportsTransparentBackColor,
                true);
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width <= 0 || Height <= 0) return;
            if (BackColor.A > 0 && Opacity > 0)
                Glass.DrawRectangle(e.Graphics, new Rectangle(0, 0, Width, Height), BackColor, Opacity);
            IntPtr hdcDest = e.Graphics.GetHdc();
            Glass.DrawText(hdcDest, Text, Font, ClientRectangle, ForeColor, TextAlign, GlowSize);
            e.Graphics.ReleaseHdc(hdcDest);
        }
    }
}
