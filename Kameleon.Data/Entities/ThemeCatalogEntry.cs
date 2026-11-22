namespace Kameleon.Data.Entities;

/// <summary>
/// Application-wide decisions about one installed theme. A theme with no row is enabled and has the
/// configured default availability.
/// </summary>
public class ThemeCatalogEntry : BaseEntity<int>
{
    /// <summary>The theme id. One row per id.</summary>
    public string ThemeId { get; set; } = string.Empty;

    /// <summary>False takes the theme away from every tenant without uninstalling it.</summary>
    public bool IsEnabled { get; set; } = true;

    /// <summary>Which tenants may use the theme. A new row stores the enum default, which is every tenant.</summary>
    public ThemeAvailability Availability { get; set; }

    /// <summary>When the row was last written, stored and read as UTC.</summary>
    public DateTime UpdatedAtUtc { get; set; }

    /// <summary>The user id written with the last change. <see langword="null"/> when nobody was signed in.</summary>
    public string? UpdatedBy { get; set; }
}

/// <summary>Maps a catalog entry to <see cref="Constants.Tables.CatalogEntries"/> with a unique theme id.</summary>
public sealed class ThemeCatalogEntryMap : IEntityTypeConfiguration<ThemeCatalogEntry>
{
    /// <summary>Maps the theme id as a unique non-Unicode key and stores the update time as UTC.</summary>
    /// <param name="builder">The entity builder.</param>
    public void Configure(EntityTypeBuilder<ThemeCatalogEntry> builder)
    {
        builder.ToTable(Constants.Tables.CatalogEntries);
        builder.HasKey(m => m.Id);

        builder.Property(m => m.ThemeId).IsRequired().HasMaxLength(Constants.MaxLengths.ThemeId).IsUnicode(false);
        builder.Property(m => m.UpdatedAtUtc).HasConversion(UtcDateTimeConverter.Instance);
        builder.Property(m => m.UpdatedBy).HasMaxLength(Constants.MaxLengths.UserId).IsUnicode(true);

        builder.HasIndex(m => m.ThemeId).IsUnique();
    }
}
