using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Features.EditContent.SaveSection;

namespace ZootopiaAio.Web.Features.EditContent.Sections.Channels;

/// <summary>
/// Save the Channels section. Answers 409 when someone else saved it since the mod read it.
/// </summary>
public sealed class SaveChannelsEndpoint : SaveSectionEndpoint<SaveChannelsRequest, ChannelsContent>
{
    public override void Configure()
    {
        Put(EditContentApi.ChannelsPath);
        Group<ModGroup>();
    }

    public override Task HandleAsync(SaveChannelsRequest req, CancellationToken ct)
    {
        return SaveAsync(req.Version, req.Content, ct);
    }
}
