using Microsoft.EntityFrameworkCore.Design;

namespace Kameleon.Data.Sql;

/// <summary>Used by <c>dotnet ef</c>, so migrations can be generated without a host application.</summary>
public sealed class KameleonDbContextDesignTimeFactory : IDesignTimeDbContextFactory<KameleonDbContext>
{
    /// <summary>Creates a context for generating migrations.</summary>
    /// <param name="args">Ignored. Design-time uses a fixed LocalDB connection.</param>
    /// <returns>A context for LocalDB database <c>Kameleon_Design</c>.</returns>
    public KameleonDbContext CreateDbContext(string[] args) =>
        new(KameleonDbContextFactory.BuildOptions(
            "Server=(localdb)\\MSSQLLocalDB;Database=Kameleon_Design;Trusted_Connection=True;TrustServerCertificate=True"));
}
