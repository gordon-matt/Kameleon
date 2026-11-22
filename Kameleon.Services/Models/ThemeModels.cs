namespace Kameleon.Models;

/// <summary>A theme as the admin screens show it, without its component types.</summary>
/// <param name="Id">The theme id.</param>
/// <param name="Name">The name shown to administrators.</param>
/// <param name="Version">The registered version.</param>
/// <param name="Description">What the theme is for.</param>
/// <param name="Author">Who wrote the theme.</param>
/// <param name="Kind">Whether the theme is compiled code or a folder of files.</param>
/// <param name="PreviewImageUrl">The preview image, or <see langword="null"/> when the theme has none.</param>
/// <param name="Layouts">The layouts. Empty for a static theme.</param>
/// <param name="DefaultLayoutId">The layout used when nobody has chosen one, or <see langword="null"/> for a static theme.</param>
/// <param name="SupportsRightToLeft"><see langword="true"/> when the theme can render right to left.</param>
public sealed record ThemeSummaryDto(
    string Id,
    string Name,
    string Version,
    string? Description,
    string? Author,
    ThemeKind Kind,
    string? PreviewImageUrl,
    IReadOnlyList<ThemeLayoutDto> Layouts,
    string? DefaultLayoutId,
    bool SupportsRightToLeft)
{
    /// <summary>Copies the fields the admin screens show. Component types are left behind.</summary>
    /// <param name="theme">A registered theme.</param>
    /// <returns>The summary.</returns>
    public static ThemeSummaryDto From(ThemeInfo theme) => new(
        theme.Id,
        theme.Name,
        theme.Version,
        theme.Description,
        theme.Author,
        theme.Kind,
        theme.PreviewImageUrl,
        [.. theme.Layouts.Select(layout => new ThemeLayoutDto(layout.Id, layout.Name, layout.Description))],
        theme.DefaultLayout?.Id,
        theme.SupportsRightToLeft);
}

/// <summary>One layout as the admin screens show it.</summary>
/// <param name="Id">The layout id.</param>
/// <param name="Name">The name shown to administrators.</param>
/// <param name="Description">Optional text shown with the layout.</param>
public sealed record ThemeLayoutDto(string Id, string Name, string? Description);

/// <summary>A theme the current tenant may use, with the tenant's choices about it.</summary>
/// <param name="Theme">The theme summary.</param>
/// <param name="IsEnabled"><see langword="true"/> when the tenant offers it, or when it is the current default.</param>
/// <param name="IsDefault"><see langword="true"/> when visitors see this theme unless they have chosen another.</param>
/// <param name="SettingDefinitions">The settings the theme declares.</param>
/// <param name="Settings">The theme's defaults with this tenant's saved values on top.</param>
public sealed record TenantThemeDto(
    ThemeSummaryDto Theme,
    bool IsEnabled,
    bool IsDefault,
    IReadOnlyList<ThemeSettingDefinition> SettingDefinitions,
    IReadOnlyDictionary<string, string> Settings);

/// <summary>The current tenant's themes and the choices an administrator has saved.</summary>
/// <param name="DefaultThemeId">The tenant's default, or the application default when the tenant has not chosen one.</param>
/// <param name="DefaultLayoutId">The layout stored with that theme. <see langword="null"/> uses the theme's own default.</param>
/// <param name="AllowUserOverride"><see langword="true"/> when signed-in users may choose their own theme.</param>
/// <param name="DefaultIsUnavailable">
/// The saved default is no longer installed or available, so visitors see the fallback theme. The saved value
/// is kept in case the theme comes back; choosing another default clears the warning.
/// </param>
/// <param name="FallbackThemeId">The application fallback, or <see langword="null"/> when none is configured.</param>
/// <param name="Themes">The themes this tenant may use, default first and then by name.</param>
public sealed record TenantThemesDto(
    string? DefaultThemeId,
    string? DefaultLayoutId,
    bool AllowUserOverride,
    bool DefaultIsUnavailable,
    string? FallbackThemeId,
    IReadOnlyList<TenantThemeDto> Themes);

/// <summary>One installed theme and the application-wide decision about it.</summary>
/// <param name="Theme">The theme summary.</param>
/// <param name="IsEnabled"><see langword="false"/> takes the theme away from every tenant. A theme with no stored row is enabled.</param>
/// <param name="Availability">Which tenants may use it. A theme with no stored row uses the configured default.</param>
/// <param name="IsFallback"><see langword="true"/> when this is <see cref="KameleonOptions.FallbackThemeId"/>.</param>
/// <param name="Source">The assembly or folder the theme came from.</param>
public sealed record CatalogThemeDto(
    ThemeSummaryDto Theme,
    bool IsEnabled,
    ThemeAvailability Availability,
    bool IsFallback,
    string Source);

/// <summary>The installed themes, the ones that failed to register, and whether grants can be edited per tenant.</summary>
/// <param name="Themes">The installed themes.</param>
/// <param name="Errors">Themes that were found but not registered, and why.</param>
/// <param name="CanGrantPerTenant"><see langword="false"/> when the host has not registered an <see cref="IThemeTenantDirectory"/>.</param>
public sealed record ThemeCatalogDto(
    IReadOnlyList<CatalogThemeDto> Themes,
    IReadOnlyList<ThemeCatalogError> Errors,
    bool CanGrantPerTenant);

/// <summary>One tenant and whether it was granted a theme.</summary>
/// <param name="TenantId">The tenant key.</param>
/// <param name="TenantName">The name shown in the grant list.</param>
/// <param name="IsGranted"><see langword="true"/> when an application administrator granted the theme.</param>
public sealed record ThemeTenantGrantDto(string TenantId, string TenantName, bool IsGranted);

/// <summary>The themes a signed-in user may choose in the current tenant.</summary>
/// <param name="CanChoose">The tenant allows a choice, the user is signed in, and there is more than one theme to pick.</param>
/// <param name="SelectedThemeId">The user's saved choice, or <see langword="null"/> when they follow the default. A choice that is no longer offered is reported as <see langword="null"/>.</param>
/// <param name="DefaultThemeId">The theme visitors see when they have not chosen one.</param>
/// <param name="Themes">The themes the tenant offers.</param>
public sealed record UserThemeChoicesDto(
    bool CanChoose,
    string? SelectedThemeId,
    string? DefaultThemeId,
    IReadOnlyList<ThemeSummaryDto> Themes);

/// <summary>The theme and layout to make the tenant's default.</summary>
public sealed record SetDefaultThemeRequest
{
    /// <summary>The theme id. It must be available to the current tenant.</summary>
    public string ThemeId { get; init; } = string.Empty;

    /// <summary>Null uses the theme's own default layout.</summary>
    public string? LayoutId { get; init; }
}

/// <summary>The values to store for one theme in the current tenant.</summary>
public sealed record SaveThemeSettingsRequest
{
    /// <summary>The theme id. It must be available to the current tenant.</summary>
    public string ThemeId { get; init; } = string.Empty;

    /// <summary>An empty or null value returns that setting to the theme's default.</summary>
    public IReadOnlyDictionary<string, string?> Values { get; init; } = new Dictionary<string, string?>();
}
