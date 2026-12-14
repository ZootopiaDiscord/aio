using FluentValidation;
using ZootopiaAio.Web.Contracts.EditContent;

namespace ZootopiaAio.Web.Features.EditContent.Sections.MinorBots;

/// <summary>
/// Validate the content of the Minor bots section, for saves and restores. The landing page shows bot text as
/// plain text, so no field may contain tags.
/// </summary>
public sealed class MinorBotsContentValidator : AbstractValidator<MinorBotsContent>
{
    /// <summary>Folder of the image store that bot avatars are uploaded to.</summary>
    private const string ImageFolder = "bot-avatars";

    public MinorBotsContentValidator()
    {
        RuleFor(c => c.Items).NotNull();
        RuleForEach(c => c.Items).NotNull().SetValidator(new MinorBotValidator());
    }

    private sealed class MinorBotValidator : AbstractValidator<MinorBot>
    {
        public MinorBotValidator()
        {
            RuleFor(b => b.Name).NotEmpty().PlainText();
            RuleFor(b => b.ImageKey).ImageKeyIn(ImageFolder);
            RuleFor(b => b.Description).NotEmpty().PlainText();
        }
    }
}
