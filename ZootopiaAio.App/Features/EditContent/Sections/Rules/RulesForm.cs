using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Contracts.Landing;

namespace ZootopiaAio.App.Features.EditContent.Sections.Rules;

/// <summary>Mutable copy of <see cref="RulesContent" /> for form binding.</summary>
internal sealed class RulesForm : ISectionForm<RulesForm, RulesContent>
{
    public List<RuleItemForm> Items { get; } = [];

    public static RulesForm From(RulesContent content)
    {
        var form = new RulesForm();
        form.Items.AddRange(content.Items.Select(RuleItemForm.From));
        return form;
    }

    public RulesContent ToContent()
    {
        return new RulesContent { Items = [.. Items.Select(i => i.ToRuleItem())] };
    }
}

internal sealed class RuleItemForm
{
    public string Text { get; set; } = string.Empty;

    public List<string> SubItems { get; } = [];

    public static RuleItemForm From(RuleItem item)
    {
        var form = new RuleItemForm { Text = item.Text };
        form.SubItems.AddRange(item.SubItems);
        return form;
    }

    public RuleItem ToRuleItem()
    {
        return new RuleItem { Text = Text, SubItems = [.. SubItems] };
    }
}
