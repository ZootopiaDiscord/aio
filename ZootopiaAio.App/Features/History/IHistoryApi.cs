using Refit;
using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Contracts.History;

namespace ZootopiaAio.App.Features.History;

/// <summary>Refit interface for the audit log endpoints.</summary>
internal interface IHistoryApi
{
    /// <summary>Read one page of the audit list, newest first, for one section or for all when it is <c>null</c>.</summary>
    [Get($"{EditContentApi.ContentPath}/{HistoryApi.ChangesPath}")]
    Task<ChangesPage> ListChangesAsync(ContentSection? section, int page, CancellationToken ct = default);

    /// <summary>Read one audit entry with its content and the content before it.</summary>
    [Get($"{EditContentApi.ContentPath}/{HistoryApi.ChangePath}")]
    Task<ChangeDetail> GetChangeAsync(long id, CancellationToken ct = default);

    /// <summary>Save one audit entry's content as a new change. Answers 409 when the section changed since the request's version.</summary>
    [Post($"{EditContentApi.ContentPath}/{HistoryApi.RestorePath}")]
    Task<IApiResponse<SaveSectionResponse>> RestoreChangeAsync(long id, [Body] RestoreChangeRequest request,
        CancellationToken ct = default);
}
