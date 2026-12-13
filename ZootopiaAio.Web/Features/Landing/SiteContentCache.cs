using Microsoft.EntityFrameworkCore;
using ZootopiaAio.Web.Contracts.Landing;
using ZootopiaAio.Web.Data;
using RuleKind = ZootopiaAio.Web.Data.Entities.RuleKind;

namespace ZootopiaAio.Web.Features.Landing;

/// <summary>
/// Hold the landing page content in memory, so rendering the page never waits on the database. Filled at
/// startup and replaced as a whole after every change, so readers always see one consistent snapshot.
/// </summary>
public sealed class SiteContentCache(SiteOptions options)
{
    // Refreshes run one at a time, so a slow refresh cannot overwrite the result of a later one.
    private readonly SemaphoreSlim _refreshGate = new(1, 1);

    private SiteContent? _current;

    /// <summary>
    /// The content as of the last refresh.
    /// </summary>
    /// <exception cref="InvalidOperationException">The content has not been loaded yet.</exception>
    public SiteContent Current =>
        _current ?? throw new InvalidOperationException("The site content has not been loaded yet.");

    /// <summary>
    /// Read the content from the database and replace the cached snapshot with it.
    /// </summary>
    public async Task RefreshAsync(SiteContentDbContext db, CancellationToken ct = default)
    {
        await _refreshGate.WaitAsync(ct);

        try
        {
            _current = await LoadAsync(db, options, ct);
        }
        finally
        {
            _refreshGate.Release();
        }
    }

    private static async Task<SiteContent> LoadAsync(SiteContentDbContext db, SiteOptions options, CancellationToken ct)
    {
        var rules = await db.Rules.AsNoTracking().OrderBy(r => r.Position).ToListAsync(ct);

        var categories = await db.ChannelCategories.AsNoTracking()
            .Include(c => c.Channels.OrderBy(ch => ch.Position))
            .OrderBy(c => c.Position)
            .ToListAsync(ct);

        var roles = await db.Roles.AsNoTracking().OrderBy(r => r.Position).ToListAsync(ct);
        var bots = await db.Bots.AsNoTracking().OrderBy(b => b.Position).ToListAsync(ct);
        var minorBots = await db.MinorBots.AsNoTracking().OrderBy(b => b.Position).ToListAsync(ct);
        var moderators = await db.Moderators.AsNoTracking().OrderBy(m => m.Position).ToListAsync(ct);

        // Every content change writes an audit entry, so the newest one is the last revision.
        var lastChangedAt = await db.ContentChanges.MaxAsync(c => (DateTimeOffset?)c.ChangedAt, ct);

        return new SiteContent
        {
            LastRevision = lastChangedAt is { } changedAt ? DateOnly.FromDateTime(changedAt.UtcDateTime) : null,
            Rules = rules
                .Where(r => r.Kind == RuleKind.General)
                .Select(r => new RuleItem { Text = r.Text, SubItems = r.SubItems })
                .ToList(),
            OtherRules = rules
                .Where(r => r.Kind == RuleKind.Other)
                .Select(r => r.Text)
                .ToList(),
            ZpdRules = rules
                .Where(r => r.Kind == RuleKind.Zpd)
                .Select(r => new RuleItem { Text = r.Text, SubItems = r.SubItems })
                .ToList(),
            ChannelCategories = categories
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
                .ToList(),
            Roles = roles
                .Select(r => new Role { Name = r.Name, Description = r.Description })
                .ToList(),
            Bots = bots
                .Select(b => new Bot
                {
                    Name = b.Name,
                    OriginalName = b.OriginalName,
                    ImageUrl = UrlOf(b.ImageKey),
                    Purposes = b.Purposes,
                    Description = b.Description
                })
                .ToList(),
            MinorBots = minorBots
                .Select(b => new MinorBot { Name = b.Name, ImageUrl = UrlOf(b.ImageKey), Description = b.Description })
                .ToList(),
            Moderators = moderators
                .Select(m => new Moderator { Name = m.Name, DiscordId = m.DiscordId, AvatarUrl = UrlOf(m.AvatarKey) })
                .ToList()
        };

        string? UrlOf(string? key)
        {
            return key is null ? null : options.ImageUrl(key);
        }
    }
}
