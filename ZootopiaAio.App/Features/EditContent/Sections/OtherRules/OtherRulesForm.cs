using ZootopiaAio.Web.Contracts.EditContent;

namespace ZootopiaAio.App.Features.EditContent.Sections.OtherRules;

/// <summary>Mutable copy of <see cref="OtherRulesContent" /> for form binding.</summary>
internal sealed class OtherRulesForm : ISectionForm<OtherRulesForm, OtherRulesContent>
{
    public List<string> Items { get; } = [];

    public static OtherRulesForm From(OtherRulesContent content)
    {
        var form = new OtherRulesForm();
        form.Items.AddRange(content.Items);
        return form;
    }

    public OtherRulesContent ToContent()
    {
        return new OtherRulesContent { Items = [.. Items] };
    }
}
