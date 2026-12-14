using FastEndpoints;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Contracts.History;
using ZootopiaAio.Web.Data;
using ZootopiaAio.Web.Data.Entities;
using ZootopiaAio.Web.Features.EditContent;
using ZootopiaAio.Web.Features.EditContent.SaveSection;
using ZootopiaAio.Web.Features.EditContent.Sections.Bots;
using ZootopiaAio.Web.Features.EditContent.Sections.Channels;
using ZootopiaAio.Web.Features.EditContent.Sections.MinorBots;
using ZootopiaAio.Web.Features.EditContent.Sections.Moderators;
using ZootopiaAio.Web.Features.EditContent.Sections.OtherRules;
using ZootopiaAio.Web.Features.EditContent.Sections.Roles;
using ZootopiaAio.Web.Features.EditContent.Sections.Rules;
using ZootopiaAio.Web.Features.EditContent.Sections.ZpdRules;

namespace ZootopiaAio.Web.Features.History;

/// <summary>
/// Save an audit entry's content as a new change of its section, read through <see cref="SnapshotReader" />.
/// Answers 400 when the content breaks the section's current rules, and 409 when someone else saved the section
/// since the mod read it.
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
            ContentSection.Rules => RestoreAsync(entry, req.Version, new RulesContentValidator(), ct),
            ContentSection.OtherRules => RestoreAsync(entry, req.Version, new OtherRulesContentValidator(), ct),
            ContentSection.ZpdRules => RestoreAsync(entry, req.Version, new ZpdRulesContentValidator(), ct),
            ContentSection.Channels => RestoreAsync(entry, req.Version, new ChannelsContentValidator(), ct),
            ContentSection.Roles => RestoreAsync(entry, req.Version, new RolesContentValidator(), ct),
            ContentSection.Bots => RestoreAsync(entry, req.Version, new BotsContentValidator(), ct),
            ContentSection.MinorBots => RestoreAsync(entry, req.Version, new MinorBotsContentValidator(), ct),
            ContentSection.Moderators => RestoreAsync(entry, req.Version, new ModeratorsContentValidator(), ct),
            _ => throw new InvalidOperationException($"Audit entry {entry.Id} has the unknown section {entry.Section}.")
        });
    }

    // Rules may have tightened since the entry was saved, so its content is checked like a new save.
    private async Task RestoreAsync<TContent>(ContentChange entry, int version, IValidator<TContent> validator,
        CancellationToken ct)
    {
        var content = SnapshotReader.Read<TContent>(entry);
        var validation = await validator.ValidateAsync(content, ct);

        if (!validation.IsValid)
        {
            validation.Errors.ForEach(AddError);
            await Send.ErrorsAsync(cancellation: ct);
            return;
        }

        await SaveAsync(version, content, ct, entry.Id);
    }
}
