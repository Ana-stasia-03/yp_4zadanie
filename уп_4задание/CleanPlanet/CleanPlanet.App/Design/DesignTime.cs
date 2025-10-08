using System.ComponentModel;
using System.Windows.Forms;

namespace CleanPlanet.App.Design;

public static class DesignTime
{
    /// <summary>Надёжная проверка режима дизайнера VS.</summary>
    public static bool IsDesignMode(Control? c = null) =>
        LicenseManager.UsageMode == LicenseUsageMode.Designtime ||
        (c?.Site?.DesignMode ?? false);
}
