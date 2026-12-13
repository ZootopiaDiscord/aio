namespace ZootopiaAio.App.Features.EditContent;

/// <summary>
/// A server validation error. <see cref="Name" /> is a field path like <c>content.items[0].text</c>, or e.g.
/// <c>generalErrors</c> for errors without a field.
/// </summary>
public sealed record FieldError(string Name, string Reason);

/// <summary>Validation errors of one save, looked up by field path.</summary>
public sealed class FieldErrors(IReadOnlyList<FieldError> errors)
{
    private const string ContentPrefix = "content.";

    public static FieldErrors None { get; } = new([]);

    public bool Any => errors.Count > 0;

    /// <summary>Errors without a form field, e.g. a stale version.</summary>
    public IReadOnlyList<string> General =>
    [
        .. errors
            .Where(e => !e.Name.StartsWith(ContentPrefix, StringComparison.OrdinalIgnoreCase))
            .Select(e => e.Reason)
    ];

    /// <summary>Errors for a JSON path like <c>content.items[0].text</c>. Case-insensitive, as the server's casing varies.</summary>
    public IReadOnlyList<string> For(string path)
    {
        return
        [
            .. errors
                .Where(e => string.Equals(e.Name, path, StringComparison.OrdinalIgnoreCase))
                .Select(e => e.Reason)
        ];
    }
}
