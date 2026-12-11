using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ZootopiaAio.Web.Contracts.Landing;
using ZootopiaAio.Web.Data;
using ZootopiaAio.Web.Services;

namespace ZootopiaAio.Web;

public static class DependencyInjection
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Registers the site content and options the components resolve. Razor component services
        /// are set up by the host.
        /// </summary>
        public void AddWebServices(IConfiguration configuration)
        {
            var inviteUrl = configuration.GetRequiredSection(EnvironmentVariables.InviteUrl).Value!;
            var serverId = configuration.GetRequiredSection(EnvironmentVariables.ServerId).Value!;
            var postgresConnection = configuration.GetRequiredSection(EnvironmentVariables.PostgresConnection).Value!;

            services.AddSingleton(new SiteOptions(inviteUrl, serverId));
            services.AddSingleton<SiteContentLoader>();
            services.AddDbContext<SiteContentDbContext>(options => options.UseSiteContentDatabase(postgresConnection));

            // Scoped, so a new request or circuit picks up an edited content file.
            services.AddScoped(provider => provider.GetRequiredService<SiteContentLoader>().Current);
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
    }

    extension(IEndpointRouteBuilder endpoints)
    {
        /// <summary>
        /// Maps the endpoint the WebAssembly client reads the site content from. The client cannot
        /// read the content file itself, and passing it through component parameters would serialize
        /// the whole site into the page.
        /// </summary>
        public IEndpointConventionBuilder MapWebEndpoints()
        {
            return endpoints.MapGet(ContentApi.ContentPath, (SiteContentLoader loader, HttpResponse response) =>
            {
                // Must be revalidated, otherwise an edited content file would not reach clients that
                // already have a copy.
                response.Headers.CacheControl = "no-cache";

                return TypedResults.Json(loader.Current, SiteContentJsonContext.Default.SiteContent);
            });
        }
    }
}