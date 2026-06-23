using System.ComponentModel;

namespace Transparency
{
    public static class DesignTimeHelper
    {
        public static bool IsDesignTime =>
            LicenseManager.UsageMode == LicenseUsageMode.Designtime ||
            System.Diagnostics.Process.GetCurrentProcess().ProcessName
            is "devenv" or "DesignToolsServer";
    }
}
