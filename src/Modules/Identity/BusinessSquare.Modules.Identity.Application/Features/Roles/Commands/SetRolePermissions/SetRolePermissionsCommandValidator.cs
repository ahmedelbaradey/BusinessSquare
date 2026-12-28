using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Shared.Contracts;
using FluentValidation;

namespace BusinessSquare.Modules.Identity.Application.Features.Roles.Commands.SetRolePermissions;

internal sealed class SetRolePermissionsCommandValidator : AbstractValidator<SetRolePermissionsCommand>
{
    public SetRolePermissionsCommandValidator() =>
        RuleFor(x => x.Permissions).NotNull().ForEach(x => x.Must(Permissions.All.Contains).WithErrorCode(ValidationErrorCodes.UnknownPermission));
}
