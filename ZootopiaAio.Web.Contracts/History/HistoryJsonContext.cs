using System.Text.Json;
using System.Text.Json.Serialization;

namespace ZootopiaAio.Web.Contracts.History;

/// <summary>
/// Used by the App to read the audit log. The endpoints themselves use the FastEndpoints serializer with the same
/// web defaults.
/// </summary>
[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(ChangesPage))]
[JsonSerializable(typeof(ChangeDetail))]
[JsonSerializable(typeof(RestoreChangeRequest))]
public sealed partial class HistoryJsonContext : JsonSerializerContext;
