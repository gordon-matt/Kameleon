namespace Kameleon.Settings;

/// <summary>
/// Where theme decisions are kept. Kameleon uses its EF Core store when a <c>Kameleon.Data.*</c> provider is
/// registered and an in-memory store otherwise. A host can register its own, for example to keep the values in
/// a settings table it already has; it must then call <see cref="Resolution.IThemeChangeNotifier"/> after
/// writing outside Kameleon's services.
/// </summary>
/// <remarks>Every method takes the tenant explicitly. Deciding which tenant a caller may touch is the services' job.</remarks>
public interface IThemeSettingsStore
{
    /// <summary>Every stored catalog decision. A theme with no row uses the application defaults.</summary>
    /// <param name="cancellationToken">Cancels the read.</param>
    /// <returns>The stored rows.</returns>
    Task<IReadOnlyList<ThemeCatalogRecord>> GetCatalogAsync(CancellationToken cancellationToken = default);

    /// <summary>Inserts or replaces the catalog row for one theme.</summary>
    /// <param name="record">The enabled flag and availability to store.</param>
    /// <param name="updatedBy">The user id written on the row. <see langword="null"/> when nobody is signed in.</param>
    /// <param name="cancellationToken">Cancels the write.</param>
    /// <returns>A task that completes when the row is stored.</returns>
    Task SaveCatalogAsync(ThemeCatalogRecord record, string? updatedBy, CancellationToken cancellationToken = default);

    /// <summary>The tenant's default theme, layout, and user-choice flag.</summary>
    /// <param name="tenantId">The tenant key.</param>
    /// <param name="cancellationToken">Cancels the read.</param>
    /// <returns>The row, or <see langword="null"/> when the tenant has not saved settings.</returns>
    Task<TenantThemeSettingsRecord?> GetTenantSettingsAsync(string tenantId, CancellationToken cancellationToken = default);

    /// <summary>Inserts or replaces the tenant's default theme, layout, and user-choice flag.</summary>
    /// <param name="record">The values to store. A null default theme means the application default.</param>
    /// <param name="updatedBy">The user id written on the row. <see langword="null"/> when nobody is signed in.</param>
    /// <param name="cancellationToken">Cancels the write.</param>
    /// <returns>A task that completes when the row is stored.</returns>
    Task SaveTenantSettingsAsync(TenantThemeSettingsRecord record, string? updatedBy, CancellationToken cancellationToken = default);

    /// <summary>Every theme row stored for one tenant.</summary>
    /// <param name="tenantId">The tenant key.</param>
    /// <param name="cancellationToken">Cancels the read.</param>
    /// <returns>The rows. A theme with no row uses the application defaults.</returns>
    Task<IReadOnlyList<TenantThemeRecord>> GetTenantThemesAsync(string tenantId, CancellationToken cancellationToken = default);

    /// <summary>Every tenant's record for one theme, for granting it to tenants.</summary>
    /// <param name="themeId">The theme id.</param>
    /// <param name="cancellationToken">Cancels the read.</param>
    /// <returns>The rows, including tenants that were not granted the theme.</returns>
    Task<IReadOnlyList<TenantThemeRecord>> GetThemeTenantsAsync(string themeId, CancellationToken cancellationToken = default);

    /// <summary>Inserts or replaces one tenant's grant, enabled flag, and setting values for one theme.</summary>
    /// <param name="record">The values to store.</param>
    /// <param name="updatedBy">The user id written on the row. <see langword="null"/> when nobody is signed in.</param>
    /// <param name="cancellationToken">Cancels the write.</param>
    /// <returns>A task that completes when the row is stored.</returns>
    Task SaveTenantThemeAsync(TenantThemeRecord record, string? updatedBy, CancellationToken cancellationToken = default);

    /// <summary>The theme a user chose in one tenant.</summary>
    /// <param name="tenantId">The tenant key.</param>
    /// <param name="userId">The user id.</param>
    /// <param name="cancellationToken">Cancels the read.</param>
    /// <returns>The theme id, or <see langword="null"/> when the user follows the tenant default.</returns>
    Task<string?> GetUserThemeAsync(string tenantId, string userId, CancellationToken cancellationToken = default);

    /// <summary>Null removes the user's choice, so they follow the tenant default again.</summary>
    /// <param name="tenantId">The tenant key.</param>
    /// <param name="userId">The user id.</param>
    /// <param name="themeId">The theme to store, or <see langword="null"/> to delete the choice.</param>
    /// <param name="cancellationToken">Cancels the write.</param>
    /// <returns>A task that completes when the choice is stored or removed.</returns>
    Task SetUserThemeAsync(string tenantId, string userId, string? themeId, CancellationToken cancellationToken = default);
}

/// <summary>The stored decision for one installed theme.</summary>
/// <param name="ThemeId">The theme id.</param>
/// <param name="IsEnabled"><see langword="false"/> takes the theme away from every tenant.</param>
/// <param name="Availability">Which tenants may use the theme.</param>
public sealed record ThemeCatalogRecord(string ThemeId, bool IsEnabled, ThemeAvailability Availability);

/// <summary>The stored default for one tenant.</summary>
/// <param name="TenantId">The tenant key.</param>
/// <param name="DefaultThemeId">The tenant's default theme, or <see langword="null"/> to use the application default.</param>
/// <param name="DefaultLayoutId">A layout of <paramref name="DefaultThemeId"/>, or <see langword="null"/> for that theme's own default.</param>
/// <param name="AllowUserOverride"><see langword="true"/> when signed-in users may choose their own theme.</param>
public sealed record TenantThemeSettingsRecord(string TenantId, string? DefaultThemeId, string? DefaultLayoutId, bool AllowUserOverride);

/// <summary>One theme as stored for one tenant.</summary>
/// <param name="TenantId">The tenant key.</param>
/// <param name="ThemeId">The theme id.</param>
/// <param name="IsGranted"><see langword="true"/> when an application administrator granted the theme. It is read only while availability is selected tenants.</param>
/// <param name="IsEnabled"><see langword="true"/> when the tenant offers the theme.</param>
/// <param name="Configuration">The tenant's setting values. Unknown and invalid values are dropped when they are read.</param>
public sealed record TenantThemeRecord(
    string TenantId,
    string ThemeId,
    bool IsGranted,
    bool IsEnabled,
    IReadOnlyDictionary<string, string> Configuration);
