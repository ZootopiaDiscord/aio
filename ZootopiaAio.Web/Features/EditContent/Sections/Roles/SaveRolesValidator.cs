using FastEndpoints;
using FluentValidation;
using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Contracts.Landing;

namespace ZootopiaAio.Web.Features.EditContent.Sections.Roles;

/// <summary>
/// Validate a save of the Roles section. The landing page shows a role's name as plain text and its description
/// with markup.
/// </summary>
public sealed class SaveRolesValidator : Validator<SaveRolesRequest>
{
    public SaveRolesValidator()
    {
        RuleFor(r => r.Version).GreaterThanOrEqualTo(0);
        RuleFor(r => r.Content).NotNull().SetValidator(new RolesContentValidator());
    }

    private sealed class RolesContentValidator : AbstractValidator<RolesContent>
    {
        public RolesContentValidator()
        {
            // The landing page gives each role the element ID "role-{slug}", so two roles with one slug would
            // share an ID.
            RuleFor(c => c.Items)
                .NotNull()
                .Must(roles => roles.Where(r => r?.Name is not null).CountBy(r => r.Slug).All(n => n.Value == 1))
                .WithMessage("Each role needs a different name.");
            RuleForEach(c => c.Items).NotNull().SetValidator(new RoleValidator());
        }
    }

    private sealed class RoleValidator : AbstractValidator<Role>
    {
        public RoleValidator()
        {
            RuleFor(r => r.Name).NotEmpty().PlainText();
            RuleFor(r => r.Description).NotEmpty().OnlyAllowedTags();
        }
    }
}
