using System.Runtime.InteropServices;

namespace Transparency
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        [DllImport("dwmapi.dll")]
        static extern int DwmExtendFrameIntoClientArea(IntPtr hwnd, ref MARGINS margins);

        [StructLayout(LayoutKind.Sequential)]
        struct MARGINS { public int Left, Right, Top, Bottom; }

        protected override void OnLoad(EventArgs e)
        {
            BackColor = Color.Black; // Color.Black is alpha zero afaik
            base.OnLoad(e);
            MARGINS m = new MARGINS { Left = -1, Right = -1, Top = -1, Bottom = -1 };
            Marshal.ThrowExceptionForHR(DwmExtendFrameIntoClientArea(Handle, ref m));
        }
    }
}
