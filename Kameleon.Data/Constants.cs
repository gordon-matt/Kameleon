namespace Kameleon;

/// <summary>Table names, column lengths, and provider keys shared by every database package.</summary>
public static class Constants
{
    /// <summary>
    /// Kameleon usually shares a database with the host, so it keeps its own migration history.
    /// With EF's default table, each side would think the other's migrations are missing.
    /// </summary>
    public const string MigrationsHistoryTable = "__KameleonMigrationsHistory";

    /// <summary>Database schema for providers that support one (SQL Server and PostgreSQL).</summary>
    public const string Schema = "kmln";

    /// <summary>
    /// Prepended to every table name on providers without schemas. In MySQL a schema is a database,
    /// and SQLite has none, so the tables stay unqualified and are prefixed instead.
    /// </summary>
    public const string TablePrefix = "Kameleon_";

    /// <summary>
    /// Unqualified table names. The schema or <see cref="TablePrefix"/> is applied by the context.
    /// </summary>
    public static class Tables
    {
        /// <summary>The catalog table. The value is <c>CatalogEntries</c>.</summary>
        public const string CatalogEntries = "CatalogEntries";

        /// <summary>The tenant default table. The value is <c>TenantSettings</c>.</summary>
        public const string TenantSettings = "TenantSettings";

        /// <summary>The per-tenant theme table. The value is <c>TenantThemes</c>.</summary>
        public const string TenantThemes = "TenantThemes";

        /// <summary>The user choice table. The value is <c>UserPreferences</c>.</summary>
        public const string UserPreferences = "UserPreferences";
    }

    /// <summary>Column lengths used by the entity maps.</summary>
    public static class MaxLengths
    {
        /// <summary>The longest layout id. The value is 64.</summary>
        public const int LayoutId = 64;

        /// <summary>Wide enough for a GUID or a host name, and short enough to lead every composite index.</summary>
        public const int TenantId = 64;

        /// <summary>The longest theme id. The value is 64, the same limit the catalog accepts.</summary>
        public const int ThemeId = 64;

        /// <summary>The longest user id stored on a row. The value is 128.</summary>
        public const int UserId = 128;
    }

    /// <summary>The values <see cref="Data.IKameleonDbContextFactory.ProviderName"/> returns.</summary>
    public static class DatabaseProviders
    {
        /// <summary>The MySQL provider name. The value is <c>MySql</c>.</summary>
        public const string MySql = "MySql";

        /// <summary>The PostgreSQL provider name. The value is <c>Npgsql</c>.</summary>
        public const string Npgsql = "Npgsql";

        /// <summary>The SQLite provider name. The value is <c>Sqlite</c>.</summary>
        public const string Sqlite = "Sqlite";

        /// <summary>The SQL Server provider name. The value is <c>SqlServer</c>.</summary>
        public const string SqlServer = "SqlServer";
    }
}
