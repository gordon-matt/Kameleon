using System.Collections.ObjectModel;

namespace Kameleon.Settings;

/// <summary>
/// Checks setting values against their definitions. Applied when an administrator saves and again whenever saved
/// values are read, because a theme update can change a definition after values were stored.
/// </summary>
internal static partial class ThemeSettingValues
{
    public const int MaxUrlLength = 1024;

    /// <summary>
    /// Shipped packs for catalog validation, which runs while a theme file is read and has no request localizer.
    /// An administrator save passes the injected <see cref="IStringLocalizer"/> instead.
    /// </summary>
    private static readonly IStringLocalizer Packs = new LanguagePackLocalizer([]);

    public static bool IsValid(ThemeSettingDefinition definition, string value, out string? error) =>
        IsValid(definition, value, Packs, out error);

    public static bool IsValid(ThemeSettingDefinition definition, string value, IStringLocalizer text, out string? error)
    {
        string label = text[definition.Name];
        error = definition.Kind switch
        {
            ThemeSettingKind.Text when value.Length > definition.MaxLength =>
                text[KameleonStrings.Errors.MaxLength, label, definition.MaxLength],
            ThemeSettingKind.Text when value.Any(char.IsControl) =>
                text[KameleonStrings.Errors.NoControl, label],
            ThemeSettingKind.Color when !ColorPattern().IsMatch(value) =>
                text[KameleonStrings.Errors.Hex, label],
            ThemeSettingKind.Boolean when !bool.TryParse(value, out _) =>
                text[KameleonStrings.Errors.Bool, label],
            ThemeSettingKind.Choice when !definition.Choices.Contains(value, StringComparer.Ordinal) =>
                text[KameleonStrings.Errors.Choice, label, string.Join(", ", definition.Choices.Select(choice => text[choice].Value))],
            ThemeSettingKind.Url when !IsSafeUrl(value) =>
                text[KameleonStrings.Errors.Url, label],
            _ => null,
        };

        return error is null;
    }

    /// <summary>
    /// Validates values an administrator is saving and returns them in stored form. An empty value is dropped,
    /// so the setting goes back to its default.
    /// </summary>
    public static Result<IReadOnlyDictionary<string, string>> Normalize(
        IReadOnlyList<ThemeSettingDefinition> definitions,
        IReadOnlyDictionary<string, string?> values) =>
        Normalize(definitions, values, Packs);

    public static Result<IReadOnlyDictionary<string, string>> Normalize(
        IReadOnlyList<ThemeSettingDefinition> definitions,
        IReadOnlyDictionary<string, string?> values,
        IStringLocalizer text)
    {
        var byKey = definitions.ToDictionary(definition => definition.Key, StringComparer.Ordinal);
        var normalized = new Dictionary<string, string>(StringComparer.Ordinal);
        var errors = new List<ValidationError>();

        foreach (var (key, raw) in values)
        {
            if (!byKey.TryGetValue(key, out var definition))
            {
                errors.Add(new ValidationError(key, text[KameleonStrings.Errors.NoSetting]));
                continue;
            }

            string value = raw?.Trim() ?? string.Empty;
            if (value.Length == 0)
            {
                continue;
            }

            if (definition.Kind == ThemeSettingKind.Boolean)
            {
                value = value.ToLowerInvariant();
            }

            if (!IsValid(definition, value, text, out string? error))
            {
                errors.Add(new ValidationError(key, error!));
                continue;
            }

            normalized[key] = value;
        }

        return errors.Count > 0
            ? Result<IReadOnlyDictionary<string, string>>.Invalid(errors)
            : Result<IReadOnlyDictionary<string, string>>.Success(new ReadOnlyDictionary<string, string>(normalized));
    }

    /// <summary>The theme's defaults with valid saved values on top. Unknown keys and invalid values are dropped.</summary>
    public static IReadOnlyDictionary<string, string> Merge(
        IReadOnlyList<ThemeSettingDefinition> definitions,
        IReadOnlyDictionary<string, string>? saved)
    {
        if (definitions.Count == 0)
        {
            return ReadOnlyDictionary<string, string>.Empty;
        }

        var merged = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var definition in definitions)
        {
            if (saved is not null && saved.TryGetValue(definition.Key, out string? value) && IsValid(definition, value, out _))
            {
                merged[definition.Key] = value;
            }
            else if (definition.DefaultValue is not null)
            {
                merged[definition.Key] = definition.DefaultValue;
            }
        }

        return new ReadOnlyDictionary<string, string>(merged);
    }

    public static bool IsColor(string value) => ColorPattern().IsMatch(value);

    private static bool IsSafeUrl(string value) => value.Length <= MaxUrlLength && !value.Any(character => char.IsControl(character) || char.IsWhiteSpace(character)) && !value.Contains('\\') && (value.StartsWith('/')
            ? !value.StartsWith("//", StringComparison.Ordinal)
            : Uri.TryCreate(value, UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp));

    [GeneratedRegex("^#(?:[0-9a-fA-F]{3}|[0-9a-fA-F]{4}|[0-9a-fA-F]{6}|[0-9a-fA-F]{8})$", RegexOptions.CultureInvariant)]
    private static partial Regex ColorPattern();
}