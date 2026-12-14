using FluentValidation;
using ZootopiaAio.Web.Contracts.EditContent;

namespace ZootopiaAio.Web.Features.EditContent.Sections.OtherRules;

/// <summary>
/// Validate the content of the Other rules section, for saves and restores.
/// </summary>
public sealed class OtherRulesContentValidator : AbstractValidator<OtherRulesContent>
{
    public OtherRulesContentValidator()
    {
        RuleFor(c => c.Items).NotNull();
        RuleForEach(c => c.Items).NotEmpty().OnlyAllowedTags();
    }
}
