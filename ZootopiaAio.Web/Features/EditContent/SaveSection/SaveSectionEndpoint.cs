using FastEndpoints;
using Microsoft.AspNetCore.Http;
using ZootopiaAio.Web.Contracts.EditContent;

namespace ZootopiaAio.Web.Features.EditContent.SaveSection;

/// <summary>
/// Base of every endpoint that saves a section, restores included, so all of them answer a save the same way.
/// </summary>
public abstract class SaveSectionEndpoint<TRequest> : Endpoint<TRequest, SaveSectionResponse>
    where TRequest : notnull
{
    /// <summary>
    /// Save <paramref name="content" /> and answer with the section's new version. Answer 409 when someone else
    /// saved the section since <paramref name="version" />.
    /// </summary>
    /// <param name="restoredFromId">The audit entry whose content is restored, or <c>null</c> for an ordinary save.</param>
    protected async Task SaveAsync<TContent>(int version, TContent content, CancellationToken ct, long? restoredFromId = null)
    {
        var command = new SaveSectionCommand<TContent>(version, content, ChangedBy.FromUser(User), restoredFromId);

        // A switch expression, so an outcome added to SaveSectionResult cannot be left unanswered.
        await (await command.ExecuteAsync(ct) switch
        {
            Saved saved => Send.OkAsync(new SaveSectionResponse { Version = saved.Version, ChangeId = saved.ChangeId }, ct),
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
