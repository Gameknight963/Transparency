using System.ComponentModel;
using System.Runtime.InteropServices;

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

            DrawGlassText(hdcDest, Text, Font, ClientRectangle, ForeColor, TextAlign, GlowSize);
            e.Graphics.ReleaseHdc(hdcDest);
        }

        private static void DrawGlassText(IntPtr hdcDest, string text, Font font, Rectangle bounds,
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

        private static uint AlignmentToFlags(ContentAlignment align)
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

        private static uint ColorToRGB(Color c) => (uint)(c.R | (c.G << 8) | (c.B << 16));

        // c++ macros that c# doesnt have

        private const uint DT_LEFT = 0x0;
        private const uint DT_CENTER = 0x1;
        private const uint DT_RIGHT = 0x2;
        private const uint DT_TOP = 0x0;
        private const uint DT_VCENTER = 0x4;
        private const uint DT_BOTTOM = 0x8;
        private const uint DT_SINGLELINE = 0x20;
        private const int DTT_TEXTCOLOR = 0x0001;
        private const int DTT_COMPOSITED = 0x2000;
        private const int DTT_GLOWSIZE = 0x0800;

        [StructLayout(LayoutKind.Sequential)]
        private struct BITMAPINFOHEADER
        {
            public int biSize, biWidth, biHeight;
            public short biPlanes, biBitCount;
            public int biCompression, biSizeImage, biXPelsPerMeter, biYPelsPerMeter, biClrUsed, biClrImportant;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct BITMAPINFO
        {
            public BITMAPINFOHEADER bmiHeader;
            public int bmiColors;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT
        {
            public int Left, Top, Right, Bottom;
            public RECT(int l, int t, int r, int b) { Left = l; Top = t; Right = r; Bottom = b; }
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct DTTOPTS
        {
            public int dwSize, dwFlags;
            public uint crText, crBorder, crShadow;
            public int iTextShadowType, ptShadowOffsetX, ptShadowOffsetY;
            public int iBorderSize, iFontPropId, iColorPropId, iStateId;
            public bool fApplyOverlay;
            public int iGlowSize;
            public IntPtr pfnDrawTextCallback, lParam;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct BLENDFUNCTION
        { public byte BlendOp, BlendFlags, SourceConstantAlpha, AlphaFormat; }

        [DllImport("gdi32.dll")] static extern IntPtr CreateCompatibleDC(IntPtr hdc);
        [DllImport("gdi32.dll")] static extern IntPtr CreateDIBSection(IntPtr hdc, ref BITMAPINFO bmi, uint usage, out IntPtr bits, IntPtr section, uint offset);
        [DllImport("gdi32.dll")] static extern IntPtr SelectObject(IntPtr hdc, IntPtr obj);
        [DllImport("gdi32.dll")] static extern bool DeleteObject(IntPtr obj);
        [DllImport("gdi32.dll")] static extern bool DeleteDC(IntPtr hdc);
        [DllImport("msimg32.dll")] static extern bool AlphaBlend(IntPtr hdcDest, int xDest, int yDest, int wDest, int hDest, IntPtr hdcSrc, int xSrc, int ySrc, int wSrc, int hSrc, BLENDFUNCTION bf);
        [DllImport("uxtheme.dll")] static extern IntPtr OpenThemeData(IntPtr hwnd, [MarshalAs(UnmanagedType.LPWStr)] string classList);
        [DllImport("uxtheme.dll")] static extern int CloseThemeData(IntPtr hTheme);
        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)] static extern int DrawThemeTextEx(IntPtr hTheme, IntPtr hdc, int iPartId, int iStateId, string text, int cchText, uint dwTextFlags, ref RECT rect, ref DTTOPTS opts);
    }
}
