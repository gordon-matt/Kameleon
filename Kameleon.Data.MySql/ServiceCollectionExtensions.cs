using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Kameleon.Data.MySql;

/// <summary>Registers the MySQL store for Kameleon's settings.</summary>
public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>Stores Kameleon's tenant and user theme settings in MySQL.</summary>
        /// <param name="connectionString">The MySQL connection string.</param>
        /// <param name="serverVersion">
        /// Optional MySQL or MariaDB version. Blank uses <c>Database__ServerVersion</c>, then the latest supported MySQL version.
        /// Use <c>mariadb</c> or a value such as <c>10.11.6-mariadb</c> for MariaDB.
        /// </param>
        /// <returns>The same service collection. An existing Kameleon context factory is replaced.</returns>
        /// <exception cref="ArgumentException"><paramref name="connectionString"/> is <see langword="null"/> or whitespace.</exception>
        public IServiceCollection AddKameleonMySql(string connectionString, string? serverVersion = null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
            MySqlServerVersions.ApplyConfigured(serverVersion);

            services.RemoveAll<IKameleonDbContextFactory>();
            services.AddSingleton<IKameleonDbContextFactory>(new KameleonDbContextFactory(connectionString, serverVersion));

            return services;
        }
    }
}