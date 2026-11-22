namespace Kameleon.Components;

/// <summary>
/// An optional base class for theme layouts. It receives the current <see cref="ThemeContext"/> and re-renders
/// when a region gains or loses content, so a layout can drop an empty sidebar column with <see cref="HasRegion"/>.
/// </summary>
public abstract class ThemeLayoutBase : LayoutComponentBase, IDisposable
{
    private ThemeRegionRegistry? subscribed;

    /// <summary>Never null. Outside a themed layout it is an empty context with no theme.</summary>
    [CascadingParameter]
    public ThemeContext Theme { get; set; } = ThemeContext.None(string.Empty, null);

    [CascadingParameter]
    private ThemeRegionRegistry? Regions { get; set; }

    /// <summary>
    /// Subscribes here rather than in <c>OnInitialized</c>, so a derived layout that overrides that method
    /// without calling the base still re-renders.
    /// </summary>
    public override Task SetParametersAsync(ParameterView parameters)
    {
        parameters.SetParameterProperties(this);
        if (!ReferenceEquals(subscribed, Regions))
        {
            Unsubscribe();
            subscribed = Regions;
            if (subscribed is not null)
            {
                subscribed.PresenceChanged += OnPresenceChanged;
            }
        }

        return base.SetParametersAsync(ParameterView.Empty);
    }

    /// <summary>Stops listening for region changes and calls <see cref="Dispose(bool)"/>.</summary>
    public void Dispose()
    {
        Unsubscribe();
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>True when a page or the host supplies content for the region.</summary>
    protected bool HasRegion(string name) => Regions?.HasContent(name) == true;

    /// <inheritdoc cref="ThemeInfo.Asset"/>
    protected string Asset(string path) => Theme.Asset(path);

    /// <summary>The current value of a theme setting.</summary>
    /// <param name="key">The setting key. The lookup is case-sensitive.</param>
    /// <returns>The value, or <see langword="null"/> when the theme has no setting by that key.</returns>
    protected string? Setting(string key) => Theme.Setting(key);

    /// <summary>Called by <see cref="Dispose()"/>. A derived layout overrides it to release its own resources.</summary>
    /// <param name="disposing"><see langword="true"/>. This class has no finalizer.</param>
    protected virtual void Dispose(bool disposing)
    {
    }

    private void Unsubscribe()
    {
        if (subscribed is not null)
        {
            subscribed.PresenceChanged -= OnPresenceChanged;
            subscribed = null;
        }
    }

    private void OnPresenceChanged(string region) => _ = InvokeAsync(StateHasChanged);
}
