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
}
