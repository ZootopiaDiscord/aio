using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Features.EditContent.SaveSection;

namespace ZootopiaAio.Web.Features.EditContent.Sections.MinorBots;

/// <summary>
/// Save the Minor bots section. Answers 409 when someone else saved it since the mod read it.
/// </summary>
public sealed class SaveMinorBotsEndpoint : SaveSectionEndpoint<SaveMinorBotsRequest, MinorBotsContent>
{
    public override void Configure()
    {
        Put(EditContentApi.MinorBotsPath);
        Group<ModGroup>();
    }

    public override Task HandleAsync(SaveMinorBotsRequest req, CancellationToken ct)
    {
        return SaveAsync(req.Version, req.Content, ct);
    }
}
