using Kameleon.Localization;

namespace Kameleon.Demo.Themes.Aurora;

/// <summary>A light editorial theme: a header across the top, a sidebar on the right.</summary>
public sealed class AuroraTheme : ITheme
{
    public ThemeDescriptor Descriptor { get; } = new()
    {
        Id = "aurora",
        Name = "Aurora",
        Version = "1.0.0",
        Description = KameleonStrings.Sample.AuroraDescription,
        Author = "Kameleon samples",
        PreviewImage = "aurora/preview.svg",
        Stylesheets = ["aurora/aurora.css"],
        DefaultLayoutId = "default",
    };

    public IReadOnlyList<ThemeLayoutDescriptor> Layouts { get; } =
    [
        new("default", KameleonStrings.Sample.WithSidebar, typeof(AuroraLayout)) { Description = "Content with the sidebar on the right." },
        new("full-width", KameleonStrings.Sample.FullWidth, typeof(AuroraFullWidthLayout)) { Description = "Content across the whole page, no sidebar." },
    ];

    public IReadOnlyList<ThemeSettingDefinition> Settings { get; } =
    [
        new()
        {
            Key = "accent",
            Name = KameleonStrings.Sample.AccentColour,
            Kind = ThemeSettingKind.Color,
            DefaultValue = "#0f766e",
            CssVariable = "--aurora-accent",
        },
        new()
        {
            Key = "tagline",
            Name = KameleonStrings.Sample.Tagline,
            DefaultValue = "Notes from the studio",
            Description = KameleonStrings.Sample.TaglineHelp,
            MaxLength = 80,
        },
        new()
        {
            Key = "rounded",
            Name = KameleonStrings.Sample.RoundedCorners,
            Kind = ThemeSettingKind.Boolean,
            DefaultValue = "true",
        },
    ];
}