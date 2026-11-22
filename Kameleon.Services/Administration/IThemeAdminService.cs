namespace Kameleon.Administration;

/// <summary>
/// The current tenant's theme settings. The tenant always comes from <see cref="IThemeTenantProvider"/>, never
/// from the caller, so a tenant administrator cannot reach another tenant's settings.
/// </summary>
public interface IThemeAdminService
{
    /// <summary>The themes this tenant may use, whether or not it has enabled them.</summary>
    /// <param name="cancellationToken">Cancels the settings read.</param>
    /// <returns>
    /// The tenant's themes, read from the store rather than the cache. Forbidden when the caller may not view them.
    /// An unexpected failure is an error whose message is "The theme settings could not be loaded."
    /// </returns>
    Task<Result<TenantThemesDto>> GetAsync(CancellationToken cancellationToken = default);

    /// <summary>Also enables the theme, since a default nobody can see makes no sense.</summary>
    /// <param name="request">The theme and, optionally, one of its layouts. A null layout uses the theme's own default.</param>
    /// <param name="cancellationToken">Cancels the read and the save.</param>
    /// <returns>
    /// Success when the default is saved and the theme is enabled. Forbidden when the caller may not manage the tenant.
    /// Not found when the theme is not available to this tenant. Invalid when the layout does not belong to that theme.
    /// An unexpected failure is an error whose message is "The theme settings could not be saved."
    /// </returns>
    Task<Result> SetDefaultAsync(SetDefaultThemeRequest request, CancellationToken cancellationToken = default);

    /// <summary>Whether the tenant offers the theme. The default theme cannot be turned off.</summary>
    /// <param name="themeId">The theme id. The lookup is case-sensitive.</param>
    /// <param name="enabled"><see langword="false"/> turns the theme off for this tenant.</param>
    /// <param name="cancellationToken">Cancels the read and the save.</param>
    /// <returns>
    /// Success when the flag is saved. Forbidden when the caller may not manage the tenant.
    /// Not found when the theme is not available to this tenant. Invalid when turning off the current default.
    /// An unexpected failure is an error whose message is "The theme settings could not be saved."
    /// </returns>
    Task<Result> SetEnabledAsync(string themeId, bool enabled, CancellationToken cancellationToken = default);

    /// <summary>Saves whether users in this tenant may choose their own theme. The current default theme and layout are written with it.</summary>
    /// <param name="allow"><see langword="true"/> lets a signed-in user pick among the themes the tenant offers.</param>
    /// <param name="cancellationToken">Cancels the read and the save.</param>
    /// <returns>
    /// Success when the flag is saved. Forbidden when the caller may not manage the tenant.
    /// An unexpected failure is an error whose message is "The setting could not be saved."
    /// </returns>
    Task<Result> SetAllowUserOverrideAsync(bool allow, CancellationToken cancellationToken = default);

    /// <summary>Saves the tenant's values for one theme. An empty or null value returns that setting to the theme's default.</summary>
    /// <param name="request">The theme and the values to store. A boolean is stored in lowercase. Unknown keys are rejected.</param>
    /// <param name="cancellationToken">Cancels the read and the save.</param>
    /// <returns>
    /// Success when the values are stored. Forbidden when the caller may not manage the tenant.
    /// Not found when the theme is not available to this tenant. Invalid when a value does not match its definition.
    /// An unexpected failure is an error whose message is "The theme settings could not be saved."
    /// </returns>
    Task<Result> SaveSettingsAsync(SaveThemeSettingsRequest request, CancellationToken cancellationToken = default);
}
