using System.Text.Json;
using System.Text.Json.Serialization;

namespace ZootopiaAio.App.Features.EditContent;

/// <summary>
/// The errors of the server's ProblemDetails. Not in Contracts, as the server uses FastEndpoints' own type.
/// </summary>
internal sealed record ProblemDetailsBody(IReadOnlyList<FieldError>? Errors);

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(ProblemDetailsBody))]
internal sealed partial class ProblemDetailsJsonContext : JsonSerializerContext;
