using FastEndpoints;
using FluentValidation;
using ZootopiaAio.Web.Contracts.Images;

namespace ZootopiaAio.Web.Features.Images;

/// <summary>
/// Validate an image upload: a known kind, and a PNG, JPEG or WebP file of at most 2 MB.
/// </summary>
public sealed class UploadImageValidator : Validator<UploadImageRequest>
{
    public UploadImageValidator()
    {
        RuleFor(r => r.Kind).NotNull().IsInEnum();

        RuleFor(r => r.File)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .Must(file => file!.Length is > 0 and <= ImagesApi.MaxImageBytes)
            .WithMessage($"Must be between 1 byte and {ImagesApi.MaxImageBytes / 1024 / 1024} MB.")
            .MustAsync(async (file, ct) => await ImageFormat.DetectAsync(file!, ct) is not null)
            .WithMessage("Must be a PNG, JPEG or WebP image.");
    }
}
