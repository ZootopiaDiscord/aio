using System.Collections.ObjectModel;
using System.Data;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;
using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Contracts.Landing;
using ZootopiaAio.Web.Data;
using Bot = ZootopiaAio.Web.Contracts.EditContent.Bot;
using MinorBot = ZootopiaAio.Web.Contracts.EditContent.MinorBot;
using Moderator = ZootopiaAio.Web.Contracts.EditContent.Moderator;
using RuleKind = ZootopiaAio.Web.Data.Entities.RuleKind;

namespace ZootopiaAio.Web.Features.EditContent;

/// <summary>
/// Serve every section's content together with its current version, which the App's editors send back
/// when they save a section, and preview URLs for the sections' images.
/// </summary>
public sealed class GetEditableContentEndpoint(SiteContentDbContext db, SiteOptions options) : EndpointWithoutRequest<EditableContent>
{
    public override void Configure()
    {
        Get("/");
        Group<ModGroup>();
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.RepeatableRead, ct);

        var versions = await db.SectionVersions.AsNoTracking().ToDictionaryAsync(v => v.Section, v => v.Version, ct);

        var rules = await db.Rules.AsNoTracking().OrderBy(r => r.Position).ToListAsync(ct);

        var categories = await db.ChannelCategories.AsNoTracking()
            .Include(c => c.Channels.OrderBy(ch => ch.Position))
            .OrderBy(c => c.Position)
            .ToListAsync(ct);

        var roles = await db.Roles.AsNoTracking().OrderBy(r => r.Position).ToListAsync(ct);
        var bots = await db.Bots.AsNoTracking().OrderBy(b => b.Position).ToListAsync(ct);
        var minorBots = await db.MinorBots.AsNoTracking().OrderBy(b => b.Position).ToListAsync(ct);
        var moderators = await db.Moderators.AsNoTracking().OrderBy(m => m.Position).ToListAsync(ct);

        await transaction.CommitAsync(ct);

        var content = new EditableContent
        {
            Rules = Versioned(ContentSection.Rules, new RulesContent
            {
                Items = rules
                    .Where(r => r.Kind == RuleKind.General)
                    .Select(r => new RuleItem { Text = r.Text, SubItems = r.SubItems })
                    .ToList()
            }),
            OtherRules = Versioned(ContentSection.OtherRules, new OtherRulesContent
            {
                Items = rules
                    .Where(r => r.Kind == RuleKind.Other)
                    .Select(r => r.Text)
                    .ToList()
            }),
            ZpdRules = Versioned(ContentSection.ZpdRules, new ZpdRulesContent
            {
                Items = rules
                    .Where(r => r.Kind == RuleKind.Zpd)
                    .Select(r => new RuleItem { Text = r.Text, SubItems = r.SubItems })
                    .ToList()
            }),
            Channels = Versioned(ContentSection.Channels, new ChannelsContent
            {
                Categories = categories
                    .Select(c => new ChannelCategory
                    {
                        Name = c.Name,
                        Audience = c.Audience,
                        Channels = c.Channels
                            .Select(ch => new Channel
                            {
                                Name = ch.Name,
                                Id = ch.DiscordId,
                                Description = ch.Description,
                                Audience = ch.Audience
                            })
                            .ToList()
                    })
                    .ToList()
            }),
            Roles = Versioned(ContentSection.Roles, new RolesContent
            {
                Items = roles
                    .Select(r => new Role { Name = r.Name, Description = r.Description })
                    .ToList()
            }),
            Bots = Versioned(ContentSection.Bots, new BotsContent
            {
                Items = bots
                    .Select(b => new Bot
                    {
                        Name = b.Name,
                        OriginalName = b.OriginalName,
                        ImageKey = b.ImageKey,
                        Purposes = b.Purposes,
                        Description = b.Description
                    })
                    .ToList()
            }, UrlsOf(bots.Select(b => b.ImageKey))),
            MinorBots = Versioned(ContentSection.MinorBots, new MinorBotsContent
            {
                Items = minorBots
                    .Select(b => new MinorBot { Name = b.Name, ImageKey = b.ImageKey, Description = b.Description })
                    .ToList()
            }, UrlsOf(minorBots.Select(b => b.ImageKey))),
            Moderators = Versioned(ContentSection.Moderators, new ModeratorsContent
            {
                Items = moderators
                    .Select(m => new Moderator { Name = m.Name, DiscordId = m.DiscordId, AvatarKey = m.AvatarKey })
                    .ToList()
            }, UrlsOf(moderators.Select(m => m.AvatarKey)))
        };

        await Send.OkAsync(content, ct);

        // Every section has a version row from the first migration on, so the lookup cannot miss.
        VersionedContent<TContent> Versioned<TContent>(
            ContentSection section, TContent sectionContent, IReadOnlyDictionary<string, string>? imageUrls = null)
        {
            return new VersionedContent<TContent>
            {
                Version = versions[section],
                Content = sectionContent,
                ImageUrls = imageUrls ?? ReadOnlyDictionary<string, string>.Empty
            };
        }

        // Two entries may share an image, so each key is listed once.
        Dictionary<string, string> UrlsOf(IEnumerable<string?> keys)
        {
            return keys.OfType<string>().Distinct().ToDictionary(key => key, options.ImageUrl);
        }
    }
}
