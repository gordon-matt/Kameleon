namespace Kameleon.Resolution;

/// <summary>
/// Clears cached resolutions and tells open Blazor circuits to resolve their theme again. Kameleon's own
/// services call it after every change; call it yourself after changing theme settings any other way.
/// </summary>
public interface IThemeChangeNotifier
{
    /// <summary>Raised after the cache is cleared. It can fire on any thread.</summary>
    event EventHandler<ThemeChangedEventArgs>? Changed;

    /// <summary>Drops the cached settings for one tenant and raises <see cref="Changed"/> for every user in it.</summary>
    /// <param name="tenantId">The tenant whose cache version is incremented. The comparison is case-sensitive.</param>
    void TenantChanged(string tenantId);

    /// <summary>Drops one user's cached choice and raises <see cref="Changed"/> for that user.</summary>
    /// <param name="tenantId">The tenant the user belongs to.</param>
    /// <param name="userId">The user whose choice changed.</param>
    void UserChanged(string tenantId, string userId);

    /// <summary>For changes that can affect every tenant, such as disabling a theme or reloading the catalog.</summary>
    void AllChanged();
}

/// <summary>Which tenant and user must resolve their theme again.</summary>
/// <param name="tenantId"><see langword="null"/> when every tenant is affected.</param>
/// <param name="userId">Set when only one user's choice changed. <see langword="null"/> affects every user in the tenant.</param>
public sealed class ThemeChangedEventArgs(string? tenantId, string? userId) : EventArgs
{
    /// <summary>The tenant that changed, or <see langword="null"/> when every tenant is affected.</summary>
    public string? TenantId { get; } = tenantId;

    /// <summary>The user whose choice changed, or <see langword="null"/> when the whole tenant is affected.</summary>
    public string? UserId { get; } = userId;

    /// <summary>Whether a circuit showing this tenant and user needs to resolve again.</summary>
    /// <param name="tenantId">The circuit's tenant. The comparison is case-sensitive.</param>
    /// <param name="userId">The circuit's user, or <see langword="null"/> for an anonymous visitor.</param>
    /// <returns>
    /// <see langword="true"/> when this event names no tenant, or names this tenant and either no user or this user.
    /// </returns>
    public bool Affects(string tenantId, string? userId) =>
        TenantId is null
        || (string.Equals(TenantId, tenantId, StringComparison.Ordinal)
            && (UserId is null || string.Equals(UserId, userId, StringComparison.Ordinal)));
}
