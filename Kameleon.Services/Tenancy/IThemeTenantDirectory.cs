namespace Kameleon.Tenancy;

/// <summary>
/// Lists the host's tenants, so an application administrator can grant a theme to some of them. Optional:
/// without it, themes can still be made available to all tenants or to none.
/// </summary>
public interface IThemeTenantDirectory
{
    /// <summary>Lists the host's tenants.</summary>
    /// <param name="cancellationToken">Cancels the host's tenant query.</param>
    /// <returns>The tenants. An empty list means there is nobody to grant a theme to.</returns>
    Task<IReadOnlyList<ThemeTenant>> ListAsync(CancellationToken cancellationToken = default);
}

/// <param name="Id">The same key <see cref="IThemeTenantProvider.GetTenantId"/> returns for that tenant.</param>
/// <param name="Name">The name shown when granting the theme.</param>
public sealed record ThemeTenant(string Id, string Name);
