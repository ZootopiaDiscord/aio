using FluentValidation;
using ZootopiaAio.Web.Contracts.EditContent;

namespace ZootopiaAio.Web.Features.EditContent.Sections.Moderators;

/// <summary>
/// Validate the content of the Moderators section, for saves and restores. The landing page shows a moderator's
/// name as plain text, so it may not contain tags.
/// </summary>
public sealed class ModeratorsContentValidator : AbstractValidator<ModeratorsContent>
{
    /// <summary>Folder of the image store that mod avatars are uploaded to.</summary>
    private const string AvatarFolder = "mod-avatars";

    public ModeratorsContentValidator()
    {
        RuleFor(c => c.Items).NotNull();
        RuleForEach(c => c.Items).NotNull().SetValidator(new ModeratorValidator());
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
