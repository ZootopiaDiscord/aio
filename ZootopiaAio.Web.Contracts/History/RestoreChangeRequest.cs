namespace ZootopiaAio.Web.Contracts.History;

/// <summary>
/// Restore an audit entry's content as a new change. The server answers with
/// <see cref="EditContent.SaveSectionResponse" />, or 409 when the section changed since <see cref="Version" />.
/// </summary>
public sealed record RestoreChangeRequest
{
    /// <summary>The section's current version, as the App last read it.</summary>
    public required int Version { get; init; }
}
