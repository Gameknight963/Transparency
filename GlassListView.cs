using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;
using System;

namespace Transparency
{
    public class GlassListView : ListView
    {
        [Category("Appearance")]
        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public byte Opacity { get; set; } = 128;
        [Category("Appearance")]
        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public bool OwnerDrawColumnHeaders = true;

        public GlassListView()
        {
            OwnerDraw = !DesignTimeHelper.IsDesignTime;
        }

        protected override void WndProc(ref Message m)
        {
            if (DesignTimeHelper.IsDesignTime)
            {
                base.WndProc(ref m);
                return;
            }
            if (m.Msg == 0x0014) // WM_ERASEBKGND
            {
                Graphics g = Graphics.FromHdc(m.WParam);
                g.Clear(Color.Black);
                Glass.DrawRectangle(g, ClientRectangle, BackColor, Opacity);
                m.Result = (IntPtr)1;
                g.Dispose();
                return;
            }
            base.WndProc(ref m);
        }

        protected override void OnDrawColumnHeader(DrawListViewColumnHeaderEventArgs e)
        {
            if (!OwnerDrawColumnHeaders)
            {
                e.DrawDefault = true;
                return;
            }
            float dpiScale = e.Graphics.DpiX / 96f;
            int offset = (int)(4 / dpiScale);
            Rectangle bounds = new Rectangle(e.Bounds.X + offset, e.Bounds.Y, e.Bounds.Width - offset, e.Bounds.Height);
            Glass.DrawRectangle(e.Graphics, e.Bounds, BackColor, Opacity);
            IntPtr hdc = e.Graphics.GetHdc();
            Glass.DrawText(hdc, e.Header.Text, e.Font, bounds, e.ForeColor, ContentAlignment.MiddleLeft, 0);
            e.Graphics.ReleaseHdc(hdc);
            base.OnDrawColumnHeader(e);
        }

        protected override void OnDrawItem(DrawListViewItemEventArgs e)
        {
            Rectangle iconBounds = e.Item.GetBounds(ItemBoundsPortion.Icon);
            Rectangle labelBounds = e.Item.GetBounds(ItemBoundsPortion.Label);

            Color textColor = ForeColor;

            if (e.Item.Selected && Focused)
            {
                Glass.DrawRectangle(e.Graphics, labelBounds, SystemColors.Highlight);
                textColor = SystemColors.HighlightText;
            }
            if (LargeImageList != null)
            {
                Image image = null;

                if (e.Item.ImageIndex >= 0 && e.Item.ImageIndex < LargeImageList.Images.Count)
                    image = LargeImageList.Images[e.Item.ImageIndex];
                else if (!string.IsNullOrEmpty(e.Item.ImageKey))
                    image = LargeImageList.Images[e.Item.ImageKey];

                if (image != null)
                {
                    int x = iconBounds.X + (iconBounds.Width - image.Width) / 2;
                    int y = iconBounds.Y + (iconBounds.Height - image.Height) / 2;

                    e.Graphics.DrawImage(image, x, y, image.Width, image.Height);
                }
            }

            if (View != View.Details)
            {
                float dpiScale = e.Graphics.DpiX / 96f;
                int offset = (int)(4 / dpiScale);
                Rectangle textBounds = View == View.LargeIcon
                    ? labelBounds
                    : new Rectangle(labelBounds.X + offset, labelBounds.Y, labelBounds.Width - offset, labelBounds.Height);
                ContentAlignment textAlign = View == View.LargeIcon
                    ? ContentAlignment.TopCenter
                    : ContentAlignment.MiddleLeft;
                IntPtr hdc = e.Graphics.GetHdc();
                Glass.DrawText(hdc, e.Item.Text, Font, textBounds, textColor, textAlign, 0);
                e.Graphics.ReleaseHdc(hdc);
            }

            if (Focused && e.Item.Focused)
            {
                ControlPaint.DrawFocusRectangle(e.Graphics, labelBounds);
            }
            base.OnDrawItem(e);
        }

        protected override void OnDrawSubItem(DrawListViewSubItemEventArgs e)
        {
            float dpiScale = e.Graphics.DpiX / 96f;
            int offset = (int)(4 / dpiScale);
            Rectangle bounds = new Rectangle(e.Bounds.X + offset, e.Bounds.Y, e.Bounds.Width - offset, e.Bounds.Height);
            Color textColor = e.Item.Selected && Focused ? SystemColors.HighlightText : ForeColor;
            Glass.DrawRectangle(e.Graphics, e.Bounds, e.Item.Selected && Focused ? SystemColors.Highlight : BackColor, Opacity);
            IntPtr hdc = e.Graphics.GetHdc();
            Glass.DrawText(hdc, e.SubItem.Text, Font, bounds, textColor, ContentAlignment.MiddleLeft, 0);
            e.Graphics.ReleaseHdc(hdc);
            base.OnDrawSubItem(e);
        }
    }
}
