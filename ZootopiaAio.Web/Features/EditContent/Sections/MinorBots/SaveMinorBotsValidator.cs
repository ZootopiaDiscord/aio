using FastEndpoints;
using FluentValidation;
using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Contracts.Landing;

namespace ZootopiaAio.Web.Features.EditContent.Sections.MinorBots;

/// <summary>
/// Validate a save of the Minor bots section. The landing page shows bot text as plain text, so no field may
/// contain tags.
/// </summary>
public sealed class SaveMinorBotsValidator : Validator<SaveMinorBotsRequest>
{
    /// <summary>Folder of the image store that bot avatars are uploaded to.</summary>
    private const string ImageFolder = "bot-avatars";

    public SaveMinorBotsValidator()
    {
        RuleFor(r => r.Version).GreaterThanOrEqualTo(0);
        RuleFor(r => r.Content).NotNull().SetValidator(new MinorBotsContentValidator());
    }

    private sealed class MinorBotsContentValidator : AbstractValidator<MinorBotsContent>
    {
        public MinorBotsContentValidator()
        {
            RuleFor(c => c.Items).NotNull();
            RuleForEach(c => c.Items).NotNull().SetValidator(new MinorBotValidator());
        }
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
