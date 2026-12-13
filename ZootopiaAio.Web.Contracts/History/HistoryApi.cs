using ZootopiaAio.Web.Contracts.EditContent;

namespace ZootopiaAio.Web.Contracts.History;

/// <summary>
/// Routes of the audit log, shared by the server and the App.
/// </summary>
public static class HistoryApi
{
    /// <summary>Route of the audit list, relative to <see cref="EditContentApi.ContentPath" />.</summary>
    public const string ChangesPath = "changes";

    /// <summary>Route of one audit entry, relative to <see cref="EditContentApi.ContentPath" />.</summary>
    public const string ChangePath = "changes/{id}";

    /// <summary>Route that restores one audit entry, relative to <see cref="EditContentApi.ContentPath" />.</summary>
    public const string RestorePath = "changes/{id}/restore";

    /// <summary>Number of entries on one page of the audit list.</summary>
    public const int PageSize = 25;
}
