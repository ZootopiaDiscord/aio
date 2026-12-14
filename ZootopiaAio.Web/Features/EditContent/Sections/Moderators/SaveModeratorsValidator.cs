using FastEndpoints;
using FluentValidation;
using ZootopiaAio.Web.Contracts.EditContent;

namespace ZootopiaAio.Web.Features.EditContent.Sections.Moderators;

public sealed class SaveModeratorsValidator : Validator<SaveModeratorsRequest>
{
    public SaveModeratorsValidator()
    {
        RuleFor(r => r.Version).GreaterThanOrEqualTo(0);
        RuleFor(r => r.Content).NotNull().SetValidator(new ModeratorsContentValidator());
    }
}
