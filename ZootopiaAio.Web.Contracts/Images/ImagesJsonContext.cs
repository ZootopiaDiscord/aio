using System.Text.Json;
using System.Text.Json.Serialization;

namespace ZootopiaAio.Web.Contracts.Images;

/// <summary>
/// Used by the App to read the upload's answer. The endpoint itself uses the FastEndpoints serializer with the same
/// web defaults.
/// </summary>
[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(UploadImageResponse))]
public sealed partial class ImagesJsonContext : JsonSerializerContext;
