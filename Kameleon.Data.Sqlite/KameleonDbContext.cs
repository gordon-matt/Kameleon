namespace Kameleon.Data.Sqlite;

/// <summary>The SQLite context. Tables are prefixed with <c>Kameleon_</c> because SQLite has no schema.</summary>
public sealed class KameleonDbContext(DbContextOptions<KameleonDbContext> options) : KameleonDbContextBase(options)
{
    /// <inheritdoc/>
    protected override bool SupportsSchemas => false;
}
