using FastEndpoints;
using FluentValidation;
using ZootopiaAio.Web.Contracts.EditContent;

namespace ZootopiaAio.Web.Features.EditContent.Sections.Channels;

public sealed class SaveChannelsValidator : Validator<SaveChannelsRequest>
{
    public SaveChannelsValidator()
    {
        RuleFor(r => r.Version).GreaterThanOrEqualTo(0);
        RuleFor(r => r.Content).NotNull().SetValidator(new ChannelsContentValidator());
    }
}
