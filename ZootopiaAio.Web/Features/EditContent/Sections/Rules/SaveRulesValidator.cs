using FastEndpoints;
using FluentValidation;
using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Contracts.Landing;

namespace ZootopiaAio.Web.Features.EditContent.Sections.Rules;

public sealed class SaveRulesValidator : Validator<SaveRulesRequest>
{
    public SaveRulesValidator()
    {
        RuleFor(r => r.Version).GreaterThanOrEqualTo(0);
        RuleFor(r => r.Content).NotNull().SetValidator(new RulesContentValidator());
    }

    private sealed class RulesContentValidator : AbstractValidator<RulesContent>
    {
        public RulesContentValidator()
        {
            RuleFor(c => c.Items).NotNull();
            RuleForEach(c => c.Items).NotNull().SetValidator(new RuleItemValidator());
        }
    }

    private sealed class RuleItemValidator : AbstractValidator<RuleItem>
    {
        public RuleItemValidator()
        {
            RuleFor(i => i.Text).NotEmpty().OnlyAllowedTags();
            RuleFor(i => i.SubItems).NotNull();
            RuleForEach(i => i.SubItems).NotEmpty().OnlyAllowedTags();
        }
    }
}
