using System.ComponentModel;
using System.Runtime.InteropServices;
using static Transparency.Win32;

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

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width <= 0 || Height <= 0) return;

            IntPtr hdcDest = e.Graphics.GetHdc();

            if (BackColor.A > 0)
            {
                byte a = BackColor.A;
                byte r = (byte)(BackColor.R * a / 255);
                byte g = (byte)(BackColor.G * a / 255);
                byte b = (byte)(BackColor.B * a / 255);

                BITMAPINFO bmi = new BITMAPINFO();
                bmi.bmiHeader.biSize = Marshal.SizeOf<BITMAPINFOHEADER>();
                bmi.bmiHeader.biWidth = Width;
                bmi.bmiHeader.biHeight = -Height;
                bmi.bmiHeader.biPlanes = 1;
                bmi.bmiHeader.biBitCount = 32;
                bmi.bmiHeader.biCompression = 0;

                IntPtr hBitmap = CreateDIBSection(hdcDest, ref bmi, 0, out IntPtr bits, IntPtr.Zero, 0);
                IntPtr hdcMem = CreateCompatibleDC(hdcDest);
                IntPtr oldBitmap = SelectObject(hdcMem, hBitmap);

                unsafe
                {
                    uint pixel = (uint)((a << 24) | (r << 16) | (g << 8) | b);
                    uint* p = (uint*)bits;
                    for (int i = 0; i < Width * Height; i++)
                        p[i] = pixel;
                }

                BLENDFUNCTION blend = new BLENDFUNCTION { BlendOp = 0, BlendFlags = 0, SourceConstantAlpha = 255, AlphaFormat = 1 };
                AlphaBlend(hdcDest, 0, 0, Width, Height, hdcMem, 0, 0, Width, Height, blend);

                SelectObject(hdcMem, oldBitmap);
                DeleteObject(hBitmap);
                DeleteDC(hdcMem);
            }

            Glass.DrawText(hdcDest, Text, Font, ClientRectangle, ForeColor, TextAlign, GlowSize);
            e.Graphics.ReleaseHdc(hdcDest);
        }
    }
}
