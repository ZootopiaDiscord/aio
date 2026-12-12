using FastEndpoints;
using FluentValidation;
using ZootopiaAio.Web.Contracts.EditContent;

namespace ZootopiaAio.Web.Features.EditContent.Sections.OtherRules;

public sealed class SaveOtherRulesValidator : Validator<SaveOtherRulesRequest>
{
    public SaveOtherRulesValidator()
    {
        RuleFor(r => r.Version).GreaterThanOrEqualTo(0);
        RuleFor(r => r.Content).NotNull().SetValidator(new OtherRulesContentValidator());
    }

    private sealed class OtherRulesContentValidator : AbstractValidator<OtherRulesContent>
    {
        public OtherRulesContentValidator()
        {
            RuleFor(c => c.Items).NotNull();
            RuleForEach(c => c.Items).NotEmpty().OnlyAllowedTags();
        }
    }
}
