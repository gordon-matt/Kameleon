namespace Kameleon.Data.Sql;

/// <summary>The SQL Server context. Tables live in the <c>kmln</c> schema.</summary>
public sealed class KameleonDbContext(DbContextOptions<KameleonDbContext> options) : KameleonDbContextBase(options);
