using System.Text.RegularExpressions;
using FluentValidation;

namespace ZootopiaAio.Web.Features.EditContent;

internal static partial class ImageKeyValidation
{
    extension<T>(IRuleBuilder<T, string?> rule)
    {
        /// <summary>
        /// Require a key in the shape the image upload creates: <c>{folder}/{guid}.{png|jpg|webp}</c>.
        /// Reject any other path or URL, so content can only refer to uploaded images.
        /// </summary>
        public IRuleBuilderOptions<T, string?> ImageKeyIn(string folder)
        {
            return rule
                .NotNull()
                .WithMessage("Upload an image.")
                .Must(key => key is null || (key.StartsWith($"{folder}/", StringComparison.Ordinal) &&
                                             FileName().IsMatch(key[(folder.Length + 1)..])))
                .WithMessage($"Must be an uploaded image: {folder}/(guid).png, .jpg or .webp.");
        }
    }

    [GeneratedRegex("^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}\\.(png|jpg|webp)$")]
    private static partial Regex FileName();
}
