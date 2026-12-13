using Microsoft.EntityFrameworkCore;
using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Contracts.Landing;
using ZootopiaAio.Web.Data;
using ZootopiaAio.Web.Features.EditContent.SaveSection;
using ChannelEntity = ZootopiaAio.Web.Data.Entities.Channel;
using ChannelCategoryEntity = ZootopiaAio.Web.Data.Entities.ChannelCategory;

namespace ZootopiaAio.Web.Features.EditContent.Sections.Channels;

/// <summary>
/// Store the Channels section in <c>channel_categories</c> and their <c>channels</c>.
/// </summary>
public sealed class ChannelsStore(SiteContentDbContext db) : ISectionStore<ChannelsContent>
{
    public ContentSection Section => ContentSection.Channels;

    public int SchemaVersion => ChannelsContent.SchemaVersion;

    public async Task<ChannelsContent> ReadAsync(CancellationToken ct)
    {
        var categories = await db.ChannelCategories.AsNoTracking()
            .OrderBy(c => c.Position)
            .Select(c => new ChannelCategory
            {
                Name = c.Name,
                Audience = c.Audience,
                Channels = c.Channels
                    .OrderBy(ch => ch.Position)
                    .Select(ch => new Channel
                    {
                        Name = ch.Name,
                        Id = ch.DiscordId,
                        Description = ch.Description,
                        Audience = ch.Audience
                    })
                    .ToList()
            })
            .ToListAsync(ct);

        return new ChannelsContent { Categories = categories };
    }

    public async Task ReplaceAsync(ChannelsContent content, CancellationToken ct)
    {
        // Deleting a category also deletes its channels, through the foreign key's ON DELETE CASCADE.
        await db.ChannelCategories.ExecuteDeleteAsync(ct);

        db.ChannelCategories.AddRange(content.Categories.Select((category, position) => new ChannelCategoryEntity
        {
            Position = position,
            Name = category.Name,
            Audience = category.Audience,
            Channels =
            [
                .. category.Channels.Select((channel, channelPosition) => new ChannelEntity
                {
                    Position = channelPosition,
                    Name = channel.Name,
                    DiscordId = channel.Id,
                    Description = channel.Description,
                    Audience = channel.Audience
                })
            ]
        }));
    }
}
