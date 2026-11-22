namespace Kameleon.Security;

/// <summary>
/// The permission checks Kameleon's services make before reading or changing settings, so the rules hold even
/// when a screen forgets to check. The <c>Kameleon</c> package implements this with authorization policies; a
/// host that uses only <c>Kameleon.Services</c> must register its own.
/// </summary>
public interface IThemeAuthorization
{
    /// <summary>May see the current tenant's theme settings.</summary>
    /// <param name="cancellationToken">Accepted for the service signature. The shipped policy check does not observe it.</param>
    /// <returns><see langword="true"/> when the current user may view the tenant's themes.</returns>
    Task<bool> CanViewAsync(CancellationToken cancellationToken = default);

    /// <summary>May change the current tenant's theme settings.</summary>
    /// <param name="cancellationToken">Accepted for the service signature. The shipped policy check does not observe it.</param>
    /// <returns><see langword="true"/> when the current user may change the tenant's themes.</returns>
    Task<bool> CanManageAsync(CancellationToken cancellationToken = default);

    /// <summary>May change application-wide settings and grant themes to any tenant.</summary>
    /// <param name="cancellationToken">Accepted for the service signature. The shipped policy check does not observe it.</param>
    /// <returns><see langword="true"/> when the current user may manage the catalog.</returns>
    Task<bool> CanManageCatalogAsync(CancellationToken cancellationToken = default);
}

/// <summary>Registered when nothing else is, so that a missing registration fails closed.</summary>
internal sealed class DenyThemeAuthorization : IThemeAuthorization
{
    public Task<bool> CanViewAsync(CancellationToken cancellationToken = default) => Task.FromResult(false);

    public Task<bool> CanManageAsync(CancellationToken cancellationToken = default) => Task.FromResult(false);

    public Task<bool> CanManageCatalogAsync(CancellationToken cancellationToken = default) => Task.FromResult(false);
}
