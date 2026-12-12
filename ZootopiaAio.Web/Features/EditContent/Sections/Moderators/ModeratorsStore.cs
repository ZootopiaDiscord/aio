using Microsoft.EntityFrameworkCore;
using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Contracts.Landing;
using ZootopiaAio.Web.Data;
using ZootopiaAio.Web.Features.EditContent.SaveSection;
using ModeratorEntity = ZootopiaAio.Web.Data.Entities.Moderator;

namespace ZootopiaAio.Web.Features.EditContent.Sections.Moderators;

/// <summary>
/// Store the Moderators section in <c>moderators</c>.
/// </summary>
public sealed class ModeratorsStore(SiteContentDbContext db) : ISectionStore<ModeratorsContent>
{
    public ContentSection Section => ContentSection.Moderators;

    public int SchemaVersion => ModeratorsContent.SchemaVersion;

    public async Task<ModeratorsContent> ReadAsync(CancellationToken ct)
    {
        var items = await db.Moderators.AsNoTracking()
            .OrderBy(m => m.Position)
            .Select(m => new Moderator { Name = m.Name, DiscordId = m.DiscordId, AvatarKey = m.AvatarKey })
            .ToListAsync(ct);

        return new ModeratorsContent { Items = items };
    }

    public async Task ReplaceAsync(ModeratorsContent content, CancellationToken ct)
    {
        await db.Moderators.ExecuteDeleteAsync(ct);

        db.Moderators.AddRange(content.Items.Select((moderator, position) => new ModeratorEntity
        {
            Position = position,
            Name = moderator.Name,
            DiscordId = moderator.DiscordId,
            AvatarKey = moderator.AvatarKey
        }));
    }
}
