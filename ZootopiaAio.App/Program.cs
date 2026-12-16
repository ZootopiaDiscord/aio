using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Refit;
using ZootopiaAio.App;
using ZootopiaAio.App.Authentication;
using ZootopiaAio.App.Features.EditContent;
using ZootopiaAio.App.Features.History;
using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Contracts.History;
using ZootopiaAio.Web.Contracts.Images;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

var version = typeof(Program).Assembly.GetName().Version!;

builder.Services.AddScoped<SessionExpiry>();
builder.Services.AddScoped(sp => new HttpClient(
    new RedirectToLoginHandler(sp.GetRequiredService<NavigationManager>(), sp.GetRequiredService<SessionExpiry>()) { InnerHandler = new HttpClientHandler() })
{
    BaseAddress = new Uri(builder.HostEnvironment.BaseAddress)
});

// Source-generated metadata only: reflection-based JSON is not trim safe in WebAssembly.
// Web defaults (camelCase) are needed here too: the options, not the contexts' attributes, set the naming.
var refitSettings = new RefitSettings(new SystemTextJsonContentSerializer(new JsonSerializerOptions(JsonSerializerDefaults.Web)
{
    TypeInfoResolver = JsonTypeInfoResolver.Combine(
        BffJsonContext.Default,
        EditContentJsonContext.Default,
        HistoryJsonContext.Default,
        ImagesJsonContext.Default,
        ProblemDetailsJsonContext.Default)
}));

builder.Services.AddScoped(sp => RestService.ForGenerated<IBffApi>(sp.GetRequiredService<HttpClient>(), refitSettings));
builder.Services.AddScoped(sp => RestService.ForGenerated<IContentEditorApi>(sp.GetRequiredService<HttpClient>(), refitSettings));
builder.Services.AddScoped<ContentEditorClient>();
builder.Services.AddScoped(sp => RestService.ForGenerated<IHistoryApi>(sp.GetRequiredService<HttpClient>(), refitSettings));

builder.Services.AddAuthorizationCore(x => x.AddZootPolicies());
builder.Services.AddScoped<AuthenticationStateProvider, BffAuthenticationStateProvider>();

var app = builder.Build();

var logger = app.Services.GetRequiredService<ILoggerFactory>().CreateLogger("ZootopiaAio.App");
logger.LogInformation("Zootopia App, Version {v}", version.ToString(3));

await app.RunAsync();
