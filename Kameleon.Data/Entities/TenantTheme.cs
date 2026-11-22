namespace Kameleon.Data.Entities;

/// <summary>
/// One theme as seen by one tenant. Two people write to it: an application administrator grants the theme
/// (<see cref="IsGranted"/>), and the tenant's administrator enables and configures it. A tenant with no row
/// for a theme uses the application defaults.
/// </summary>
public class TenantTheme : BaseEntity<int>
{
    /// <summary>The tenant key. Together with <see cref="ThemeId"/> it is unique.</summary>
    public string TenantId { get; set; } = string.Empty;

    /// <summary>The theme id. Together with <see cref="TenantId"/> it is unique.</summary>
    public string ThemeId { get; set; } = string.Empty;

    /// <summary>Only read when the theme's availability is <see cref="ThemeAvailability.SelectedTenants"/>.</summary>
    public bool IsGranted { get; set; }

    /// <summary>Whether the tenant offers this theme. Users can only pick enabled themes.</summary>
    public bool IsEnabled { get; set; }

    /// <summary>The tenant's setting values as a JSON object of strings. Validated again whenever it is read.</summary>
    public string? Configuration { get; set; }

    /// <summary>When the row was last written, stored and read as UTC.</summary>
    public DateTime UpdatedAtUtc { get; set; }

    /// <summary>The user id written with the last change. <see langword="null"/> when nobody was signed in.</summary>
    public string? UpdatedBy { get; set; }
}

/// <summary>Maps a tenant theme to <see cref="Constants.Tables.TenantThemes"/> with a unique tenant and theme pair.</summary>
public sealed class TenantThemeMap : IEntityTypeConfiguration<TenantTheme>
{
    /// <summary>Maps the tenant and theme as a unique pair, indexes the theme id, and stores the update time as UTC.</summary>
    /// <param name="builder">The entity builder.</param>
    public void Configure(EntityTypeBuilder<TenantTheme> builder)
    {
        builder.ToTable(Constants.Tables.TenantThemes);
        builder.HasKey(m => m.Id);

        builder.Property(m => m.TenantId).IsRequired().HasMaxLength(Constants.MaxLengths.TenantId).IsUnicode(false);
        builder.Property(m => m.ThemeId).IsRequired().HasMaxLength(Constants.MaxLengths.ThemeId).IsUnicode(false);
        builder.Property(m => m.Configuration).IsUnicode(true);
        builder.Property(m => m.UpdatedAtUtc).HasConversion(UtcDateTimeConverter.Instance);
        builder.Property(m => m.UpdatedBy).HasMaxLength(Constants.MaxLengths.UserId).IsUnicode(true);

        builder.HasIndex(m => new { m.TenantId, m.ThemeId }).IsUnique();
        builder.HasIndex(m => m.ThemeId);
    }
}
