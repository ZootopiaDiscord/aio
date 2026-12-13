using FastEndpoints;
using FluentValidation;

namespace ZootopiaAio.Web.Features.History;

/// <summary>
/// Validate the audit list query: a known section, if any, and a page from 1.
/// </summary>
public sealed class ListChangesValidator : Validator<ListChangesRequest>
{
    public ListChangesValidator()
    {
        RuleFor(r => r.Section).IsInEnum();
        RuleFor(r => r.Page).GreaterThanOrEqualTo(1);
    }
}
