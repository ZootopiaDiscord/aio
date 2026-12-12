using Microsoft.EntityFrameworkCore;
using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Contracts.Landing;
using ZootopiaAio.Web.Data;
using ZootopiaAio.Web.Features.EditContent.SaveSection;
using MinorBotEntity = ZootopiaAio.Web.Data.Entities.MinorBot;

namespace ZootopiaAio.Web.Features.EditContent.Sections.MinorBots;

/// <summary>
/// Store the Minor bots section in <c>minor_bots</c>.
/// </summary>
public sealed class MinorBotsStore(SiteContentDbContext db) : ISectionStore<MinorBotsContent>
{
    public ContentSection Section => ContentSection.MinorBots;

    public int SchemaVersion => MinorBotsContent.SchemaVersion;

    public async Task<MinorBotsContent> ReadAsync(CancellationToken ct)
    {
        var items = await db.MinorBots.AsNoTracking()
            .OrderBy(b => b.Position)
            .Select(b => new MinorBot { Name = b.Name, ImageKey = b.ImageKey, Description = b.Description })
            .ToListAsync(ct);

        return new MinorBotsContent { Items = items };
    }

    public async Task ReplaceAsync(MinorBotsContent content, CancellationToken ct)
    {
        await db.MinorBots.ExecuteDeleteAsync(ct);

        db.MinorBots.AddRange(content.Items.Select((bot, position) => new MinorBotEntity
        {
            Position = position,
            Name = bot.Name,
            ImageKey = bot.ImageKey,
            Description = bot.Description
        }));
    }
}
