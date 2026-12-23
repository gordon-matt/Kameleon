namespace Kameleon.Data.MySql;

/// <summary>Creates MySQL contexts. The migration history table is unqualified.</summary>
public sealed class KameleonDbContextFactory(string connectionString, string? serverVersion = null) : IKameleonDbContextFactory
{
    private DbContextOptions<KameleonDbContext> Options => field ??= BuildOptions(connectionString, serverVersion);

    /// <summary>The provider name, <see cref="Constants.DatabaseProviders.MySql"/>.</summary>
    public string ProviderName => Constants.DatabaseProviders.MySql;

    /// <summary>A context for the connection string this factory was created with.</summary>
    /// <returns>A new context. The caller disposes it.</returns>
    public DbContext GetContext() => new KameleonDbContext(Options);

    /// <summary>A context for another connection string. This factory's own string is left unchanged.</summary>
    /// <param name="connectionString">The MySQL connection string.</param>
    /// <returns>A new context. The caller disposes it.</returns>
    public DbContext GetContext(string connectionString) => new KameleonDbContext(BuildOptions(connectionString, serverVersion));

    internal static DbContextOptions<KameleonDbContext> BuildOptions(string connectionString, string? serverVersion = null)
    {
        var optionsBuilder = new DbContextOptionsBuilder<KameleonDbContext>();

        optionsBuilder.UseMySql(connectionString, MySqlServerVersions.Resolve(serverVersion), mySql => mySql
            .MigrationsAssembly(typeof(KameleonDbContext).Assembly.GetName().Name)
            .MigrationsHistoryTable(Constants.MigrationsHistoryTable));

        return optionsBuilder.Options;
    }
}
