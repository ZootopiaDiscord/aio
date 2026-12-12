using Microsoft.EntityFrameworkCore;
using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Data;
using ZootopiaAio.Web.Data.Entities;
using ZootopiaAio.Web.Features.EditContent.SaveSection;

namespace ZootopiaAio.Web.Features.EditContent.Sections.OtherRules;

/// <summary>
/// Store the Other rules section in the rows of <c>rules</c> with kind <see cref="RuleKind.Other" />. Other rules
/// have no sub-items.
/// </summary>
public sealed class OtherRulesStore(SiteContentDbContext db) : ISectionStore<OtherRulesContent>
{
    public ContentSection Section => ContentSection.OtherRules;

    public int SchemaVersion => OtherRulesContent.SchemaVersion;

    public async Task<OtherRulesContent> ReadAsync(CancellationToken ct)
    {
        var items = await db.Rules.AsNoTracking()
            .Where(r => r.Kind == RuleKind.Other)
            .OrderBy(r => r.Position)
            .Select(r => r.Text)
            .ToListAsync(ct);

        return new OtherRulesContent { Items = items };
    }

    public async Task ReplaceAsync(OtherRulesContent content, CancellationToken ct)
    {
        await db.Rules.Where(r => r.Kind == RuleKind.Other).ExecuteDeleteAsync(ct);

        db.Rules.AddRange(content.Items.Select((text, position) => new Rule
        {
            Kind = RuleKind.Other,
            Position = position,
            Text = text
        }));
    }
}
