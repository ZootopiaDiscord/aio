using System.Text.Json;
using System.Text.Json.Serialization;

namespace ZootopiaAio.Web.Contracts.EditContent;

/// <summary>
/// Used by the App to call the editing endpoints, and by the server for the section snapshots in the audit log.
/// The editing endpoints themselves use the FastEndpoints serializer, which also writes their ProblemDetails
/// errors. Both use the web defaults, so they agree on the shape.
/// </summary>
[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(EditableContent))]
[JsonSerializable(typeof(SaveRulesRequest))]
[JsonSerializable(typeof(SaveOtherRulesRequest))]
[JsonSerializable(typeof(SaveZpdRulesRequest))]
[JsonSerializable(typeof(SaveChannelsRequest))]
[JsonSerializable(typeof(SaveRolesRequest))]
[JsonSerializable(typeof(SaveBotsRequest))]
[JsonSerializable(typeof(SaveMinorBotsRequest))]
[JsonSerializable(typeof(SaveModeratorsRequest))]
[JsonSerializable(typeof(SaveSectionResponse))]
public sealed partial class EditContentJsonContext : JsonSerializerContext;
