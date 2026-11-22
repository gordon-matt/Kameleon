namespace Kameleon.Administration;

/// <summary>The signed-in user's own theme choice in the current tenant.</summary>
public interface IUserThemeService
{
    /// <summary>The themes the current visitor may choose, and the choice that is saved.</summary>
    /// <param name="cancellationToken">Cancels the settings read.</param>
    /// <returns>
    /// The choices. An anonymous visitor gets <see cref="UserThemeChoicesDto.CanChoose"/> as <see langword="false"/>.
    /// A saved choice that is no longer offered is reported as none. An unexpected failure is an error whose message is
    /// "The themes could not be loaded."
    /// </returns>
    Task<Result<UserThemeChoicesDto>> GetChoicesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Saves the user's choice. Null follows the tenant default again. Refused when the tenant does not allow a
    /// choice or the theme is not one it offers; the id is never trusted as given.
    /// </summary>
    /// <param name="themeId">The theme to use, or <see langword="null"/> to follow the tenant default.</param>
    /// <param name="cancellationToken">Cancels the settings read and the save.</param>
    /// <returns>
    /// Success when the choice is stored. Forbidden for an anonymous visitor or when the tenant does not allow a choice.
    /// Invalid when the theme is missing or not offered. An unexpected failure is an error whose message is
    /// "Your theme could not be saved."
    /// </returns>
    Task<Result> SetAsync(string? themeId, CancellationToken cancellationToken = default);
}
