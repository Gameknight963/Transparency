using System.Drawing.Printing;
using System.Runtime.InteropServices;

namespace Transparency
{
    internal static partial class Win32
    {
        internal const uint DT_LEFT = 0x0;
        internal const uint DT_CENTER = 0x1;
        internal const uint DT_RIGHT = 0x2;
        internal const uint DT_TOP = 0x0;
        internal const uint DT_VCENTER = 0x4;
        internal const uint DT_BOTTOM = 0x8;
        internal const uint DT_SINGLELINE = 0x20;
        internal const int DTT_TEXTCOLOR = 0x0001;
        internal const int DTT_COMPOSITED = 0x2000;
        internal const int DTT_GLOWSIZE = 0x0800;

        [StructLayout(LayoutKind.Sequential)]
        internal struct BLENDFUNCTION
        { internal byte BlendOp, BlendFlags, SourceConstantAlpha, AlphaFormat; }

        [StructLayout(LayoutKind.Sequential)]
        internal struct BITMAPINFOHEADER
        {
            internal int biSize, biWidth, biHeight;
            internal short biPlanes, biBitCount;
            internal int biCompression, biSizeImage, biXPelsPerMeter, biYPelsPerMeter, biClrUsed, biClrImportant;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct BITMAPINFO
        {
            internal BITMAPINFOHEADER bmiHeader;
            internal int bmiColors;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct RECT
        {
            internal int Left, Top, Right, Bottom;
            internal RECT(int l, int t, int r, int b) { Left = l; Top = t; Right = r; Bottom = b; }
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct DTTOPTS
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
        internal struct MARGINS { public int Left, Right, Top, Bottom; }

        [LibraryImport("gdi32.dll")] internal static partial IntPtr CreateCompatibleDC(IntPtr hdc);
        [LibraryImport("gdi32.dll")] internal static partial IntPtr CreateDIBSection(IntPtr hdc, ref BITMAPINFO bmi, uint usage, out IntPtr bits, IntPtr section, uint offset);
        [LibraryImport("gdi32.dll")] internal static partial IntPtr SelectObject(IntPtr hdc, IntPtr obj);
        [LibraryImport("gdi32.dll")] [return: MarshalAs(UnmanagedType.Bool)] internal static partial bool DeleteObject(IntPtr obj);
        [LibraryImport("gdi32.dll")] [return: MarshalAs(UnmanagedType.Bool)] internal static partial bool DeleteDC(IntPtr hdc);
        [LibraryImport("msimg32.dll")] [return: MarshalAs(UnmanagedType.Bool)] internal static partial bool AlphaBlend(IntPtr hdcDest, int xDest, int yDest, int wDest, int hDest, IntPtr hdcSrc, int xSrc, int ySrc, int wSrc, int hSrc, BLENDFUNCTION bf);
        [LibraryImport("uxtheme.dll")] internal static partial IntPtr OpenThemeData(IntPtr hwnd, [MarshalAs(UnmanagedType.LPWStr)] string classList);
        [LibraryImport("uxtheme.dll")] internal static partial int CloseThemeData(IntPtr hTheme);
        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)] internal static extern int DrawThemeTextEx(IntPtr hTheme, IntPtr hdc, int iPartId, int iStateId, string text, int cchText, uint dwTextFlags, ref RECT rect, ref DTTOPTS opts);
        [LibraryImport("dwmapi.dll")] internal static partial int DwmExtendFrameIntoClientArea(IntPtr hwnd, ref MARGINS margins);
    }
}
