namespace Kameleon.Catalog;

/// <summary>
/// Every theme that is installed and valid, whoever may use it. Eligibility for a tenant is decided elsewhere;
/// being in the catalog grants nothing.
/// </summary>
public interface IThemeCatalog
{
        /// <summary>
    /// The registered themes, ordered by name. When two candidates share an id, the higher version is kept.
    /// A compiled theme wins over a static theme of the same version, and otherwise the source name decides.
    /// </summary>
    IReadOnlyList<ThemeInfo> Themes { get; }

    /// <summary>Themes that were found but not registered, and why.</summary>
    IReadOnlyList<ThemeCatalogError> Errors { get; }

    /// <summary>Finds a registered theme by id.</summary>
    /// <param name="themeId">The theme id. <see langword="null"/> and a different case return <see langword="null"/>.</param>
    /// <returns>The theme, or <see langword="null"/> when it was not registered.</returns>
    ThemeInfo? Find(string? themeId);

    /// <summary>The folder a static theme's assets are served from, or null for any other theme.</summary>
    /// <param name="themeId">The theme id. The lookup is case-sensitive.</param>
    /// <returns>The content folder, or <see langword="null"/> for a compiled theme or an unknown id.</returns>
    string? GetContentRoot(string themeId);

    /// <summary>
    /// Reads every source again, for static themes added or changed on disk. Compiled themes only change when
    /// the application restarts. Callers should also clear cached resolutions.
    /// </summary>
    /// <remarks>The new catalog replaces the old one as a whole. A source that throws is recorded in <see cref="Errors"/> and the other sources are still read.</remarks>
    void Reload();
}
