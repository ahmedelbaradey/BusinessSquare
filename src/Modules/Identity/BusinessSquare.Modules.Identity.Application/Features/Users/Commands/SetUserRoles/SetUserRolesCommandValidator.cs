using BusinessSquare.Modules.Identity.Application.Common;
using FluentValidation;

namespace BusinessSquare.Modules.Identity.Application.Features.Users.Commands.SetUserRoles;

internal sealed class SetUserRolesCommandValidator : AbstractValidator<SetUserRolesCommand>
{
    public SetUserRolesCommandValidator() => Include(new RoleSelectionValidator());
}
