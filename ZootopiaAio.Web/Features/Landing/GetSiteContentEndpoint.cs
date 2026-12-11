using FastEndpoints;
using ZootopiaAio.Web.Contracts.Landing;

namespace ZootopiaAio.Web.Features.Landing;

/// <summary>
/// Serve the landing page content to the WebAssembly client. Passing it through component parameters
/// instead would serialize the whole site into the page.
/// </summary>
public sealed class GetSiteContentEndpoint(SiteContentCache cache) : EndpointWithoutRequest<SiteContent>
{
    public override void Configure()
    {
        Get(ContentApi.ContentPath);
        AllowAnonymous();
        SerializerContext(SiteContentJsonContext.Default);
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        // Must be revalidated, otherwise saved changes would not reach clients that already have a copy.
        HttpContext.Response.Headers.CacheControl = "no-cache";

        await Send.OkAsync(cache.Current, ct);
    }
}
