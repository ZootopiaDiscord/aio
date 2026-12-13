using Refit;
using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Contracts.Images;

namespace ZootopiaAio.App.Features.EditContent;

/// <summary>
/// Refit interface for the content editing endpoints. Use <see cref="ContentEditorClient" />, which turns the
/// answers into typed results.
/// </summary>
internal interface IContentEditorApi
{
    /// <summary>Read all sections with their current versions.</summary>
    [Get(EditContentApi.ContentPath)]
    Task<EditableContent> GetAsync(CancellationToken ct = default);

    /// <summary>Save the Rules section.</summary>
    [Put($"{EditContentApi.ContentPath}/{EditContentApi.RulesPath}")]
    Task<IApiResponse<SaveSectionResponse>> SaveRulesAsync([Body] SaveRulesRequest request,
        CancellationToken ct = default);

    /// <summary>Save the Other rules section.</summary>
    [Put($"{EditContentApi.ContentPath}/{EditContentApi.OtherRulesPath}")]
    Task<IApiResponse<SaveSectionResponse>> SaveOtherRulesAsync([Body] SaveOtherRulesRequest request,
        CancellationToken ct = default);

    /// <summary>Save the ZPD rules section.</summary>
    [Put($"{EditContentApi.ContentPath}/{EditContentApi.ZpdRulesPath}")]
    Task<IApiResponse<SaveSectionResponse>> SaveZpdRulesAsync([Body] SaveZpdRulesRequest request,
        CancellationToken ct = default);

    /// <summary>Save the Channels section.</summary>
    [Put($"{EditContentApi.ContentPath}/{EditContentApi.ChannelsPath}")]
    Task<IApiResponse<SaveSectionResponse>> SaveChannelsAsync([Body] SaveChannelsRequest request,
        CancellationToken ct = default);

    /// <summary>Save the Roles section.</summary>
    [Put($"{EditContentApi.ContentPath}/{EditContentApi.RolesPath}")]
    Task<IApiResponse<SaveSectionResponse>> SaveRolesAsync([Body] SaveRolesRequest request,
        CancellationToken ct = default);

    /// <summary>Save the Bots section.</summary>
    [Put($"{EditContentApi.ContentPath}/{EditContentApi.BotsPath}")]
    Task<IApiResponse<SaveSectionResponse>> SaveBotsAsync([Body] SaveBotsRequest request,
        CancellationToken ct = default);

    /// <summary>Save the Minor bots section.</summary>
    [Put($"{EditContentApi.ContentPath}/{EditContentApi.MinorBotsPath}")]
    Task<IApiResponse<SaveSectionResponse>> SaveMinorBotsAsync([Body] SaveMinorBotsRequest request,
        CancellationToken ct = default);

    /// <summary>Save the Moderators section.</summary>
    [Put($"{EditContentApi.ContentPath}/{EditContentApi.ModeratorsPath}")]
    Task<IApiResponse<SaveSectionResponse>> SaveModeratorsAsync([Body] SaveModeratorsRequest request,
        CancellationToken ct = default);

    /// <summary>Upload an image. The answer holds its key and preview URL.</summary>
    [Multipart]
    [Post($"{EditContentApi.ContentPath}/{ImagesApi.ImagesPath}")]
    Task<IApiResponse<UploadImageResponse>> UploadImageAsync([AliasAs(ImagesApi.KindField)] string kind,
        [AliasAs(ImagesApi.FileField)] StreamPart file, CancellationToken ct = default);
}
