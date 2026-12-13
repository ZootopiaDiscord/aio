using System.Net;
using Refit;
using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Contracts.Images;

namespace ZootopiaAio.App.Features.EditContent;

/// <summary>Client for the content editing endpoints.</summary>
internal sealed class ContentEditorClient(IContentEditorApi api)
{
    private const string ConflictFallback = "Someone else saved this section. Reload it to see their changes.";

    /// <summary>Read all sections with their current versions.</summary>
    public Task<EditableContent> GetAsync(CancellationToken ct = default)
    {
        return api.GetAsync(ct);
    }

    public Task<SaveResult> SaveRulesAsync(SaveRulesRequest request, CancellationToken ct = default)
    {
        return SaveAsync(api.SaveRulesAsync(request, ct));
    }

    public Task<SaveResult> SaveOtherRulesAsync(SaveOtherRulesRequest request, CancellationToken ct = default)
    {
        return SaveAsync(api.SaveOtherRulesAsync(request, ct));
    }

    public Task<SaveResult> SaveZpdRulesAsync(SaveZpdRulesRequest request, CancellationToken ct = default)
    {
        return SaveAsync(api.SaveZpdRulesAsync(request, ct));
    }

    public Task<SaveResult> SaveChannelsAsync(SaveChannelsRequest request, CancellationToken ct = default)
    {
        return SaveAsync(api.SaveChannelsAsync(request, ct));
    }

    public Task<SaveResult> SaveRolesAsync(SaveRolesRequest request, CancellationToken ct = default)
    {
        return SaveAsync(api.SaveRolesAsync(request, ct));
    }

    public Task<SaveResult> SaveBotsAsync(SaveBotsRequest request, CancellationToken ct = default)
    {
        return SaveAsync(api.SaveBotsAsync(request, ct));
    }

    public Task<SaveResult> SaveMinorBotsAsync(SaveMinorBotsRequest request, CancellationToken ct = default)
    {
        return SaveAsync(api.SaveMinorBotsAsync(request, ct));
    }

    public Task<SaveResult> SaveModeratorsAsync(SaveModeratorsRequest request, CancellationToken ct = default)
    {
        return SaveAsync(api.SaveModeratorsAsync(request, ct));
    }

    /// <summary>Upload an image of <paramref name="kind" />. It is used once the section referring to it is saved.</summary>
    public async Task<UploadResult> UploadImageAsync(ImageKind kind, Stream content, string fileName, string contentType,
        CancellationToken ct = default)
    {
        using var response = await api.UploadImageAsync(kind.ToString(), new StreamPart(content, fileName, contentType), ct);

        if (response is { IsSuccessful: true, Content: { } image })
        {
            return new UploadSucceeded(image);
        }

        if (response.StatusCode is HttpStatusCode.BadRequest)
        {
            return new UploadInvalid([.. (await ReadErrorsAsync(response)).Select(e => e.Reason)]);
        }

        throw (Exception?)response.Error ?? new InvalidOperationException("The server answered with no content.");
    }

    private static async Task<SaveResult> SaveAsync(Task<IApiResponse<SaveSectionResponse>> send)
    {
        using var response = await send;

        if (response is { IsSuccessful: true, Content: { } saved })
        {
            return new SaveSucceeded(saved.Version);
        }

        switch (response.StatusCode)
        {
            case HttpStatusCode.Conflict:
                var conflict = await ReadErrorsAsync(response);
                return new SaveConflict(conflict.FirstOrDefault()?.Reason ?? ConflictFallback);

            case HttpStatusCode.BadRequest:
                return new SaveInvalid(new FieldErrors(await ReadErrorsAsync(response)));

            default:
                // Refit wraps transport failures too, so callers only catch ApiExceptionBase.
                throw (Exception?)response.Error ?? new InvalidOperationException("The server answered with no content.");
        }
    }

    private static async Task<IReadOnlyList<FieldError>> ReadErrorsAsync(IApiResponse response)
    {
        if (!response.HasResponseError(out var error) || !error.HasContent)
        {
            return [];
        }

        var problem = await error.GetContentAsAsync<ProblemDetailsBody>();
        return problem?.Errors ?? [];
    }
}
