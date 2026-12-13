using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Features.EditContent.SaveSection;

namespace ZootopiaAio.Web.Features.EditContent.Sections.Rules;

/// <summary>
/// Save the Rules section. Answers 409 when someone else saved it since the mod read it.
/// </summary>
public sealed class SaveRulesEndpoint : SaveSectionEndpoint<SaveRulesRequest, RulesContent>
{
    public override void Configure()
    {
        Put(EditContentApi.RulesPath);
        Group<ModGroup>();
    }

    public override Task HandleAsync(SaveRulesRequest req, CancellationToken ct)
    {
        return SaveAsync(req.Version, req.Content, ct);
    }
}
