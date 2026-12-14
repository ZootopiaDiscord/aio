using System.Security.Claims;
using System.Text.Encodings.Web;
using FastEndpoints;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Testcontainers.PostgreSql;
using ZootopiaAio.Web.Features.EditContent;

namespace ZootopiaAio.Web.Tests.EditContent;

/// <summary>
/// The FastEndpoints pipeline of <c>ZootopiaAio.Web</c> against a real Postgres in a container, with every request
/// signed in as a mod. Leaves out the rest of the host, which needs Keycloak, Valkey and Discord.
/// </summary>
public sealed class WebHostFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:18").Build();

    private WebApplication? _app;

    public HttpClient Client { get; private set; } = null!;

    /// <summary>The host's services, for tests that must write to the database directly.</summary>
    public IServiceProvider Services => _app?.Services ?? throw new InvalidOperationException("The host has not started.");

    public async ValueTask InitializeAsync()
    {
        await _postgres.StartAsync();

        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { ContentRootPath = AppContext.BaseDirectory });
        builder.WebHost.UseTestServer();

        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["INVITE_URL"] = "https://discord.gg/test",
            ["DISCORD_SERVER_ID"] = "1",
            ["POSTGRES_CONNECTION"] = _postgres.GetConnectionString(),

            // Never reached: no test uploads an image.
            ["S3_ENDPOINT"] = "https://s3.invalid",
            ["S3_BUCKET"] = "test",
            ["S3_KEY_ID"] = "test",
            ["S3_APPLICATION_KEY"] = "test",
            ["IMAGES_BASE_URL"] = "https://images.invalid"
        });

        builder.Services.AddWebServices(builder.Configuration);
        builder.Services.AddAuthentication(ModAuthenticationHandler.SchemeName)
            .AddScheme<AuthenticationSchemeOptions, ModAuthenticationHandler>(ModAuthenticationHandler.SchemeName, null);
        builder.Services.AddAuthorization(options =>
            options.AddPolicy(ModGroup.Policy, policy => policy.RequireAuthenticatedUser()));
        builder.Services.AddFastEndpoints(options =>
        {
            options.DisableAutoDiscovery = true;
            options.Assemblies = [typeof(ModGroup).Assembly];
        });

        _app = builder.Build();
        _app.RegisterWebCommands();

        await _app.MigrateWebDatabaseAsync();
        await _app.LoadSiteContentAsync();

        _app.UseAuthentication();
        _app.UseAuthorization();
        _app.UseFastEndpoints(config => config.Errors.UseProblemDetails());

        await _app.StartAsync();
        Client = _app.GetTestClient();
    }

    public async ValueTask DisposeAsync()
    {
        if (_app is not null)
        {
            await _app.DisposeAsync();
        }

        await _postgres.DisposeAsync();
    }

    /// <summary>Sign in every request as the same mod.</summary>
    private sealed class ModAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder) : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
    {
        public const string SchemeName = "Test";

        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            var identity = new ClaimsIdentity(
                [new Claim("sub", "test-mod"), new Claim(ClaimTypes.Name, "Test Mod")], SchemeName);
            var ticket = new AuthenticationTicket(new ClaimsPrincipal(identity), SchemeName);

            return Task.FromResult(AuthenticateResult.Success(ticket));
        }
    }
}
