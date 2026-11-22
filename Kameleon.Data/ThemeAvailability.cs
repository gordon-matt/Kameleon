namespace Kameleon;

/// <summary>Which tenants may use an installed theme. A tenant still has to enable a theme it may use.</summary>
public enum ThemeAvailability
{
    /// <summary>Every tenant may use the theme. A tenant still has to enable it.</summary>
    AllTenants = 0,

    /// <summary>Only tenants an administrator has granted the theme to.</summary>
    SelectedTenants = 1,
}
