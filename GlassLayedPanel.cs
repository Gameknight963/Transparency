using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System;
using System.Linq;
using static Transparency.Win32;

namespace Transparency
{
    public class GlassLayeredPanel : Control
    {
        [Category("Appearance")]
        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public byte Opacity { get; set; } = 128;

        private static readonly Dictionary<Form, List<GlassLayeredPanel>> _panels = new Dictionary<Form, List<GlassLayeredPanel>>();

        protected override void OnParentChanged(EventArgs e)
        {
            base.OnParentChanged(e);
            Form form = FindForm();
            if (form == null) return;

            if (!_panels.TryGetValue(form, out List<GlassLayeredPanel> value))
            {
                value = new List<GlassLayeredPanel>();
                _panels[form] = value;
                form.Paint += OnFormPaint;
                form.FormClosed += OnFormClosed;
            }

            value.Add(this);
        }

        protected override void OnPaint(PaintEventArgs e) { }
        protected override void OnPaintBackground(PaintEventArgs e) { }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x00000020; // WS_EX_TRANSPARENT
                return cp;
            }
        }

        protected override void Dispose(bool disposing)
        {
            Form form = FindForm();
            if (form != null && _panels.TryGetValue(form, out List<GlassLayeredPanel> panels))
                panels.Remove(this);
            base.Dispose(disposing);
        }

        private static void OnFormPaint(object sender, PaintEventArgs e)
        {
            Form form = (Form)sender;
            if (!_panels.TryGetValue(form, out List<GlassLayeredPanel> panels)) return;
            if (panels.Count == 0) return;

            int w = form.ClientSize.Width;
            int h = form.ClientSize.Height;
            if (w <= 0 || h <= 0) return;

            IntPtr hdcDest = e.Graphics.GetHdc();

            BITMAPINFO bmi = new BITMAPINFO();
            bmi.bmiHeader.biSize = Marshal.SizeOf<BITMAPINFOHEADER>();
            bmi.bmiHeader.biWidth = w;
            bmi.bmiHeader.biHeight = -h;
            bmi.bmiHeader.biPlanes = 1;
            bmi.bmiHeader.biBitCount = 32;
            bmi.bmiHeader.biCompression = 0;

            IntPtr bits = IntPtr.Zero;
            IntPtr hBitmap = CreateDIBSection(hdcDest, ref bmi, 0, out bits, IntPtr.Zero, 0);
            IntPtr hdcMem = CreateCompatibleDC(hdcDest);
            IntPtr oldBitmap = SelectObject(hdcMem, hBitmap);

            // paint each panel in Z-order (back to front) into the bitmap
            // Z-order is reverse of Controls index — higher index = further back
            List<GlassLayeredPanel> sorted = panels
                .OrderBy(p => form.Controls.GetChildIndex(p))
                .Reverse()
                .ToList();

            unsafe
            {
                foreach (GlassLayeredPanel panel in sorted)
                {
                    byte a = panel.Opacity;
                    byte r = (byte)(panel.BackColor.R * a / 255);
                    byte g8 = (byte)(panel.BackColor.G * a / 255);
                    byte b = (byte)(panel.BackColor.B * a / 255);
                    uint pixel = (uint)((a << 24) | (r << 16) | (g8 << 8) | b);

                    uint* p = (uint*)bits;
                    int startX = panel.Left;
                    int startY = panel.Top;

                    for (int y = 0; y < panel.Height; y++)
                    {
                        for (int x = 0; x < panel.Width; x++)
                        {
                            int px = startX + x;
                            int py = startY + y;
                            if (px < 0 || py < 0 || px >= w || py >= h) continue;

                            // blend this panel's pixel over whatever is already in the bitmap
                            uint existing = p[py * w + px];
                            byte ea = (byte)(existing >> 24);
                            byte er = (byte)(existing >> 16);
                            byte eg = (byte)(existing >> 8);
                            byte eb = (byte)(existing);

                            // SRC_OVER blending
                            byte outA = (byte)(a + ea * (255 - a) / 255);
                            byte outR = outA == 0 ? (byte)0 : (byte)((r * a + er * ea * (255 - a) / 255) / outA);
                            byte outG = outA == 0 ? (byte)0 : (byte)((g8 * a + eg * ea * (255 - a) / 255) / outA);
                            byte outB = outA == 0 ? (byte)0 : (byte)((b * a + eb * ea * (255 - a) / 255) / outA);

                            p[py * w + px] = (uint)((outA << 24) | (outR << 16) | (outG << 8) | outB);
                        }
                    }
                }
            }

            BLENDFUNCTION blend = new BLENDFUNCTION
            {
                BlendOp = 0,
                BlendFlags = 0,
                SourceConstantAlpha = 255,
                AlphaFormat = 1
            };

            Win32.AlphaBlend(hdcDest, 0, 0, w, h, hdcMem, 0, 0, w, h, blend);

            Win32.SelectObject(hdcMem, oldBitmap);
            Win32.DeleteObject(hBitmap);
            Win32.DeleteDC(hdcMem);
            e.Graphics.ReleaseHdc(hdcDest);
        }

        private static void OnFormClosed(object sender, FormClosedEventArgs e)
        {
            Form form = (Form)sender;
            form.Paint -= OnFormPaint;
            form.FormClosed -= OnFormClosed;
            _panels.Remove(form);
        }
    }
}
