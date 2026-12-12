using FastEndpoints;
using Microsoft.AspNetCore.Http;
using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Features.EditContent.SaveSection;

namespace ZootopiaAio.Web.Features.EditContent.Sections.Rules;

/// <summary>
/// Save the Rules section. Answers 409 when someone else saved it since the mod read it.
/// </summary>
public sealed class SaveRulesEndpoint : Endpoint<SaveRulesRequest, SaveSectionResponse>
{
    public override void Configure()
    {
        Put(EditContentApi.RulesPath);
        Group<ModGroup>();
    }

    public override async Task HandleAsync(SaveRulesRequest req, CancellationToken ct)
    {
        var command = new SaveSectionCommand<RulesContent>(req.Version, req.Content, ChangedBy.FromUser(User));

        // A switch expression, so an outcome added to SaveSectionResult cannot be left unanswered.
        await (await command.ExecuteAsync(ct) switch
        {
            Saved saved => Send.OkAsync(new SaveSectionResponse { Version = saved.Version }, ct),
            Unchanged unchanged => Send.OkAsync(new SaveSectionResponse { Version = unchanged.Version }, ct),
            Conflict => SendConflictAsync(ct)
        });
    }

    private Task SendConflictAsync(CancellationToken ct)
    {
        AddError("Someone else saved this section. Reload it to see their changes.");
        return Send.ErrorsAsync(StatusCodes.Status409Conflict, ct);
    }
}
