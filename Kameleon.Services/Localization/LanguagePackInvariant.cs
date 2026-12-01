namespace Kameleon.Localization;

/// <summary>
/// English text shipped with Kameleon. The culture is invariant, so it is the fallback
/// when a request culture has no translation.
/// </summary>
[LocalizePack]
public sealed class LanguagePackInvariant : ILanguagePack
{
    /// <summary>The invariant strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => null;

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KameleonStrings.Nav.Themes] = "Themes",
        [KameleonStrings.Nav.SiteThemes] = "Site themes",
        [KameleonStrings.Nav.Catalog] = "Theme catalog",
        [KameleonStrings.Nav.Primary] = "Primary",

        [KameleonStrings.Picker.Theme] = "Theme",
        [KameleonStrings.Picker.SiteDefault] = "Site default",
        [KameleonStrings.Picker.SiteDefaultNamed] = "Site default ({0})",

        [KameleonStrings.Settings.Description] = "Choose the theme visitors see, which themes are offered, and each theme's settings.",
        [KameleonStrings.Settings.Loading] = "Loading themes…",
        [KameleonStrings.Settings.CouldNotLoad] = "The themes could not be loaded",
        [KameleonStrings.Settings.DefaultUnavailable] = "The default theme is no longer available.",
        [KameleonStrings.Settings.DefaultUnavailableBody] = "Visitors see {0} until another default is chosen.",
        [KameleonStrings.Settings.BuiltIn] = "the site's built-in layout",
        [KameleonStrings.Settings.AllowChoice] = "Let signed-in users choose their own theme",
        [KameleonStrings.Settings.AllowChoiceBody] = "They can pick any theme turned on below. Visitors who have not chosen see the default.",
        [KameleonStrings.Settings.NoThemes] = "No themes available",
        [KameleonStrings.Settings.NoThemesBody] = "No installed theme is available to this site yet.",
        [KameleonStrings.Settings.Default] = "Default",
        [KameleonStrings.Settings.Version] = "Version {0}",
        [KameleonStrings.Settings.StylesOnly] = "Styles only",
        [KameleonStrings.Settings.Layout] = "Layout",
        [KameleonStrings.Settings.ThemeDefault] = "Theme default ({0})",
        [KameleonStrings.Settings.None] = "none",
        [KameleonStrings.Settings.Offered] = "Offered to visitors",
        [KameleonStrings.Settings.MakeDefault] = "Make default",
        [KameleonStrings.Settings.SettingsButton] = "Settings",
        [KameleonStrings.Settings.PickColor] = "Pick {0}",
        [KameleonStrings.Settings.Reset] = "Reset to defaults",
        [KameleonStrings.Settings.Cancel] = "Cancel",
        [KameleonStrings.Settings.Save] = "Save",
        [KameleonStrings.Settings.Saving] = "Saving…",
        [KameleonStrings.Settings.UsersCanChoose] = "Users can now choose their own theme.",
        [KameleonStrings.Settings.EveryoneSeesDefault] = "Everyone now sees the default theme.",
        [KameleonStrings.Settings.NowOffered] = "{0} is now offered.",
        [KameleonStrings.Settings.NoLongerOffered] = "{0} is no longer offered.",
        [KameleonStrings.Settings.NowDefault] = "{0} is now the default theme.",
        [KameleonStrings.Settings.LayoutChanged] = "Layout changed.",
        [KameleonStrings.Settings.SavedSettings] = "Saved the settings of {0}.",
        [KameleonStrings.Settings.Drawer] = "{0} settings",

        [KameleonStrings.Catalog.Description] = "Every installed theme. Turn a theme off for everyone, or make it available only to the sites you choose.",
        [KameleonStrings.Catalog.Reload] = "Reload themes",
        [KameleonStrings.Catalog.Loading] = "Loading themes…",
        [KameleonStrings.Catalog.CouldNotLoad] = "The themes could not be loaded",
        [KameleonStrings.Catalog.OneNotLoaded] = "One theme was not loaded",
        [KameleonStrings.Catalog.ManyNotLoaded] = "{0} themes were not loaded",
        [KameleonStrings.Catalog.NoThemes] = "No themes installed",
        [KameleonStrings.Catalog.NoThemesBody] = "Register a compiled theme or add a folder with a theme.json to the themes folder.",
        [KameleonStrings.Catalog.Theme] = "Theme",
        [KameleonStrings.Catalog.Kind] = "Kind",
        [KameleonStrings.Catalog.AvailableTo] = "Available to",
        [KameleonStrings.Catalog.Enabled] = "Enabled",
        [KameleonStrings.Catalog.Actions] = "Actions",
        [KameleonStrings.Catalog.Fallback] = "Fallback",
        [KameleonStrings.Catalog.Compiled] = "Compiled",
        [KameleonStrings.Catalog.Static] = "Static",
        [KameleonStrings.Catalog.WhoCanUse] = "Who can use {0}",
        [KameleonStrings.Catalog.EverySite] = "Every site",
        [KameleonStrings.Catalog.SelectedSites] = "Selected sites",
        [KameleonStrings.Catalog.On] = "On",
        [KameleonStrings.Catalog.Off] = "Off",
        [KameleonStrings.Catalog.Sites] = "Sites",
        [KameleonStrings.Catalog.NeedsDirectory] = "Choosing sites needs a list of them: register an IThemeTenantDirectory.",
        [KameleonStrings.Catalog.LoadingSites] = "Loading sites…",
        [KameleonStrings.Catalog.NoSites] = "No sites",
        [KameleonStrings.Catalog.NoSitesBody] = "There are no sites to grant this theme to.",
        [KameleonStrings.Catalog.Drawer] = "Sites that can use {0}",
        [KameleonStrings.Catalog.Reloaded] = "Themes reloaded.",
        [KameleonStrings.Catalog.NowEnabled] = "{0} is enabled.",
        [KameleonStrings.Catalog.NowDisabled] = "{0} is disabled for every site.",
        [KameleonStrings.Catalog.ChangedWho] = "Changed who can use {0}.",

        [KameleonStrings.Errors.SettingsNotLoaded] = "The theme settings could not be loaded.",
        [KameleonStrings.Errors.CatalogNotLoaded] = "The theme catalog could not be loaded.",
        [KameleonStrings.Errors.NoLayout] = "{0} has no layout by that name.",
        [KameleonStrings.Errors.IsDefault] = "{0} is the default theme. Choose another default before turning it off.",
        [KameleonStrings.Errors.SettingNotSaved] = "The setting could not be saved.",
        [KameleonStrings.Errors.NotAvailable] = "Theme {0} is not available to this site.",
        [KameleonStrings.Errors.SettingsNotSaved] = "The theme settings could not be saved.",
        [KameleonStrings.Errors.TenantsNotLoaded] = "The tenants could not be loaded.",
        [KameleonStrings.Errors.NotInstalled] = "Theme {0} is not installed.",
        [KameleonStrings.Errors.TenantNotFound] = "Tenant {0} was not found.",
        [KameleonStrings.Errors.ChangeNotSaved] = "The change could not be saved.",
        [KameleonStrings.Errors.IsFallback] = "{0} is the fallback theme and cannot be disabled.",
        [KameleonStrings.Errors.UnknownAvailability] = "Unknown availability.",
        [KameleonStrings.Errors.NotOffered] = "That theme is not offered on this site.",
        [KameleonStrings.Errors.ThemeNotSaved] = "Your theme could not be saved.",
        [KameleonStrings.Errors.NoSetting] = "This theme has no setting by that name.",
        [KameleonStrings.Errors.MaxLength] = "{0} can be at most {1} characters.",
        [KameleonStrings.Errors.NoControl] = "{0} cannot contain line breaks or control characters.",
        [KameleonStrings.Errors.Hex] = "{0} must be a hex colour such as #0f766e.",
        [KameleonStrings.Errors.Bool] = "{0} must be true or false.",
        [KameleonStrings.Errors.Choice] = "{0} must be one of: {1}.",
        [KameleonStrings.Errors.Url] = "{0} must be a path starting with / or an http or https address.",

        [KameleonStrings.Sample.AccentColour] = "Accent colour",
        [KameleonStrings.Sample.FullWidthContent] = "Full-width content",
        [KameleonStrings.Sample.FullWidthContentHelp] = "Use container-fluid instead of a fixed-width container.",
        [KameleonStrings.Sample.NavbarAndLinks] = "The navbar and the links.",
        [KameleonStrings.Sample.Density] = "Density",
        [KameleonStrings.Sample.Comfortable] = "comfortable",
        [KameleonStrings.Sample.Compact] = "compact",
        [KameleonStrings.Sample.Tagline] = "Tagline",
        [KameleonStrings.Sample.TaglineHelp] = "Shown under the site name.",
        [KameleonStrings.Sample.RoundedCorners] = "Rounded corners",
        [KameleonStrings.Sample.SideNavigation] = "Side navigation",
        [KameleonStrings.Sample.WithSidebar] = "With sidebar",
        [KameleonStrings.Sample.FullWidth] = "Full width",
        [KameleonStrings.Sample.NavbarAndSidebar] = "Navbar and sidebar",
        [KameleonStrings.Sample.AtlasDescription] = "A compact theme with navigation down the left and its own article cards.",
        [KameleonStrings.Sample.AuroraDescription] = "An airy editorial theme with a top header and a sidebar on the right.",
        [KameleonStrings.Sample.BootstrapDescription] = "A Bootstrap 5 theme: navbar, hero, card sidebar and the standard grid.",
        [KameleonStrings.Sample.HarbourDescription] = "A calm navy theme that restyles the site's own layout. No code, just CSS.",
    };
}