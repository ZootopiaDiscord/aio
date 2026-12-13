using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;
using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Data;
using ZootopiaAio.Web.Data.Entities;

namespace ZootopiaAio.Web.Features.EditContent.SaveSection;

/// <summary>
/// Save one section: check its version, replace its content, write the audit entry and refresh the landing page.
/// Every save of every section runs through here, so none can skip the version check or the audit entry.
/// </summary>
public sealed class SaveSectionHandler<TContent>(SiteContentDbContext db, ISectionStore<TContent> store)
    : ICommandHandler<SaveSectionCommand<TContent>, SaveSectionResult>
{
    private static readonly JsonTypeInfo<TContent> ContentJson =
        (JsonTypeInfo<TContent>)EditContentJsonContext.Default.GetTypeInfo(typeof(TContent))!;

    public async Task<SaveSectionResult> ExecuteAsync(SaveSectionCommand<TContent> command, CancellationToken ct)
    {
        var section = store.Section;

        await using var transaction = await db.Database.BeginTransactionAsync(ct);

        // Checks and increments the version in one statement, which also locks the row until the transaction ends.
        // A concurrent save of the same section waits for that lock, then no longer matches the version. Reading the
        // version first would let both saves pass the check.
        var updated = await db.SectionVersions
            .Where(v => v.Section == section && v.Version == command.Version)
            .ExecuteUpdateAsync(setters => setters.SetProperty(v => v.Version, v => v.Version + 1), ct);

        if (updated == 0)
        {
            await transaction.RollbackAsync(ct);
            return new Conflict();
        }

        // The version row is locked, so no other save can change the content between this read and the commit.
        var storedJson = JsonSerializer.Serialize(await store.ReadAsync(ct), ContentJson);
        var newJson = JsonSerializer.Serialize(command.Content, ContentJson);

        if (newJson == storedJson)
        {
            await transaction.RollbackAsync(ct);
            return new Unchanged(command.Version);
        }

        await store.ReplaceAsync(command.Content, ct);

        var change = new ContentChange
        {
            Section = section,
            ChangedBySub = command.ChangedBy.Sub,
            ChangedByName = command.ChangedBy.Name,
            ChangedAt = DateTimeOffset.UtcNow,
            Content = newJson,
            SchemaVersion = store.SchemaVersion,
            RestoredFromId = command.RestoredFromId
        };
        db.ContentChanges.Add(change);

        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);

        // Not cancelled with the request: the change is committed, so the landing page must show it.
        await new SiteContentChanged().PublishAsync(Mode.WaitForAll, CancellationToken.None);

        return new Saved(command.Version + 1, change.Id);
    }
}
