using Microsoft.EntityFrameworkCore;

namespace ZootopiaAio.Web.Data;

internal static class DbContextOptionsBuilderExtensions
{
    extension(DbContextOptionsBuilder options)
    {
        /// <summary>
        /// Apply the provider settings shared by the running host and the dotnet-ef tool, so migrations are created
        /// against the same model the host uses.
        /// </summary>
        public void UseSiteContentDatabase(string connectionString)
        {
            options
                .UseNpgsql(connectionString, npgsql =>
                    // The naming convention does not rename the history table, so it is named here.
                    npgsql.MigrationsHistoryTable("__ef_migrations_history", SiteContentDbContext.Schema))
                .UseSnakeCaseNamingConvention();
        }
    }
}
