namespace Kameleon;

/// <summary>
/// A theme that passed validation and is in the catalog. Asset paths are already resolved against
/// <see cref="AssetBasePath"/>, so a component never builds a theme URL by hand.
/// </summary>
public sealed record ThemeInfo
{
    /// <summary>The theme id stored in settings. Lookups are case-sensitive.</summary>
    public required string Id { get; init; }

    /// <summary>The name shown to administrators.</summary>
    public required string Name { get; init; }

    /// <summary>The semantic version that won when more than one theme shared <see cref="Id"/>.</summary>
    public required string Version { get; init; }

    /// <summary>What the theme is for.</summary>
    public string? Description { get; init; }

    /// <summary>Who wrote the theme.</summary>
    public string? Author { get; init; }

    /// <summary>Whether the theme is compiled code or a folder of files.</summary>
    public required ThemeKind Kind { get; init; }

    /// <summary>
    /// Where the theme's assets are served from, relative to the document's base address and ending with
    /// <c>/</c>: <c>_content/{Assembly}/</c> for a compiled theme, <c>themes/{id}/{version}/</c> for a static one.
    /// Relative so that a tenant path prefix in <c>&lt;base href&gt;</c> is kept.
    /// </summary>
    public required string AssetBasePath { get; init; }

    /// <summary>Empty for a static theme, which renders inside the host's layout.</summary>
    public IReadOnlyList<ThemeLayoutInfo> Layouts { get; init; } = [];

    /// <summary>Null for a static theme.</summary>
    public ThemeLayoutInfo? DefaultLayout { get; init; }

    /// <summary>Stylesheet URLs in the order <c>ThemeHead</c> links them. Each one has already been resolved with <see cref="Asset"/>.</summary>
    public IReadOnlyList<string> StylesheetUrls { get; init; } = [];

    /// <summary>Script URLs that <c>ThemeHead</c> loads with <c>defer</c>, already resolved with <see cref="Asset"/>.</summary>
    public IReadOnlyList<string> ScriptUrls { get; init; } = [];

    /// <summary>The preview image URL, or <see langword="null"/> when the theme has none.</summary>
    public string? PreviewImageUrl { get; init; }

    /// <summary>Replacement components keyed by the view name the host renders through <see cref="Components.ThemeView"/>.</summary>
    public IReadOnlyDictionary<string, Type> Views { get; init; } = ReadOnlyDictionary<string, Type>.Empty;

    /// <summary>Values an administrator can change for each tenant.</summary>
    public IReadOnlyList<ThemeSettingDefinition> Settings { get; init; } = [];

    /// <summary><see langword="true"/> when the theme can render right to left.</summary>
    public bool SupportsRightToLeft { get; init; }

    /// <summary>The assembly or folder the theme came from, for diagnostics.</summary>
    public required string Source { get; init; }

    /// <summary>
    /// The URL of one of the theme's assets, such as <c>images/logo.svg</c>. An absolute <c>http</c> or
    /// <c>https</c> address is returned unchanged.
    /// </summary>
    public string Asset(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return AssetBasePath;
        }

        if (Uri.TryCreate(path, UriKind.Absolute, out var uri) && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp))
        {
            return path;
        }

        return AssetBasePath + path.TrimStart('/');
    }

    /// <summary>The layout with this id, or null when the theme has none by that id.</summary>
    public ThemeLayoutInfo? FindLayout(string? layoutId) =>
        string.IsNullOrEmpty(layoutId)
            ? null
            : Layouts.FirstOrDefault(layout => string.Equals(layout.Id, layoutId, StringComparison.Ordinal));
}

/// <summary>One layout of a registered theme, with the component that renders it.</summary>
/// <param name="Id">The layout id. <see cref="ThemeInfo.FindLayout"/> compares it case-sensitively.</param>
/// <param name="Name">The name shown to administrators.</param>
/// <param name="Description">Optional text shown with the layout. <see langword="null"/> when the theme gave none.</param>
/// <param name="ComponentType">The layout component.</param>
public sealed record ThemeLayoutInfo(string Id, string Name, string? Description, Type ComponentType);
