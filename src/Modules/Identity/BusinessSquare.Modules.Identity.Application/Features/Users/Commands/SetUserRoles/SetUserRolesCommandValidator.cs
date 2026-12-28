using FluentValidation;

namespace BusinessSquare.Modules.Identity.Application.Features.Users.Commands.SetUserRoles;

internal sealed class SetUserRolesCommandValidator : AbstractValidator<SetUserRolesCommand>
{
    public SetUserRolesCommandValidator() => RuleFor(x => x.Roles).NotEmpty();
}
