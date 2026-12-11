using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ZootopiaAio.Web.Data;
using ZootopiaAio.Web.Features.Landing;

namespace ZootopiaAio.Web;

public static class DependencyInjection
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Register the site content, the database and the options the components resolve. Razor component
        /// services and FastEndpoints are set up by the host.
        /// </summary>
        public void AddWebServices(IConfiguration configuration)
        {
            var inviteUrl = configuration.GetRequiredSection(EnvironmentVariables.InviteUrl).Value!;
            var serverId = configuration.GetRequiredSection(EnvironmentVariables.ServerId).Value!;
            var postgresConnection = configuration.GetRequiredSection(EnvironmentVariables.PostgresConnection).Value!;

            services.AddSingleton(new SiteOptions(inviteUrl, serverId));
            services.AddSingleton<SiteContentCache>();
            services.AddDbContext<SiteContentDbContext>(options => options.UseSiteContentDatabase(postgresConnection));

            // Scoped, so a new request or circuit picks up content saved since the last one.
            services.AddScoped(provider => provider.GetRequiredService<SiteContentCache>().Current);
        }
    }

    extension(IHost host)
    {
        /// <summary>
        /// Bring the site content database up to the newest migration. Runs before the host starts serving,
        /// so no request sees an outdated schema.
        /// </summary>
        public async Task MigrateWebDatabaseAsync()
        {
            await using var scope = host.Services.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<SiteContentDbContext>();

            await db.Database.MigrateAsync();
        }

        /// <summary>
        /// Fill the site content cache. Runs before the host starts serving, so the first request already
        /// finds the content.
        /// </summary>
        public async Task LoadSiteContentAsync()
        {
            await using var scope = host.Services.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<SiteContentDbContext>();

            await host.Services.GetRequiredService<SiteContentCache>().RefreshAsync(db);
        }
    }
}
