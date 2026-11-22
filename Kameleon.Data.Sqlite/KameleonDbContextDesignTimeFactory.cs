using Microsoft.EntityFrameworkCore.Design;

namespace Kameleon.Data.Sqlite;

/// <summary>Used by <c>dotnet ef</c>, so migrations can be generated without a host application.</summary>
public sealed class KameleonDbContextDesignTimeFactory : IDesignTimeDbContextFactory<KameleonDbContext>
{
    /// <summary>Creates a context for generating migrations.</summary>
    /// <param name="args">Ignored. Design-time uses a fixed local file.</param>
    /// <returns>A context for <c>Data Source=kameleon_design.db</c>.</returns>
    public KameleonDbContext CreateDbContext(string[] args) =>
        new(KameleonDbContextFactory.BuildOptions("Data Source=kameleon_design.db"));
}
