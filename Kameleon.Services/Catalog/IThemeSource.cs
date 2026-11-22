using System.Collections.ObjectModel;

namespace Kameleon.Catalog;

/// <summary>
/// Somewhere themes come from. Kameleon ships one for compiled themes and one for static theme folders; a host
/// can add its own. Everything a source returns is validated by the catalog, so a source does not need to.
/// </summary>
public interface IThemeSource
{
    /// <summary>Called when the catalog is built and each time it is reloaded.</summary>
    /// <returns>The themes the source could read, and the ones it could not.</returns>
    ThemeSourceResult Load();
}

/// <summary>What one source found.</summary>
/// <param name="Themes">The themes the source could read. The catalog still validates them.</param>
/// <param name="Errors">Themes the source found but could not read, such as a malformed <c>theme.json</c>.</param>
public sealed record ThemeSourceResult(IReadOnlyList<ThemeCandidate> Themes, IReadOnlyList<ThemeCatalogError> Errors)
{
    /// <summary>A source that found nothing.</summary>
    public static ThemeSourceResult Empty { get; } = new([], []);
}

/// <summary>A theme as a source found it, before validation.</summary>
public sealed record ThemeCandidate
{
    /// <summary>The assembly or folder, shown with any error about the theme.</summary>
    public required string Source { get; init; }

    /// <summary>Whether the candidate is compiled code or a folder of files.</summary>
    public required ThemeKind Kind { get; init; }

    /// <summary>The id, name, version, and assets the source read.</summary>
    public required ThemeDescriptor Descriptor { get; init; }

    /// <summary>The layouts. A static theme leaves this empty.</summary>
    public IReadOnlyList<ThemeLayoutDescriptor> Layouts { get; init; } = [];

    /// <summary>Replacement components keyed by view name. A static theme leaves this empty.</summary>
    public IReadOnlyDictionary<string, Type> Views { get; init; } = ReadOnlyDictionary<string, Type>.Empty;

    /// <summary>The settings an administrator can change.</summary>
    public IReadOnlyList<ThemeSettingDefinition> Settings { get; init; } = [];

    /// <inheritdoc cref="ThemeInfo.AssetBasePath"/>
    public required string AssetBasePath { get; init; }

    /// <summary>For a static theme, the folder its assets are served from. Null for a compiled theme.</summary>
    public string? ContentRoot { get; init; }
}

/// <summary>Why one theme was not registered.</summary>
/// <param name="Source">The assembly, folder, or source type the error came from.</param>
/// <param name="ThemeId"><see langword="null"/> when the source could not tell which theme it was.</param>
/// <param name="Message">Why the theme was not registered.</param>
public sealed record ThemeCatalogError(string Source, string? ThemeId, string Message);
