namespace Kameleon.Administration;

/// <summary>
/// Application-wide theme decisions: which installed themes may be used, and by which tenants. Installing and
/// removing compiled themes belongs to whatever installs the host's packages or plugins, not to Kameleon.
/// </summary>
public interface IThemeCatalogAdminService
{
    /// <summary>Every installed theme, whether it is enabled, and which tenants may use it.</summary>
    /// <param name="cancellationToken">Cancels the catalog read.</param>
    /// <returns>
    /// The catalog. A theme with no stored row is enabled and uses <see cref="KameleonOptions.DefaultAvailability"/>.
    /// Forbidden when the caller may not manage the catalog.
    /// An unexpected failure is an error whose message is "The theme catalog could not be loaded."
    /// </returns>
    Task<Result<ThemeCatalogDto>> GetAsync(CancellationToken cancellationToken = default);

    /// <summary>Disabling takes the theme away from every tenant at once. The fallback theme cannot be disabled.</summary>
    /// <param name="themeId">The theme id. The lookup is case-sensitive.</param>
    /// <param name="enabled"><see langword="false"/> disables the theme for every tenant.</param>
    /// <param name="cancellationToken">Cancels the catalog read and the save.</param>
    /// <returns>
    /// Success when the flag is saved and every cached resolution is cleared. Forbidden when the caller may not manage the catalog.
    /// Not found when the theme is not installed. Invalid when disabling <see cref="KameleonOptions.FallbackThemeId"/>.
    /// An unexpected failure is an error whose message is "The change could not be saved."
    /// </returns>
    Task<Result> SetEnabledAsync(string themeId, bool enabled, CancellationToken cancellationToken = default);

    /// <summary>Chooses whether every tenant may use the theme or only tenants that have been granted it.</summary>
    /// <param name="themeId">The theme id. The lookup is case-sensitive.</param>
    /// <param name="availability">The new availability. A value outside the enum is rejected.</param>
    /// <param name="cancellationToken">Cancels the catalog read and the save.</param>
    /// <returns>
    /// Success when the availability is saved and every cached resolution is cleared.
    /// Forbidden when the caller may not manage the catalog. Not found when the theme is not installed.
    /// Invalid when <paramref name="availability"/> is not a defined value.
    /// An unexpected failure is an error whose message is "The change could not be saved."
    /// </returns>
    Task<Result> SetAvailabilityAsync(string themeId, ThemeAvailability availability, CancellationToken cancellationToken = default);

    /// <summary>Every tenant from the host's <see cref="IThemeTenantDirectory"/> and whether it was granted the theme.</summary>
    /// <param name="themeId">The theme id. The lookup is case-sensitive.</param>
    /// <param name="cancellationToken">Cancels the directory and grant reads.</param>
    /// <returns>
    /// The tenants, ordered by name. An empty list when the host has no directory.
    /// Forbidden when the caller may not manage the catalog. Not found when the theme is not installed.
    /// An unexpected failure is an error whose message is "The tenants could not be loaded."
    /// </returns>
    Task<Result<IReadOnlyList<ThemeTenantGrantDto>>> GetGrantsAsync(string themeId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Grants or revokes a theme for one tenant. Only matters while the theme is available to selected tenants.
    /// A tenant that loses its default theme falls back without its saved default being rewritten.
    /// </summary>
    /// <param name="themeId">The theme id. The lookup is case-sensitive.</param>
    /// <param name="tenantId">The tenant key. When a directory is registered, a key it does not list is rejected.</param>
    /// <param name="granted"><see langword="false"/> revokes the grant. Enabling and saved settings are left as they are.</param>
    /// <param name="cancellationToken">Cancels the directory read and the save.</param>
    /// <returns>
    /// Success when the grant is saved and that tenant's cache is cleared.
    /// Forbidden when the caller may not manage the catalog. Not found when the theme is not installed or the tenant is not in the directory.
    /// An unexpected failure is an error whose message is "The change could not be saved."
    /// </returns>
    Task<Result> SetGrantAsync(string themeId, string tenantId, bool granted, CancellationToken cancellationToken = default);

    /// <summary>Reads static theme folders again and clears every cached resolution. Compiled themes change only when the application restarts.</summary>
    /// <param name="cancellationToken">Accepted for the service signature. The reload itself does not observe it.</param>
    /// <returns>Success after the catalog is rebuilt. Forbidden when the caller may not manage the catalog.</returns>
    Task<Result> ReloadAsync(CancellationToken cancellationToken = default);
}
