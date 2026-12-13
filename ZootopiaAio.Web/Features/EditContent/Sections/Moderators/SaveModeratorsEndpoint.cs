using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Features.EditContent.SaveSection;

namespace ZootopiaAio.Web.Features.EditContent.Sections.Moderators;

/// <summary>
/// Save the Moderators section. Answers 409 when someone else saved it since the mod read it.
/// </summary>
public sealed class SaveModeratorsEndpoint : SaveSectionEndpoint<SaveModeratorsRequest, ModeratorsContent>
{
    public override void Configure()
    {
        Put(EditContentApi.ModeratorsPath);
        Group<ModGroup>();
    }

    public override Task HandleAsync(SaveModeratorsRequest req, CancellationToken ct)
    {
        return SaveAsync(req.Version, req.Content, ct);
    }
}
