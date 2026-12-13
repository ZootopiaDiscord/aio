using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Features.EditContent.SaveSection;

namespace ZootopiaAio.Web.Features.EditContent.Sections.Roles;

/// <summary>
/// Save the Roles section. Answers 409 when someone else saved it since the mod read it.
/// </summary>
public sealed class SaveRolesEndpoint : SaveSectionEndpoint<SaveRolesRequest, RolesContent>
{
    public override void Configure()
    {
        Put(EditContentApi.RolesPath);
        Group<ModGroup>();
    }

    public override Task HandleAsync(SaveRolesRequest req, CancellationToken ct)
    {
        return SaveAsync(req.Version, req.Content, ct);
    }
}
