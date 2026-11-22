namespace Kameleon.Data.MySql;

/// <summary>The MySQL context. Tables are prefixed with <c>Kameleon_</c> because a MySQL schema is a database.</summary>
public sealed class KameleonDbContext(DbContextOptions<KameleonDbContext> options) : KameleonDbContextBase(options)
{
    /// <inheritdoc/>
    protected override bool SupportsSchemas => false;
}
