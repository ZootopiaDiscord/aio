using FastEndpoints;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Data;
using ZootopiaAio.Web.Features.EditContent.SaveSection;
using ZootopiaAio.Web.Features.EditContent.Sections.Bots;
using ZootopiaAio.Web.Features.EditContent.Sections.Channels;
using ZootopiaAio.Web.Features.EditContent.Sections.MinorBots;
using ZootopiaAio.Web.Features.EditContent.Sections.Moderators;
using ZootopiaAio.Web.Features.EditContent.Sections.OtherRules;
using ZootopiaAio.Web.Features.EditContent.Sections.Roles;
using ZootopiaAio.Web.Features.EditContent.Sections.Rules;
using ZootopiaAio.Web.Features.EditContent.Sections.ZpdRules;
using ZootopiaAio.Web.Features.Images;
using ZootopiaAio.Web.Features.Landing;

namespace ZootopiaAio.Web;

public static class DependencyInjection
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Register the site content, the database, the image storage and the options the components resolve. Razor component
        /// services and FastEndpoints are set up by the host.
        /// </summary>
        public void AddWebServices(IConfiguration configuration)
        {
            var inviteUrl = configuration.GetRequiredSection(EnvironmentVariables.InviteUrl).Value!;
            var serverId = configuration.GetRequiredSection(EnvironmentVariables.ServerId).Value!;
            var postgresConnection = configuration.GetRequiredSection(EnvironmentVariables.PostgresConnection).Value!;
            var s3Endpoint = configuration.GetRequiredSection(EnvironmentVariables.S3Endpoint).Value!;
            var s3Bucket = configuration.GetRequiredSection(EnvironmentVariables.S3Bucket).Value!;
            var s3KeyId = configuration.GetRequiredSection(EnvironmentVariables.S3KeyId).Value!;
            var s3ApplicationKey = configuration.GetRequiredSection(EnvironmentVariables.S3ApplicationKey).Value!;
            var imagesBaseUrl = configuration.GetRequiredSection(EnvironmentVariables.ImagesBaseUrl).Value!.TrimEnd('/');

            services.AddSingleton(new SiteOptions(inviteUrl, serverId, imagesBaseUrl));
            services.AddSingleton<SiteContentCache>();
            services.AddDbContext<SiteContentDbContext>(options => options.UseSiteContentDatabase(postgresConnection));
            services.AddSingleton(B2Storage.Create(s3Endpoint, s3Bucket, s3KeyId, s3ApplicationKey));

            services.AddScoped<ISectionStore<RulesContent>, RulesStore>();
            services.AddScoped<ISectionStore<OtherRulesContent>, OtherRulesStore>();
            services.AddScoped<ISectionStore<ZpdRulesContent>, ZpdRulesStore>();
            services.AddScoped<ISectionStore<ChannelsContent>, ChannelsStore>();
            services.AddScoped<ISectionStore<RolesContent>, RolesStore>();
            services.AddScoped<ISectionStore<BotsContent>, BotsStore>();
            services.AddScoped<ISectionStore<MinorBotsContent>, MinorBotsStore>();
            services.AddScoped<ISectionStore<ModeratorsContent>, ModeratorsStore>();

            // Scoped, so a new request or circuit picks up content saved since the last one.
            services.AddScoped(provider => provider.GetRequiredService<SiteContentCache>().Current);
        }
    }

    extension(IHost host)
    {
        /// <summary>
        /// Register the command handlers FastEndpoints cannot find on its own, because they are generic.
        /// </summary>
        public void RegisterWebCommands()
        {
            host.Services.RegisterGenericCommand(typeof(SaveSectionCommand<>), typeof(SaveSectionHandler<>));
        }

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
