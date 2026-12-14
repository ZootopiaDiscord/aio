using FastEndpoints;
using FluentValidation;
using ZootopiaAio.Web.Contracts.EditContent;

namespace ZootopiaAio.Web.Features.EditContent.Sections.Bots;

public sealed class SaveBotsValidator : Validator<SaveBotsRequest>
{
    public SaveBotsValidator()
    {
        RuleFor(r => r.Version).GreaterThanOrEqualTo(0);
        RuleFor(r => r.Content).NotNull().SetValidator(new BotsContentValidator());
    }
}
