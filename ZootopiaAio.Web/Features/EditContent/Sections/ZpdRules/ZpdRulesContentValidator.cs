using FluentValidation;
using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Contracts.Landing;

namespace ZootopiaAio.Web.Features.EditContent.Sections.ZpdRules;

/// <summary>
/// Validate the content of the ZPD rules section, for saves and restores.
/// </summary>
public sealed class ZpdRulesContentValidator : AbstractValidator<ZpdRulesContent>
{
    public ZpdRulesContentValidator()
    {
        RuleFor(c => c.Items).NotNull();
        RuleForEach(c => c.Items).NotNull().SetValidator(new RuleItemValidator());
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
