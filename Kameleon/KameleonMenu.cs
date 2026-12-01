using Heroicsoft.NetForge.Components.Navigation;
using Localize;
using Microsoft.Extensions.Localization;

namespace Kameleon;

/// <summary>Puts the theme screens on the host menu. The host places it with <c>AddKameleon()</c>.</summary>
public sealed class KameleonMenuContributor(IOptions<KameleonOptions> options) : INetForgeMenuContributor
{
    // A singleton. A scoped IStringLocalizer captured here would stay on the first request.
    // This localizer reads the culture when Contribute runs.
    private readonly IStringLocalizer text = new LanguagePackLocalizer([]);

    /// <summary>The contributor name passed to <c>AddContributor</c>. The value is <c>Kameleon</c>.</summary>
    public string Name => "Kameleon";

    /// <summary>The menu used when the host does not place this contributor. The value is <c>Appearance</c>.</summary>
    public string DefaultMenu => "Appearance";

    /// <summary>
    /// Adds a Themes item whose children are Site themes and Theme catalog, under <see cref="KameleonOptions.AdminPath"/>.
    /// </summary>
    /// <param name="group">The menu group that receives the item.</param>
    /// <param name="configure">
    /// Adjusts the parent item after its children are added. <see langword="null"/> keeps the title Themes and the palette icon.
    /// </param>
    /// <remarks>
    /// Site themes uses <see cref="KameleonOptions.ManagerRoles"/>. Theme catalog uses <see cref="KameleonOptions.CatalogManagerRoles"/>.
    /// An empty role list stores no roles, so the link is not hidden. The pages and services still check the policies.
    /// </remarks>
    public void Contribute(INetForgeMenuGroupBuilder group, Action<NetForgeMenuItemOptions>? configure) => group.AddCustom(item =>
    {
        var settings = options.Value;
        item.Title = text[KameleonStrings.Nav.Themes];
        item.Icon = "palette";
        item.Url = settings.AdminPath;
        item.Roles = Roles(settings.ManagerRoles);
        item.AddChild(child =>
        {
            child.Title = text[KameleonStrings.Nav.SiteThemes];
            child.Icon = "palette";
            child.Url = settings.AdminPath;
            child.Roles = Roles(settings.ManagerRoles);
        });
        item.AddChild(child =>
        {
            child.Title = text[KameleonStrings.Nav.Catalog];
            child.Icon = "grid";
            child.Url = settings.AdminPath + "/catalog";
            child.Roles = Roles(settings.CatalogManagerRoles);
        });
        configure?.Invoke(item);
    });

    /// <remarks>Only hides the links: the pages and services check the policies themselves.</remarks>
    private static string? Roles(IList<string> roles) => roles.Count == 0 ? null : string.Join(',', roles);
}

/// <summary>Places the Kameleon contributor on a menu group.</summary>
public static class KameleonMenuExtensions
{
    extension(INetForgeMenuGroupBuilder menu)
    {
        /// <summary>Adds the Kameleon contributor to this group. The callback can retitle the parent; the children stay unless the callback changes them.</summary>
        /// <param name="configure">Adjusts the parent menu item. <see langword="null"/> keeps the title Themes and the palette icon.</param>
        /// <returns>The same menu group.</returns>
        public INetForgeMenuGroupBuilder AddKameleon(Action<NetForgeMenuItemOptions>? configure = null) =>
            menu.AddContributor("Kameleon", configure);
    }
}