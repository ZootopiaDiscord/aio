using FastEndpoints;
using Microsoft.Extensions.DependencyInjection;
using ZootopiaAio.Web.Data;
using ZootopiaAio.Web.Features.EditContent.SaveSection;

namespace ZootopiaAio.Web.Features.Landing;

/// <summary>
/// Reload the landing page content after a save, so the next visitor already sees the change.
/// </summary>
public sealed class RefreshCacheHandler(SiteContentCache cache, IServiceScopeFactory scopeFactory)
    : IEventHandler<SiteContentChanged>
{
    public async Task HandleAsync(SiteContentChanged eventModel, CancellationToken ct)
    {
        // Event handlers are singletons, so the scoped context comes from a scope of their own.
        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SiteContentDbContext>();

        await cache.RefreshAsync(db, ct);
    }
}
