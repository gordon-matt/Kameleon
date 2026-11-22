namespace Kameleon.Data.Npgsql;

/// <summary>The PostgreSQL context. Tables live in the <c>kmln</c> schema.</summary>
public sealed class KameleonDbContext(DbContextOptions<KameleonDbContext> options) : KameleonDbContextBase(options);
