using Microsoft.EntityFrameworkCore;
using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Contracts.Landing;
using ZootopiaAio.Web.Data;
using ZootopiaAio.Web.Data.Entities;
using ZootopiaAio.Web.Features.EditContent.SaveSection;

namespace ZootopiaAio.Web.Features.EditContent.Sections.ZpdRules;

/// <summary>
/// Store the ZPD rules section in the rows of <c>rules</c> with kind <see cref="RuleKind.Zpd" />.
/// </summary>
public sealed class ZpdRulesStore(SiteContentDbContext db) : ISectionStore<ZpdRulesContent>
{
    public ContentSection Section => ContentSection.ZpdRules;

    public int SchemaVersion => ZpdRulesContent.SchemaVersion;

    public async Task<ZpdRulesContent> ReadAsync(CancellationToken ct)
    {
        var items = await db.Rules.AsNoTracking()
            .Where(r => r.Kind == RuleKind.Zpd)
            .OrderBy(r => r.Position)
            .Select(r => new RuleItem { Text = r.Text, SubItems = r.SubItems })
            .ToListAsync(ct);

        return new ZpdRulesContent { Items = items };
    }

    public async Task ReplaceAsync(ZpdRulesContent content, CancellationToken ct)
    {
        await db.Rules.Where(r => r.Kind == RuleKind.Zpd).ExecuteDeleteAsync(ct);

        db.Rules.AddRange(content.Items.Select((item, position) => new Rule
        {
            Kind = RuleKind.Zpd,
            Position = position,
            Text = item.Text,
            SubItems = [.. item.SubItems]
        }));
    }
}
