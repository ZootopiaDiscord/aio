using ZootopiaAio.App.Features.EditContent.Sections.Rules;
using ZootopiaAio.Web.Contracts.EditContent;

namespace ZootopiaAio.App.Features.EditContent.Sections.ZpdRules;

/// <summary>Mutable copy of <see cref="ZpdRulesContent" /> for form binding.</summary>
internal sealed class ZpdRulesForm : ISectionForm<ZpdRulesForm, ZpdRulesContent>
{
    public List<RuleItemForm> Items { get; } = [];

    public static ZpdRulesForm From(ZpdRulesContent content)
    {
        var form = new ZpdRulesForm();
        form.Items.AddRange(content.Items.Select(RuleItemForm.From));
        return form;
    }

    public ZpdRulesContent ToContent()
    {
        return new ZpdRulesContent { Items = [.. Items.Select(i => i.ToRuleItem())] };
    }
}
