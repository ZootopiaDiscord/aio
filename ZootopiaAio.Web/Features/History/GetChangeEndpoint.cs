using FastEndpoints;
using Microsoft.EntityFrameworkCore;
using ZootopiaAio.Web.Contracts.History;
using ZootopiaAio.Web.Data;
using ZootopiaAio.Web.Features.EditContent;

namespace ZootopiaAio.Web.Features.History;

/// <summary>
/// Serve one audit entry with its content and the content before it, both read through <see cref="SnapshotReader" />.
/// </summary>
public sealed class GetChangeEndpoint(SiteContentDbContext db) : Endpoint<GetChangeRequest, ChangeDetail>
{
    public override void Configure()
    {
        Get(HistoryApi.ChangePath);
        Group<ModGroup>();
    }

    public override async Task HandleAsync(GetChangeRequest req, CancellationToken ct)
    {
        var entry = await db.ContentChanges.AsNoTracking().SingleOrDefaultAsync(c => c.Id == req.Id, ct);

        if (entry is null)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        // Entries of a section are written one at a time, so the next lower id is the state before this one.
        var previous = await db.ContentChanges.AsNoTracking()
            .Where(c => c.Section == entry.Section && c.Id < entry.Id)
            .OrderByDescending(c => c.Id)
            .FirstOrDefaultAsync(ct);

        var currentVersion = await db.SectionVersions
            .Where(v => v.Section == entry.Section)
            .Select(v => v.Version)
            .SingleAsync(ct);
        var isLatest = !await db.ContentChanges.AnyAsync(c => c.Section == entry.Section && c.Id > entry.Id, ct);

        await Send.OkAsync(new ChangeDetail
        {
            Change = new ChangeSummary
            {
                Id = entry.Id,
                Section = entry.Section,
                ChangedByName = entry.ChangedByName,
                ChangedAt = entry.ChangedAt,
                RestoredFromId = entry.RestoredFromId
            },
            Content = SnapshotReader.ReadJson(entry),
            PreviousContent = previous is null ? SnapshotReader.EmptyJson(entry.Section) : SnapshotReader.ReadJson(previous),
            CurrentVersion = currentVersion,
            IsLatest = isLatest
        }, ct);
    }
}
