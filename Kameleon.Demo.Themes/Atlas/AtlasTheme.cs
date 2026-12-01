using Kameleon.Localization;

namespace Kameleon.Demo.Themes.Atlas;

/// <summary>A dashboard-style theme: navigation down the left, dense content, its own article cards.</summary>
public sealed class AtlasTheme : ITheme
{
    public ThemeDescriptor Descriptor { get; } = new()
    {
        Id = "atlas",
        Name = "Atlas",
        Version = "1.0.0",
        Description = KameleonStrings.Sample.AtlasDescription,
        Author = "Kameleon samples",
        PreviewImage = "atlas/preview.svg",
        Stylesheets = ["atlas/atlas.css"],
    };

    public IReadOnlyList<ThemeLayoutDescriptor> Layouts { get; } =
    [
        new("default", KameleonStrings.Sample.SideNavigation, typeof(AtlasLayout)),
    ];

    public IReadOnlyDictionary<string, Type> Views { get; } = new Dictionary<string, Type>
    {
        [DemoViews.Article] = typeof(AtlasArticle),
    };

    public IReadOnlyList<ThemeSettingDefinition> Settings { get; } =
    [
        new()
        {
            Key = "accent",
            Name = KameleonStrings.Sample.AccentColour,
            Kind = ThemeSettingKind.Color,
            DefaultValue = "#c2410c",
            CssVariable = "--atlas-accent",
        },
        new()
        {
            Key = "density",
            Name = KameleonStrings.Sample.Density,
            Kind = ThemeSettingKind.Choice,
            Choices = [KameleonStrings.Sample.Comfortable, KameleonStrings.Sample.Compact],
            DefaultValue = KameleonStrings.Sample.Comfortable,
        },
    ];
}