using FastEndpoints;
using Microsoft.EntityFrameworkCore;
using ZootopiaAio.Web.Contracts.History;
using ZootopiaAio.Web.Data;
using ZootopiaAio.Web.Features.EditContent;

namespace ZootopiaAio.Web.Features.History;

/// <summary>
/// Serve one page of the audit log, newest first, optionally for one section only.
/// </summary>
public sealed class ListChangesEndpoint(SiteContentDbContext db) : Endpoint<ListChangesRequest, ChangesPage>
{
    public override void Configure()
    {
        Get(HistoryApi.ChangesPath);
        Group<ModGroup>();
    }

    public override async Task HandleAsync(ListChangesRequest req, CancellationToken ct)
    {
        var changes = db.ContentChanges.AsNoTracking();

        if (req.Section is { } section)
        {
            changes = changes.Where(c => c.Section == section);
        }

        var totalCount = await changes.CountAsync(ct);

        // Projected, so the content column is never loaded for the list.
        var items = await changes
            .OrderByDescending(c => c.Id)
            .Skip((req.Page - 1) * HistoryApi.PageSize)
            .Take(HistoryApi.PageSize)
            .Select(c => new ChangeSummary
            {
                Id = c.Id,
                Section = c.Section,
                ChangedByName = c.ChangedByName,
                ChangedAt = c.ChangedAt,
                RestoredFromId = c.RestoredFromId
            })
            .ToListAsync(ct);

        await Send.OkAsync(new ChangesPage { Items = items, TotalCount = totalCount }, ct);
    }
}
