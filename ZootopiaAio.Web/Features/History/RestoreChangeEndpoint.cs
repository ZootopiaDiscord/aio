using Microsoft.EntityFrameworkCore;
using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Contracts.History;
using ZootopiaAio.Web.Data;
using ZootopiaAio.Web.Data.Entities;
using ZootopiaAio.Web.Features.EditContent;
using ZootopiaAio.Web.Features.EditContent.SaveSection;

namespace ZootopiaAio.Web.Features.History;

/// <summary>
/// Save an audit entry's content as a new change of its section, read through <see cref="SnapshotReader" />.
/// Answers 409 when someone else saved the section since the mod read it.
/// </summary>
public sealed class RestoreChangeEndpoint(SiteContentDbContext db) : SaveSectionEndpoint<RestoreChangeRequest>
{
    public override void Configure()
    {
        Post(HistoryApi.RestorePath);
        Group<ModGroup>();
    }

    public override async Task HandleAsync(RestoreChangeRequest req, CancellationToken ct)
    {
        var id = Route<long>("id");
        var entry = await db.ContentChanges.AsNoTracking().SingleOrDefaultAsync(c => c.Id == id, ct);

        if (entry is null)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        await (entry.Section switch
        {
            ContentSection.Rules => RestoreAsync<RulesContent>(entry, req.Version, ct),
            ContentSection.OtherRules => RestoreAsync<OtherRulesContent>(entry, req.Version, ct),
            ContentSection.ZpdRules => RestoreAsync<ZpdRulesContent>(entry, req.Version, ct),
            ContentSection.Channels => RestoreAsync<ChannelsContent>(entry, req.Version, ct),
            ContentSection.Roles => RestoreAsync<RolesContent>(entry, req.Version, ct),
            ContentSection.Bots => RestoreAsync<BotsContent>(entry, req.Version, ct),
            ContentSection.MinorBots => RestoreAsync<MinorBotsContent>(entry, req.Version, ct),
            ContentSection.Moderators => RestoreAsync<ModeratorsContent>(entry, req.Version, ct),
            _ => throw new InvalidOperationException($"Audit entry {entry.Id} has the unknown section {entry.Section}.")
        });
    }

    private Task RestoreAsync<TContent>(ContentChange entry, int version, CancellationToken ct)
    {
        return SaveAsync(version, SnapshotReader.Read<TContent>(entry), ct, entry.Id);
    }
}
