using FastEndpoints;
using FluentValidation;
using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Contracts.Landing;

namespace ZootopiaAio.Web.Features.EditContent.Sections.Bots;

/// <summary>
/// Validate a save of the Bots section. The landing page shows bot text as plain text, so no field may contain
/// tags.
/// </summary>
public sealed class SaveBotsValidator : Validator<SaveBotsRequest>
{
    /// <summary>Folder of the image store that bot avatars are uploaded to.</summary>
    private const string ImageFolder = "bot-avatars";

    public SaveBotsValidator()
    {
        RuleFor(r => r.Version).GreaterThanOrEqualTo(0);
        RuleFor(r => r.Content).NotNull().SetValidator(new BotsContentValidator());
    }

    private sealed class BotsContentValidator : AbstractValidator<BotsContent>
    {
        public BotsContentValidator()
        {
            RuleFor(c => c.Items).NotNull();
            RuleForEach(c => c.Items).NotNull().SetValidator(new BotValidator());
        }
    }

    private sealed class BotValidator : AbstractValidator<Bot>
    {
        public BotValidator()
        {
            RuleFor(b => b.Name).NotEmpty().PlainText();

            // Optional: the landing page leaves it out when empty.
            RuleFor(b => b.OriginalName).NotNull().PlainText();

            RuleFor(b => b.ImageKey).ImageKeyIn(ImageFolder);
            RuleFor(b => b.Purposes).NotNull();
            RuleForEach(b => b.Purposes).NotEmpty().PlainText();
            RuleFor(b => b.Description).NotEmpty().PlainText();
        }
    }
}
