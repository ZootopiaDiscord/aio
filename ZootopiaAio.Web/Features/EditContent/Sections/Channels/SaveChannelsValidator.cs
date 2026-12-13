using FastEndpoints;
using FluentValidation;
using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Contracts.Landing;

namespace ZootopiaAio.Web.Features.EditContent.Sections.Channels;

/// <summary>
/// Validate a save of the Channels section. The landing page shows channel text as plain text, so no field may
/// contain tags.
/// </summary>
public sealed class SaveChannelsValidator : Validator<SaveChannelsRequest>
{
    public SaveChannelsValidator()
    {
        RuleFor(r => r.Version).GreaterThanOrEqualTo(0);
        RuleFor(r => r.Content).NotNull().SetValidator(new ChannelsContentValidator());
    }

    private sealed class ChannelsContentValidator : AbstractValidator<ChannelsContent>
    {
        public ChannelsContentValidator()
        {
            // The landing page collapses categories by name, so two categories with one name would toggle together.
            RuleFor(c => c.Categories)
                .NotNull()
                .Must(categories => categories.Where(c => c is not null).CountBy(c => c.Name).All(n => n.Value == 1))
                .WithMessage("Each category needs a different name.");
            RuleForEach(c => c.Categories).NotNull().SetValidator(new ChannelCategoryValidator());
        }
    }

    private sealed class ChannelCategoryValidator : AbstractValidator<ChannelCategory>
    {
        public ChannelCategoryValidator()
        {
            RuleFor(c => c.Name).NotEmpty().PlainText();
            RuleFor(c => c.Audience).IsInEnum();
            RuleFor(c => c.Channels).NotNull();
            RuleForEach(c => c.Channels).NotNull().SetValidator(new ChannelValidator());
        }
    }

    private sealed class ChannelValidator : AbstractValidator<Channel>
    {
        public ChannelValidator()
        {
            RuleFor(c => c.Name).NotEmpty().PlainText();
            RuleFor(c => c.Id)
                .NotEmpty()
                .Matches("^[0-9]{17,20}$")
                .WithMessage("Must be a Discord channel ID: 17 to 20 digits.");
            RuleFor(c => c.Description).NotEmpty().PlainText();
            RuleFor(c => c.Audience).IsInEnum();
        }
    }
}
