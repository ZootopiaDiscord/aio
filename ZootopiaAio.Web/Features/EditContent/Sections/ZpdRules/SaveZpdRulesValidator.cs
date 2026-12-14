using FastEndpoints;
using FluentValidation;
using ZootopiaAio.Web.Contracts.EditContent;

namespace ZootopiaAio.Web.Features.EditContent.Sections.ZpdRules;

public sealed class SaveZpdRulesValidator : Validator<SaveZpdRulesRequest>
{
    public SaveZpdRulesValidator()
    {
        RuleFor(r => r.Version).GreaterThanOrEqualTo(0);
        RuleFor(r => r.Content).NotNull().SetValidator(new ZpdRulesContentValidator());
    }
}
