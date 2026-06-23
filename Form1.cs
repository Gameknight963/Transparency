using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Drawing;
using System;
using static Transparency.Win32;

namespace Transparency
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            BackColor = Color.Black; // Color.Black is alpha zero afaik
            base.OnLoad(e);
            MARGINS m = new MARGINS { Left = -1, Right = -1, Top = -1, Bottom = -1 };
            Marshal.ThrowExceptionForHR(DwmExtendFrameIntoClientArea(Handle, ref m));
        }
    }
}
