using FastEndpoints;
using FluentValidation;
using ZootopiaAio.Web.Contracts.EditContent;

namespace ZootopiaAio.Web.Features.EditContent.Sections.Roles;

public sealed class SaveRolesValidator : Validator<SaveRolesRequest>
{
    public SaveRolesValidator()
    {
        RuleFor(r => r.Version).GreaterThanOrEqualTo(0);
        RuleFor(r => r.Content).NotNull().SetValidator(new RolesContentValidator());
    }
}
