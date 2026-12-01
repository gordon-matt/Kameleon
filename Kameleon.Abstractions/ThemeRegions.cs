namespace Kameleon;

/// <summary>
/// Conventional region names, so that pages and themes written by different people line up. Regions are a
/// convention, not a contract: a theme may leave any of them out, reorder them or add regions of its own.
/// </summary>
public static class ThemeRegions
{
    /// <summary>The page header. The value is <c>Header</c>.</summary>
    public const string Header = "Header";

    /// <summary>The site's main menu. The value is <c>PrimaryNavigation</c>.</summary>
    public const string PrimaryNavigation = "PrimaryNavigation";

    /// <summary>The breadcrumb trail. The value is <c>Breadcrumbs</c>.</summary>
    public const string Breadcrumbs = "Breadcrumbs";

    /// <summary>A banner above the page body. The value is <c>Hero</c>.</summary>
    public const string Hero = "Hero";

    /// <summary>A column beside the page body. The value is <c>Sidebar</c>.</summary>
    public const string Sidebar = "Sidebar";

    /// <summary>A second column beside the page body. The value is <c>Aside</c>.</summary>
    public const string Aside = "Aside";

    /// <summary>The page footer. The value is <c>Footer</c>.</summary>
    public const string Footer = "Footer";

    /// <summary>Content drawn over the page, such as a dialog. The value is <c>Overlay</c>.</summary>
    public const string Overlay = "Overlay";
}