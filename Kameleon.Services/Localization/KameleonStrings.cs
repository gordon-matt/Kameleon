namespace Kameleon.Localization;

/// <summary>
/// Catalog keys for the theme screens. Each value is a key, not the English text.
/// The invariant text lives in <see cref="LanguagePackInvariant"/>.
/// </summary>
public static class KameleonStrings
{
    /// <summary>Key prefix. The value is <c>Kameleon/</c>.</summary>
    public const string Prefix = "Kameleon/";

    /// <summary>Shared menu.</summary>
    public static class Nav
    {
        /// <summary>Catalog key <c>Kameleon/Nav.Themes</c>.</summary>
        public const string Themes = Prefix + "Nav.Themes";

        /// <summary>Catalog key <c>Kameleon/Nav.SiteThemes</c>.</summary>
        public const string SiteThemes = Prefix + "Nav.SiteThemes";

        /// <summary>Catalog key <c>Kameleon/Nav.Catalog</c>.</summary>
        public const string Catalog = Prefix + "Nav.Catalog";

        /// <summary>Catalog key <c>Kameleon/Nav.Primary</c>.</summary>
        public const string Primary = Prefix + "Nav.Primary";
    }

    /// <summary>The visitor theme picker.</summary>
    public static class Picker
    {
        /// <summary>Catalog key <c>Kameleon/Picker.Theme</c>.</summary>
        public const string Theme = Prefix + "Picker.Theme";

        /// <summary>Catalog key <c>Kameleon/Picker.SiteDefault</c>.</summary>
        public const string SiteDefault = Prefix + "Picker.SiteDefault";

        /// <summary>Catalog key <c>Kameleon/Picker.SiteDefaultNamed</c>.</summary>
        public const string SiteDefaultNamed = Prefix + "Picker.SiteDefaultNamed";
    }

    /// <summary>The current site's theme screen.</summary>
    public static class Settings
    {
        /// <summary>Catalog key <c>Kameleon/Settings.Description</c>.</summary>
        public const string Description = Prefix + "Settings.Description";

        /// <summary>Catalog key <c>Kameleon/Settings.Loading</c>.</summary>
        public const string Loading = Prefix + "Settings.Loading";

        /// <summary>Catalog key <c>Kameleon/Settings.CouldNotLoad</c>.</summary>
        public const string CouldNotLoad = Prefix + "Settings.CouldNotLoad";

        /// <summary>Catalog key <c>Kameleon/Settings.DefaultUnavailable</c>.</summary>
        public const string DefaultUnavailable = Prefix + "Settings.DefaultUnavailable";

        /// <summary>Catalog key <c>Kameleon/Settings.DefaultUnavailableBody</c>.</summary>
        public const string DefaultUnavailableBody = Prefix + "Settings.DefaultUnavailableBody";

        /// <summary>Catalog key <c>Kameleon/Settings.BuiltIn</c>.</summary>
        public const string BuiltIn = Prefix + "Settings.BuiltIn";

        /// <summary>Catalog key <c>Kameleon/Settings.AllowChoice</c>.</summary>
        public const string AllowChoice = Prefix + "Settings.AllowChoice";

        /// <summary>Catalog key <c>Kameleon/Settings.AllowChoiceBody</c>.</summary>
        public const string AllowChoiceBody = Prefix + "Settings.AllowChoiceBody";

        /// <summary>Catalog key <c>Kameleon/Settings.NoThemes</c>.</summary>
        public const string NoThemes = Prefix + "Settings.NoThemes";

        /// <summary>Catalog key <c>Kameleon/Settings.NoThemesBody</c>.</summary>
        public const string NoThemesBody = Prefix + "Settings.NoThemesBody";

        /// <summary>Catalog key <c>Kameleon/Settings.Default</c>.</summary>
        public const string Default = Prefix + "Settings.Default";

        /// <summary>Catalog key <c>Kameleon/Settings.Version</c>.</summary>
        public const string Version = Prefix + "Settings.Version";

        /// <summary>Catalog key <c>Kameleon/Settings.StylesOnly</c>.</summary>
        public const string StylesOnly = Prefix + "Settings.StylesOnly";

        /// <summary>Catalog key <c>Kameleon/Settings.Layout</c>.</summary>
        public const string Layout = Prefix + "Settings.Layout";

        /// <summary>Catalog key <c>Kameleon/Settings.ThemeDefault</c>.</summary>
        public const string ThemeDefault = Prefix + "Settings.ThemeDefault";

        /// <summary>Catalog key <c>Kameleon/Settings.None</c>.</summary>
        public const string None = Prefix + "Settings.None";

        /// <summary>Catalog key <c>Kameleon/Settings.Offered</c>.</summary>
        public const string Offered = Prefix + "Settings.Offered";

        /// <summary>Catalog key <c>Kameleon/Settings.MakeDefault</c>.</summary>
        public const string MakeDefault = Prefix + "Settings.MakeDefault";

        /// <summary>Catalog key <c>Kameleon/Settings.SettingsButton</c>.</summary>
        public const string SettingsButton = Prefix + "Settings.SettingsButton";

        /// <summary>Catalog key <c>Kameleon/Settings.PickColor</c>.</summary>
        public const string PickColor = Prefix + "Settings.PickColor";

        /// <summary>Catalog key <c>Kameleon/Settings.Reset</c>.</summary>
        public const string Reset = Prefix + "Settings.Reset";

        /// <summary>Catalog key <c>Kameleon/Settings.Cancel</c>.</summary>
        public const string Cancel = Prefix + "Settings.Cancel";

        /// <summary>Catalog key <c>Kameleon/Settings.Save</c>.</summary>
        public const string Save = Prefix + "Settings.Save";

        /// <summary>Catalog key <c>Kameleon/Settings.Saving</c>.</summary>
        public const string Saving = Prefix + "Settings.Saving";

        /// <summary>Catalog key <c>Kameleon/Settings.UsersCanChoose</c>.</summary>
        public const string UsersCanChoose = Prefix + "Settings.UsersCanChoose";

        /// <summary>Catalog key <c>Kameleon/Settings.EveryoneSeesDefault</c>.</summary>
        public const string EveryoneSeesDefault = Prefix + "Settings.EveryoneSeesDefault";

        /// <summary>Catalog key <c>Kameleon/Settings.NowOffered</c>.</summary>
        public const string NowOffered = Prefix + "Settings.NowOffered";

        /// <summary>Catalog key <c>Kameleon/Settings.NoLongerOffered</c>.</summary>
        public const string NoLongerOffered = Prefix + "Settings.NoLongerOffered";

        /// <summary>Catalog key <c>Kameleon/Settings.NowDefault</c>.</summary>
        public const string NowDefault = Prefix + "Settings.NowDefault";

        /// <summary>Catalog key <c>Kameleon/Settings.LayoutChanged</c>.</summary>
        public const string LayoutChanged = Prefix + "Settings.LayoutChanged";

        /// <summary>Catalog key <c>Kameleon/Settings.SavedSettings</c>.</summary>
        public const string SavedSettings = Prefix + "Settings.SavedSettings";

        /// <summary>Catalog key <c>Kameleon/Settings.Drawer</c>.</summary>
        public const string Drawer = Prefix + "Settings.Drawer";
    }

    /// <summary>The theme catalog screen.</summary>
    public static class Catalog
    {
        /// <summary>Catalog key <c>Kameleon/Catalog.Description</c>.</summary>
        public const string Description = Prefix + "Catalog.Description";

        /// <summary>Catalog key <c>Kameleon/Catalog.Reload</c>.</summary>
        public const string Reload = Prefix + "Catalog.Reload";

        /// <summary>Catalog key <c>Kameleon/Catalog.Loading</c>.</summary>
        public const string Loading = Prefix + "Catalog.Loading";

        /// <summary>Catalog key <c>Kameleon/Catalog.CouldNotLoad</c>.</summary>
        public const string CouldNotLoad = Prefix + "Catalog.CouldNotLoad";

        /// <summary>Catalog key <c>Kameleon/Catalog.OneNotLoaded</c>.</summary>
        public const string OneNotLoaded = Prefix + "Catalog.OneNotLoaded";

        /// <summary>Catalog key <c>Kameleon/Catalog.ManyNotLoaded</c>.</summary>
        public const string ManyNotLoaded = Prefix + "Catalog.ManyNotLoaded";

        /// <summary>Catalog key <c>Kameleon/Catalog.NoThemes</c>.</summary>
        public const string NoThemes = Prefix + "Catalog.NoThemes";

        /// <summary>Catalog key <c>Kameleon/Catalog.NoThemesBody</c>.</summary>
        public const string NoThemesBody = Prefix + "Catalog.NoThemesBody";

        /// <summary>Catalog key <c>Kameleon/Catalog.Theme</c>.</summary>
        public const string Theme = Prefix + "Catalog.Theme";

        /// <summary>Catalog key <c>Kameleon/Catalog.Kind</c>.</summary>
        public const string Kind = Prefix + "Catalog.Kind";

        /// <summary>Catalog key <c>Kameleon/Catalog.AvailableTo</c>.</summary>
        public const string AvailableTo = Prefix + "Catalog.AvailableTo";

        /// <summary>Catalog key <c>Kameleon/Catalog.Enabled</c>.</summary>
        public const string Enabled = Prefix + "Catalog.Enabled";

        /// <summary>Catalog key <c>Kameleon/Catalog.Actions</c>.</summary>
        public const string Actions = Prefix + "Catalog.Actions";

        /// <summary>Catalog key <c>Kameleon/Catalog.Fallback</c>.</summary>
        public const string Fallback = Prefix + "Catalog.Fallback";

        /// <summary>Catalog key <c>Kameleon/Catalog.Compiled</c>.</summary>
        public const string Compiled = Prefix + "Catalog.Compiled";

        /// <summary>Catalog key <c>Kameleon/Catalog.Static</c>.</summary>
        public const string Static = Prefix + "Catalog.Static";

        /// <summary>Catalog key <c>Kameleon/Catalog.WhoCanUse</c>.</summary>
        public const string WhoCanUse = Prefix + "Catalog.WhoCanUse";

        /// <summary>Catalog key <c>Kameleon/Catalog.EverySite</c>.</summary>
        public const string EverySite = Prefix + "Catalog.EverySite";

        /// <summary>Catalog key <c>Kameleon/Catalog.SelectedSites</c>.</summary>
        public const string SelectedSites = Prefix + "Catalog.SelectedSites";

        /// <summary>Catalog key <c>Kameleon/Catalog.On</c>.</summary>
        public const string On = Prefix + "Catalog.On";

        /// <summary>Catalog key <c>Kameleon/Catalog.Off</c>.</summary>
        public const string Off = Prefix + "Catalog.Off";

        /// <summary>Catalog key <c>Kameleon/Catalog.Sites</c>.</summary>
        public const string Sites = Prefix + "Catalog.Sites";

        /// <summary>Catalog key <c>Kameleon/Catalog.NeedsDirectory</c>.</summary>
        public const string NeedsDirectory = Prefix + "Catalog.NeedsDirectory";

        /// <summary>Catalog key <c>Kameleon/Catalog.LoadingSites</c>.</summary>
        public const string LoadingSites = Prefix + "Catalog.LoadingSites";

        /// <summary>Catalog key <c>Kameleon/Catalog.NoSites</c>.</summary>
        public const string NoSites = Prefix + "Catalog.NoSites";

        /// <summary>Catalog key <c>Kameleon/Catalog.NoSitesBody</c>.</summary>
        public const string NoSitesBody = Prefix + "Catalog.NoSitesBody";

        /// <summary>Catalog key <c>Kameleon/Catalog.Drawer</c>.</summary>
        public const string Drawer = Prefix + "Catalog.Drawer";

        /// <summary>Catalog key <c>Kameleon/Catalog.Reloaded</c>.</summary>
        public const string Reloaded = Prefix + "Catalog.Reloaded";

        /// <summary>Catalog key <c>Kameleon/Catalog.NowEnabled</c>.</summary>
        public const string NowEnabled = Prefix + "Catalog.NowEnabled";

        /// <summary>Catalog key <c>Kameleon/Catalog.NowDisabled</c>.</summary>
        public const string NowDisabled = Prefix + "Catalog.NowDisabled";

        /// <summary>Catalog key <c>Kameleon/Catalog.ChangedWho</c>.</summary>
        public const string ChangedWho = Prefix + "Catalog.ChangedWho";
    }

    /// <summary>Messages the services return to the screens.</summary>
    public static class Errors
    {
        /// <summary>Catalog key <c>Kameleon/Errors.SettingsNotLoaded</c>.</summary>
        public const string SettingsNotLoaded = Prefix + "Errors.SettingsNotLoaded";

        /// <summary>Catalog key <c>Kameleon/Errors.CatalogNotLoaded</c>.</summary>
        public const string CatalogNotLoaded = Prefix + "Errors.CatalogNotLoaded";

        /// <summary>Catalog key <c>Kameleon/Errors.NoLayout</c>.</summary>
        public const string NoLayout = Prefix + "Errors.NoLayout";

        /// <summary>Catalog key <c>Kameleon/Errors.IsDefault</c>.</summary>
        public const string IsDefault = Prefix + "Errors.IsDefault";

        /// <summary>Catalog key <c>Kameleon/Errors.SettingNotSaved</c>.</summary>
        public const string SettingNotSaved = Prefix + "Errors.SettingNotSaved";

        /// <summary>Catalog key <c>Kameleon/Errors.NotAvailable</c>.</summary>
        public const string NotAvailable = Prefix + "Errors.NotAvailable";

        /// <summary>Catalog key <c>Kameleon/Errors.SettingsNotSaved</c>.</summary>
        public const string SettingsNotSaved = Prefix + "Errors.SettingsNotSaved";

        /// <summary>Catalog key <c>Kameleon/Errors.TenantsNotLoaded</c>.</summary>
        public const string TenantsNotLoaded = Prefix + "Errors.TenantsNotLoaded";

        /// <summary>Catalog key <c>Kameleon/Errors.NotInstalled</c>.</summary>
        public const string NotInstalled = Prefix + "Errors.NotInstalled";

        /// <summary>Catalog key <c>Kameleon/Errors.TenantNotFound</c>.</summary>
        public const string TenantNotFound = Prefix + "Errors.TenantNotFound";

        /// <summary>Catalog key <c>Kameleon/Errors.ChangeNotSaved</c>.</summary>
        public const string ChangeNotSaved = Prefix + "Errors.ChangeNotSaved";

        /// <summary>Catalog key <c>Kameleon/Errors.IsFallback</c>.</summary>
        public const string IsFallback = Prefix + "Errors.IsFallback";

        /// <summary>Catalog key <c>Kameleon/Errors.UnknownAvailability</c>.</summary>
        public const string UnknownAvailability = Prefix + "Errors.UnknownAvailability";

        /// <summary>Catalog key <c>Kameleon/Errors.NotOffered</c>.</summary>
        public const string NotOffered = Prefix + "Errors.NotOffered";

        /// <summary>Catalog key <c>Kameleon/Errors.ThemeNotSaved</c>.</summary>
        public const string ThemeNotSaved = Prefix + "Errors.ThemeNotSaved";

        /// <summary>Catalog key <c>Kameleon/Errors.NoSetting</c>.</summary>
        public const string NoSetting = Prefix + "Errors.NoSetting";

        /// <summary>Catalog key <c>Kameleon/Errors.MaxLength</c>.</summary>
        public const string MaxLength = Prefix + "Errors.MaxLength";

        /// <summary>Catalog key <c>Kameleon/Errors.NoControl</c>.</summary>
        public const string NoControl = Prefix + "Errors.NoControl";

        /// <summary>Catalog key <c>Kameleon/Errors.Hex</c>.</summary>
        public const string Hex = Prefix + "Errors.Hex";

        /// <summary>Catalog key <c>Kameleon/Errors.Bool</c>.</summary>
        public const string Bool = Prefix + "Errors.Bool";

        /// <summary>Catalog key <c>Kameleon/Errors.Choice</c>.</summary>
        public const string Choice = Prefix + "Errors.Choice";

        /// <summary>Catalog key <c>Kameleon/Errors.Url</c>.</summary>
        public const string Url = Prefix + "Errors.Url";
    }

    /// <summary>
    /// Text written into the sample themes. Each value is the English sentence, and that sentence is the catalog key.
    /// The admin looks the sentence up, so the sample translates without a key stored in the theme.
    /// </summary>
    public static class Sample
    {
        /// <summary>Sample theme text <c>Accent colour</c>.</summary>
        public const string AccentColour = "Accent colour";

        /// <summary>Sample theme text <c>Full-width content</c>.</summary>
        public const string FullWidthContent = "Full-width content";

        /// <summary>Sample theme text <c>Use container-fluid instead of a fixed-width container.</c>.</summary>
        public const string FullWidthContentHelp = "Use container-fluid instead of a fixed-width container.";

        /// <summary>Sample theme text <c>The navbar and the links.</c>.</summary>
        public const string NavbarAndLinks = "The navbar and the links.";

        /// <summary>Sample theme text <c>Density</c>.</summary>
        public const string Density = "Density";

        /// <summary>Sample theme text <c>comfortable</c>.</summary>
        public const string Comfortable = "comfortable";

        /// <summary>Sample theme text <c>compact</c>.</summary>
        public const string Compact = "compact";

        /// <summary>Sample theme text <c>Tagline</c>.</summary>
        public const string Tagline = "Tagline";

        /// <summary>Sample theme text <c>Shown under the site name.</c>.</summary>
        public const string TaglineHelp = "Shown under the site name.";

        /// <summary>Sample theme text <c>Rounded corners</c>.</summary>
        public const string RoundedCorners = "Rounded corners";

        /// <summary>Sample theme text <c>Side navigation</c>.</summary>
        public const string SideNavigation = "Side navigation";

        /// <summary>Sample theme text <c>With sidebar</c>.</summary>
        public const string WithSidebar = "With sidebar";

        /// <summary>Sample theme text <c>Full width</c>.</summary>
        public const string FullWidth = "Full width";

        /// <summary>Sample theme text <c>Navbar and sidebar</c>.</summary>
        public const string NavbarAndSidebar = "Navbar and sidebar";

        /// <summary>Sample theme text for the Atlas description.</summary>
        public const string AtlasDescription = "A compact theme with navigation down the left and its own article cards.";

        /// <summary>Sample theme text for the Aurora description.</summary>
        public const string AuroraDescription = "An airy editorial theme with a top header and a sidebar on the right.";

        /// <summary>Sample theme text for the Bootstrap description.</summary>
        public const string BootstrapDescription = "A Bootstrap 5 theme: navbar, hero, card sidebar and the standard grid.";

        /// <summary>Sample theme text for the Harbour description.</summary>
        public const string HarbourDescription = "A calm navy theme that restyles the site's own layout. No code, just CSS.";
    }
}