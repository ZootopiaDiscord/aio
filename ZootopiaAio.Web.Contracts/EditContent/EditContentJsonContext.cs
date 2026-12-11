using System.Text.Json;
using System.Text.Json.Serialization;

namespace ZootopiaAio.Web.Contracts.EditContent;

/// <summary>
/// Used by the server and the App for the editing endpoints, and by the server for the section snapshots
/// in the audit log, so all of them agree on the shape without falling back to reflection.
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
public sealed partial class EditContentJsonContext : JsonSerializerContext;
