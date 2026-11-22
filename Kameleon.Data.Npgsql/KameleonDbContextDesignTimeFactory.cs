using Microsoft.EntityFrameworkCore.Design;

namespace Kameleon.Data.Npgsql;

/// <summary>Used by <c>dotnet ef</c>, so migrations can be generated without a host application.</summary>
public sealed class KameleonDbContextDesignTimeFactory : IDesignTimeDbContextFactory<KameleonDbContext>
{
    /// <summary>Creates a context for generating migrations.</summary>
    /// <param name="args">Ignored. Design-time uses a fixed local connection.</param>
    /// <returns>A context for database <c>kameleon_design</c> on localhost, as user <c>postgres</c>.</returns>
    public KameleonDbContext CreateDbContext(string[] args) =>
        new(KameleonDbContextFactory.BuildOptions(
            "Host=localhost;Database=kameleon_design;Username=postgres;Password=postgres"));
}
