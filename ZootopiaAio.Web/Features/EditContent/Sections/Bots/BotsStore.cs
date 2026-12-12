using Microsoft.EntityFrameworkCore;
using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Contracts.Landing;
using ZootopiaAio.Web.Data;
using ZootopiaAio.Web.Features.EditContent.SaveSection;
using BotEntity = ZootopiaAio.Web.Data.Entities.Bot;

namespace ZootopiaAio.Web.Features.EditContent.Sections.Bots;

/// <summary>
/// Store the Bots section in <c>bots</c>.
/// </summary>
public sealed class BotsStore(SiteContentDbContext db) : ISectionStore<BotsContent>
{
    public ContentSection Section => ContentSection.Bots;

    public int SchemaVersion => BotsContent.SchemaVersion;

    public async Task<BotsContent> ReadAsync(CancellationToken ct)
    {
        var items = await db.Bots.AsNoTracking()
            .OrderBy(b => b.Position)
            .Select(b => new Bot
            {
                Name = b.Name,
                OriginalName = b.OriginalName,
                ImageKey = b.ImageKey,
                Purposes = b.Purposes,
                Description = b.Description
            })
            .ToListAsync(ct);

        return new BotsContent { Items = items };
    }

    public async Task ReplaceAsync(BotsContent content, CancellationToken ct)
    {
        await db.Bots.ExecuteDeleteAsync(ct);

        db.Bots.AddRange(content.Items.Select((bot, position) => new BotEntity
        {
            Position = position,
            Name = bot.Name,
            OriginalName = bot.OriginalName,
            ImageKey = bot.ImageKey,
            Purposes = [.. bot.Purposes],
            Description = bot.Description
        }));
    }
}
