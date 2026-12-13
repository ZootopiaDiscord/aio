using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Features.EditContent.SaveSection;

namespace ZootopiaAio.Web.Features.EditContent.Sections.Bots;

/// <summary>
/// Save the Bots section. Answers 409 when someone else saved it since the mod read it.
/// </summary>
public sealed class SaveBotsEndpoint : SaveSectionEndpoint<SaveBotsRequest, BotsContent>
{
    public override void Configure()
    {
        Put(EditContentApi.BotsPath);
        Group<ModGroup>();
    }

    public override Task HandleAsync(SaveBotsRequest req, CancellationToken ct)
    {
        return SaveAsync(req.Version, req.Content, ct);
    }
}
