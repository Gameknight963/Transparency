using System.Drawing.Imaging;
using System.ComponentModel;
using static Transparency.Win32;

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
            using Bitmap bmp = new Bitmap(Width, Height, PixelFormat.Format32bppArgb);
            BitmapData data = bmp.LockBits(new Rectangle(0, 0, Width, Height),
                ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);

            unsafe
            {
                byte* ptr = (byte*)data.Scan0;
                for (int i = 0; i < Width * Height; i++)
                {
                    byte a = Opacity;
                    byte r = (byte)(BackColor.R * a / 255);
                    byte g = (byte)(BackColor.G * a / 255);
                    byte b = (byte)(BackColor.B * a / 255);
                    ptr[0] = b;
                    ptr[1] = g;
                    ptr[2] = r;
                    ptr[3] = a;
                    ptr += 4;
                }
            }

            bmp.UnlockBits(data);

            nint hdc = e.Graphics.GetHdc();
            nint hdcSrc = CreateCompatibleDC(hdc);
            nint hbmp = bmp.GetHbitmap(Color.FromArgb(0));
            nint old = SelectObject(hdcSrc, hbmp);

            BLENDFUNCTION bf = new BLENDFUNCTION
            {
                BlendOp = 0,
                BlendFlags = 0,
                SourceConstantAlpha = 255,
                AlphaFormat = 1
            };
            AlphaBlend(hdc, 0, 0, Width, Height, hdcSrc, 0, 0, Width, Height, bf);

            SelectObject(hdcSrc, old);
            DeleteObject(hbmp);
            DeleteDC(hdcSrc);
            e.Graphics.ReleaseHdc(hdc);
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
