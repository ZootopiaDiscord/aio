using ZootopiaAio.Web.Contracts.Images;

namespace ZootopiaAio.App.Features.EditContent;

/// <summary>The outcome of uploading an image.</summary>
public closed record class UploadResult;

/// <summary>Uploaded. The image is used once the section referring to its key is saved.</summary>
public sealed record UploadSucceeded(UploadImageResponse Image) : UploadResult;

/// <summary>The server rejected the file, for example as too large or not an image.</summary>
public sealed record UploadInvalid(IReadOnlyList<string> Errors) : UploadResult;
