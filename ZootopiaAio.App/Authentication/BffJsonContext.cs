using System.Text.Json;
using System.Text.Json.Serialization;

namespace ZootopiaAio.App.Authentication;

/// <summary>A claim as <see cref="BffPaths.User" /> returns it.</summary>
internal sealed record UserClaim(string Type, string Value);

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(UserClaim[]))]
internal sealed partial class BffJsonContext : JsonSerializerContext;
