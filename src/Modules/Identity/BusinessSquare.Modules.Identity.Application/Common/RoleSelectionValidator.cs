using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using FluentValidation;

namespace BusinessSquare.Modules.Identity.Application.Common;

/// <summary>Included by every command that gives somebody roles.</summary>
internal sealed class RoleSelectionValidator : AbstractValidator<IRoleSelection>
{
    public RoleSelectionValidator()
    {
        RuleFor(x => x.Roles).NotEmpty().When(x => x.OrganizationRoles is not { Count: > 0 });
        RuleFor(x => x.Roles).NotNull().When(x => x.OrganizationRoles is { Count: > 0 });
        RuleFor(x => x.OrganizationRoles).NotNull();
        RuleFor(x => x.OrganizationRoles).Must(x => x.DistinctBy(o => o?.OrganizationId).Count() == x.Count)
            .When(x => x.OrganizationRoles is not null).WithErrorCode(ValidationErrorCodes.OrganizationListedTwice);
        RuleForEach(x => x.OrganizationRoles).NotNull().ChildRules(item =>
        {
            item.RuleFor(x => x.OrganizationId).NotEmpty();
            item.RuleFor(x => x.Roles).NotEmpty();
        });
    }
}
