using FastEndpoints;
using ZootopiaAio;
using ZootopiaAio.Bot;
using ZootopiaAio.Components;
using ZootopiaAio.Web;
using ZootopiaAio.Web.Components;

var builder = WebApplication.CreateBuilder(args);

var version = typeof(Program).Assembly.GetName().Version!;
builder.Services.AddSingleton(version);

builder.Services.AddAuthenticationServices(builder.Configuration);

builder.Services.AddBotServices(builder.Configuration);

builder.Services.AddWebServices(builder.Configuration);
builder.Services.AddFastEndpoints(options =>
{
    options.DisableAutoDiscovery = true;
    options.Assemblies = [typeof(Routes).Assembly];
});
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();

var app = builder.Build();

app.RegisterWebCommands();

await app.MigrateWebDatabaseAsync();
await app.LoadSiteContentAsync();

app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapAuthenticationEndpoints();
app.UseFastEndpoints(config => config.Errors.UseProblemDetails());
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(Routes).Assembly);

app.Logger.LogInformation("Zootopia AIO, Version {v}", version.ToString(3));

await app.RunAsync();
