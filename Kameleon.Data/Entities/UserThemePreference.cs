namespace Kameleon.Data.Entities;

/// <summary>
/// A user's chosen theme in one tenant. Per tenant because each tenant offers different themes, so a person
/// who belongs to two sites can choose differently in each. No row means the user follows the tenant default.
/// </summary>
public class UserThemePreference : BaseEntity<int>
{
    /// <summary>The tenant key. Together with <see cref="UserId"/> it is unique.</summary>
    public string TenantId { get; set; } = string.Empty;

    /// <summary>The user id. Together with <see cref="TenantId"/> it is unique.</summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>The theme the user chose in this tenant.</summary>
    public string ThemeId { get; set; } = string.Empty;

    /// <summary>When the choice was last written, stored and read as UTC.</summary>
    public DateTime UpdatedAtUtc { get; set; }
}

/// <summary>Maps a user choice to <see cref="Constants.Tables.UserPreferences"/> with a unique tenant and user pair.</summary>
public sealed class UserThemePreferenceMap : IEntityTypeConfiguration<UserThemePreference>
{
    /// <summary>Maps the tenant and user as a unique pair and stores the update time as UTC.</summary>
    /// <param name="builder">The entity builder.</param>
    public void Configure(EntityTypeBuilder<UserThemePreference> builder)
    {
        builder.ToTable(Constants.Tables.UserPreferences);
        builder.HasKey(m => m.Id);

        builder.Property(m => m.TenantId).IsRequired().HasMaxLength(Constants.MaxLengths.TenantId).IsUnicode(false);
        builder.Property(m => m.UserId).IsRequired().HasMaxLength(Constants.MaxLengths.UserId).IsUnicode(true);
        builder.Property(m => m.ThemeId).IsRequired().HasMaxLength(Constants.MaxLengths.ThemeId).IsUnicode(false);
        builder.Property(m => m.UpdatedAtUtc).HasConversion(UtcDateTimeConverter.Instance);

        builder.HasIndex(m => new { m.TenantId, m.UserId }).IsUnique();
    }
}
