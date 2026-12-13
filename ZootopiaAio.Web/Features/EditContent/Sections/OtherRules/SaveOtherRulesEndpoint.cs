using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Features.EditContent.SaveSection;

namespace ZootopiaAio.Web.Features.EditContent.Sections.OtherRules;

/// <summary>
/// Save the Other rules section. Answers 409 when someone else saved it since the mod read it.
/// </summary>
public sealed class SaveOtherRulesEndpoint : SaveSectionEndpoint<SaveOtherRulesRequest, OtherRulesContent>
{
    public override void Configure()
    {
        Put(EditContentApi.OtherRulesPath);
        Group<ModGroup>();
    }

    public override Task HandleAsync(SaveOtherRulesRequest req, CancellationToken ct)
    {
        return SaveAsync(req.Version, req.Content, ct);
    }
}
