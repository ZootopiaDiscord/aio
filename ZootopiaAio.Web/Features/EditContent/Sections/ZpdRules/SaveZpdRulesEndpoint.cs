using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Features.EditContent.SaveSection;

namespace ZootopiaAio.Web.Features.EditContent.Sections.ZpdRules;

/// <summary>
/// Save the ZPD rules section. Answers 409 when someone else saved it since the mod read it.
/// </summary>
public sealed class SaveZpdRulesEndpoint : SaveSectionEndpoint<SaveZpdRulesRequest, ZpdRulesContent>
{
    public override void Configure()
    {
        Put(EditContentApi.ZpdRulesPath);
        Group<ModGroup>();
    }

    public override Task HandleAsync(SaveZpdRulesRequest req, CancellationToken ct)
    {
        return SaveAsync(req.Version, req.Content, ct);
    }
}
