using System.Text;

namespace Kameleon.Resolution;

/// <summary>Turns a theme's colour settings into a stylesheet.</summary>
public static class ThemeStyles
{
    /// <summary>
    /// The CSS custom properties a theme's colour settings declare, as one <c>:root</c> rule, or null when there
    /// are none. Only colour values are emitted, and each is checked again here, because the result is written
    /// into a style element without encoding.
    /// </summary>
    /// <param name="context">The resolved theme. A context with no theme returns <see langword="null"/>.</param>
    /// <returns>The rule, or <see langword="null"/> when no colour setting has a custom property and a valid colour.</returns>
    public static string? BuildRootVariables(ThemeContext context)
    {
        if (context.Theme is null)
        {
            return null;
        }

        var css = new StringBuilder();
        foreach (var definition in context.Theme.Settings)
        {
            if (definition is { Kind: ThemeSettingKind.Color, CssVariable: { } variable }
                && context.Settings.TryGetValue(definition.Key, out string? value)
                && ThemeSettingValues.IsColor(value))
            {
                css.Append(variable).Append(':').Append(value).Append(';');
            }
        }

        return css.Length == 0 ? null : $":root{{{css}}}";
    }
}
