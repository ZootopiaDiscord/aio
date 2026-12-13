using FastEndpoints;
using FluentValidation;
using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Contracts.Landing;

namespace ZootopiaAio.Web.Features.EditContent.Sections.Moderators;

/// <summary>
/// Validate a save of the Moderators section. The landing page shows a moderator's name as plain text, so it may
/// not contain tags.
/// </summary>
public sealed class SaveModeratorsValidator : Validator<SaveModeratorsRequest>
{
    /// <summary>Folder of the image store that mod avatars are uploaded to.</summary>
    private const string AvatarFolder = "mod-avatars";

    public SaveModeratorsValidator()
    {
        RuleFor(r => r.Version).GreaterThanOrEqualTo(0);
        RuleFor(r => r.Content).NotNull().SetValidator(new ModeratorsContentValidator());
    }

    private sealed class ModeratorsContentValidator : AbstractValidator<ModeratorsContent>
    {
        public ModeratorsContentValidator()
        {
            RuleFor(c => c.Items).NotNull();
            RuleForEach(c => c.Items).NotNull().SetValidator(new ModeratorValidator());
        }
    }

    private sealed class ModeratorValidator : AbstractValidator<Moderator>
    {
        public ModeratorValidator()
        {
            RuleFor(m => m.Name).NotEmpty().PlainText();
            RuleFor(m => m.DiscordId)
                .NotEmpty()
                .Matches("^[0-9]{17,20}$")
                .WithMessage("Must be a Discord user ID: 17 to 20 digits.");
            RuleFor(m => m.AvatarKey).ImageKeyIn(AvatarFolder);
        }
    }
}
