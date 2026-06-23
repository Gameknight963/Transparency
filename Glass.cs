using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using static Transparency.Win32;

namespace Transparency
{
    public static class Glass
    {
        public static void DrawText(IntPtr hdcDest, string text, Font font, Rectangle bounds,
            Color color, ContentAlignment align, int glowSize)
        {
            int w = bounds.Width;
            int h = bounds.Height;

            BITMAPINFO bmi = new BITMAPINFO();
            bmi.bmiHeader.biSize = Marshal.SizeOf<BITMAPINFOHEADER>();
            bmi.bmiHeader.biWidth = w;
            bmi.bmiHeader.biHeight = -h; // negative is top-down DIB, since DrawThemeTextEx is weird
            bmi.bmiHeader.biPlanes = 1;
            bmi.bmiHeader.biBitCount = 32;
            bmi.bmiHeader.biCompression = 0;

            IntPtr hBitmap = CreateDIBSection(hdcDest, ref bmi, 0, out _, IntPtr.Zero, 0);
            IntPtr hdcMem = CreateCompatibleDC(hdcDest);
            IntPtr oldBitmap = SelectObject(hdcMem, hBitmap);
            IntPtr hFont = font.ToHfont();
            IntPtr oldFont = SelectObject(hdcMem, hFont);

            IntPtr hTheme = OpenThemeData(IntPtr.Zero, "BUTTON");

            DTTOPTS opts = new DTTOPTS
            {
                dwSize = Marshal.SizeOf<DTTOPTS>(),
                dwFlags = DTT_TEXTCOLOR | DTT_COMPOSITED | (glowSize > 0 ? DTT_GLOWSIZE : 0),
                crText = ColorToRGB(color),
                iGlowSize = glowSize
            };

            RECT rect = new RECT(0, 0, w, h);
            uint flags = AlignmentToFlags(align);
            if (glowSize > 0) flags |= DT_SINGLELINE;

            Marshal.ThrowExceptionForHR(
                DrawThemeTextEx(hTheme, hdcMem, 0, 0, text, -1, flags, ref rect, ref opts));

            BLENDFUNCTION blend = new BLENDFUNCTION
            {
                BlendOp = 0,
                BlendFlags = 0,
                SourceConstantAlpha = 255,
                AlphaFormat = 1
            };

            AlphaBlend(hdcDest, bounds.Left, bounds.Top, w, h, hdcMem, 0, 0, w, h, blend);

            Marshal.ThrowExceptionForHR(CloseThemeData(hTheme));
            SelectObject(hdcMem, oldFont);
            DeleteObject(hFont);
            SelectObject(hdcMem, oldBitmap);
            DeleteObject(hBitmap);
            DeleteDC(hdcMem);
        }

        public static void AlphaBlendBitmap(Graphics g, Bitmap bmp, int x, int y)
        {
            nint hdc = g.GetHdc();
            nint mem = CreateCompatibleDC(hdc);
            nint hbmp = bmp.GetHbitmap(Color.FromArgb(0));
            nint old = SelectObject(mem, hbmp);

            BLENDFUNCTION bf = new() { BlendOp = 0, BlendFlags = 0, SourceConstantAlpha = 255, AlphaFormat = 1 };
            AlphaBlend(hdc, x, y, bmp.Width, bmp.Height, mem, 0, 0, bmp.Width, bmp.Height, bf);

            SelectObject(mem, old);
            DeleteObject(hbmp);
            DeleteDC(mem);
            g.ReleaseHdc(hdc);
        }

        public static unsafe Bitmap BuildSolidBitmap(int width, int height, byte opacity, Color backColor)
        {
            Bitmap bmp = new Bitmap(width, height, PixelFormat.Format32bppArgb);

            BitmapData data = bmp.LockBits(
                new Rectangle(0, 0, width, height),
                ImageLockMode.WriteOnly,
                PixelFormat.Format32bppArgb);

            byte a = opacity;
            byte r = (byte)(backColor.R * a / 255);
            byte g = (byte)(backColor.G * a / 255);
            byte b = (byte)(backColor.B * a / 255);

            uint pixel =
                ((uint)a << 24) |
                ((uint)r << 16) |
                ((uint)g << 8) |
                b;

            uint* ptr = (uint*)data.Scan0;
            int pixelCount = data.Stride * height / 4;

            for (int i = 0; i < pixelCount; i++)
            {
                ptr[i] = pixel;
            }

            bmp.UnlockBits(data);

            return bmp;
        }

        private static unsafe void PrivateDrawRectangle(Graphics g, Rectangle r, Color c, byte a)
        {
            if (r.Width <= 0 || r.Height <= 0 || a == 0) return;

            nint hdc = g.GetHdc();

            BITMAPINFO bmi = new BITMAPINFO();
            bmi.bmiHeader.biSize = Marshal.SizeOf<BITMAPINFOHEADER>();
            bmi.bmiHeader.biWidth = r.Width;
            bmi.bmiHeader.biHeight = -r.Height;
            bmi.bmiHeader.biPlanes = 1;
            bmi.bmiHeader.biBitCount = 32;
            bmi.bmiHeader.biCompression = 0;

            nint hbmp = CreateDIBSection(hdc, ref bmi, 0, out nint bits, IntPtr.Zero, 0);
            nint mem = CreateCompatibleDC(hdc);
            nint old = SelectObject(mem, hbmp);

            byte r8 = (byte)(c.R * a / 255);
            byte g8 = (byte)(c.G * a / 255);
            byte b8 = (byte)(c.B * a / 255);

            uint pixel = (uint)((a << 24) | (r8 << 16) | (g8 << 8) | b8);

            uint* p = (uint*)bits;
            int count = r.Width * r.Height;

            for (int i = 0; i < count; i++)
                p[i] = pixel;

            BLENDFUNCTION bf = new() { BlendOp = 0, BlendFlags = 0, SourceConstantAlpha = 255, AlphaFormat = 1 };

            AlphaBlend(hdc, r.X, r.Y, r.Width, r.Height, mem, 0, 0, r.Width, r.Height, bf);

            SelectObject(mem, old);
            DeleteObject(hbmp);
            DeleteDC(mem);
            g.ReleaseHdc(hdc);
        }

        public static void DrawRectangle(Graphics g, Rectangle r, Color c) => PrivateDrawRectangle(g, r, c, c.A);
        public static void DrawRectangle(Graphics g, Rectangle r, Color c, byte opacity) => PrivateDrawRectangle(g, r, c, (byte)(c.A * opacity / 255));

        public static uint AlignmentToFlags(ContentAlignment align)
        {
            uint flags = align switch
            {
                ContentAlignment.TopLeft or ContentAlignment.MiddleLeft or ContentAlignment.BottomLeft
                    => DT_LEFT,
                ContentAlignment.TopRight or ContentAlignment.MiddleRight or ContentAlignment.BottomRight
                    => DT_RIGHT,
                _ => DT_CENTER
            };
            flags |= align switch
            {
                ContentAlignment.TopLeft or ContentAlignment.TopCenter or ContentAlignment.TopRight
                    => DT_TOP,
                ContentAlignment.BottomLeft or ContentAlignment.BottomCenter or ContentAlignment.BottomRight
                    => DT_BOTTOM,
                _ => DT_VCENTER | DT_SINGLELINE
            };
            return flags;
        }

        public static uint ColorToRGB(Color c) => (uint)(c.R | (c.G << 8) | (c.B << 16));
    }
}
