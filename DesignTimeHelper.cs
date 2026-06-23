using System.ComponentModel;

namespace Transparency
{
    public static class DesignTimeHelper
    {
        public static bool IsDesignTime
        {
            get
            {
                string processName = System.Diagnostics.Process.GetCurrentProcess().ProcessName;

                return LicenseManager.UsageMode == LicenseUsageMode.Designtime ||
                       processName == "devenv" ||
                       processName == "DesignToolsServer";
            }
        }
    }
}
