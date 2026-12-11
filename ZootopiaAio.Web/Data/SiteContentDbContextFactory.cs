using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ZootopiaAio.Web.Data;

/// <summary>
/// Lets the dotnet-ef tool create the context without starting the host, which needs the bot token and the
/// Keycloak settings. Creating a migration does not connect to the database, so the connection string is a
/// placeholder.
/// </summary>
internal sealed class SiteContentDbContextFactory : IDesignTimeDbContextFactory<SiteContentDbContext>
{
    public SiteContentDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<SiteContentDbContext>();
        options.UseSiteContentDatabase("Host=localhost");

        return new SiteContentDbContext(options.Options);
    }
}
