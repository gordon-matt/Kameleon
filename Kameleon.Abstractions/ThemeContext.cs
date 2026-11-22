namespace Kameleon;

/// <summary>
/// The theme in effect for the current request or circuit. It is resolved on the server from the tenant's
/// settings, never from anything the browser sends, and is passed to theme components as a cascading value.
/// </summary>
public sealed record ThemeContext
{
    /// <summary>Empty for a single-tenant site.</summary>
    public required string TenantId { get; init; }

    /// <summary>Null for an anonymous visitor.</summary>
    public string? UserId { get; init; }

    /// <summary>Null when no theme could be resolved, in which case the host's own layout is used.</summary>
    public ThemeInfo? Theme { get; init; }

    /// <summary>Null for a static theme or when <see cref="Theme"/> is null.</summary>
    public ThemeLayoutInfo? Layout { get; init; }

    /// <summary>True when the visitor's own choice replaced the tenant's default theme.</summary>
    public bool IsUserOverride { get; init; }

    /// <summary>The theme's settings: its defaults with the tenant's saved values on top.</summary>
    public IReadOnlyDictionary<string, string> Settings { get; init; } = ReadOnlyDictionary<string, string>.Empty;

    /// <summary>The resolved theme's id, or <see langword="null"/> when <see cref="Theme"/> is <see langword="null"/>.</summary>
    public string? ThemeId => Theme?.Id;

    /// <summary>A context with no theme, so the host layout is used.</summary>
    /// <param name="tenantId">The tenant key. Empty for a single-tenant site.</param>
    /// <param name="userId">The visitor, or <see langword="null"/> when anonymous.</param>
    /// <returns>A context whose <see cref="Theme"/> and <see cref="Layout"/> are <see langword="null"/>.</returns>
    public static ThemeContext None(string tenantId, string? userId) => new() { TenantId = tenantId, UserId = userId };

    /// <inheritdoc cref="ThemeInfo.Asset"/>
    public string Asset(string path) => Theme?.Asset(path) ?? path;

    /// <summary>The saved value of a theme setting, after the theme's default has been applied.</summary>
    /// <param name="key">The setting key. The lookup is case-sensitive.</param>
    /// <returns>The value, or <see langword="null"/> when the theme has no setting by that key.</returns>
    public string? Setting(string key) => Settings.GetValueOrDefault(key);

    /// <summary>True when a <see cref="ThemeSettingKind.Boolean"/> setting is on.</summary>
    public bool IsSettingOn(string key) => string.Equals(Setting(key), "true", StringComparison.OrdinalIgnoreCase);
}
