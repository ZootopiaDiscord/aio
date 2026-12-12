using Microsoft.EntityFrameworkCore;
using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Contracts.Landing;
using ZootopiaAio.Web.Data;
using ZootopiaAio.Web.Data.Entities;
using ZootopiaAio.Web.Features.EditContent.SaveSection;

namespace ZootopiaAio.Web.Features.EditContent.Sections.Rules;

/// <summary>
/// Store the Rules section in the rows of <c>rules</c> with kind <see cref="RuleKind.General" />.
/// </summary>
public sealed class RulesStore(SiteContentDbContext db) : ISectionStore<RulesContent>
{
    public ContentSection Section => ContentSection.Rules;

    public int SchemaVersion => RulesContent.SchemaVersion;

    public async Task<RulesContent> ReadAsync(CancellationToken ct)
    {
        var items = await db.Rules.AsNoTracking()
            .Where(r => r.Kind == RuleKind.General)
            .OrderBy(r => r.Position)
            .Select(r => new RuleItem { Text = r.Text, SubItems = r.SubItems })
            .ToListAsync(ct);

        return new RulesContent { Items = items };
    }

    public async Task ReplaceAsync(RulesContent content, CancellationToken ct)
    {
        await db.Rules.Where(r => r.Kind == RuleKind.General).ExecuteDeleteAsync(ct);

        db.Rules.AddRange(content.Items.Select((item, position) => new Rule
        {
            Kind = RuleKind.General,
            Position = position,
            Text = item.Text,
            SubItems = [.. item.SubItems]
        }));
    }
}
