using FastEndpoints;
using FluentValidation;
using ZootopiaAio.Web.Contracts.EditContent;

namespace ZootopiaAio.Web.Features.EditContent.Sections.MinorBots;

public sealed class SaveMinorBotsValidator : Validator<SaveMinorBotsRequest>
{
    public SaveMinorBotsValidator()
    {
        RuleFor(r => r.Version).GreaterThanOrEqualTo(0);
        RuleFor(r => r.Content).NotNull().SetValidator(new MinorBotsContentValidator());
    }
}
