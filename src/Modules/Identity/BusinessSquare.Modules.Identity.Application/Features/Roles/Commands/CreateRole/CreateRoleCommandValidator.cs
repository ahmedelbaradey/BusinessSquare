using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Shared.Contracts;
using FluentValidation;

namespace BusinessSquare.Modules.Identity.Application.Features.Roles.Commands.CreateRole;

internal sealed class CreateRoleCommandValidator : AbstractValidator<CreateRoleCommand>
{
    public CreateRoleCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Permissions).NotNull().ForEach(x => x.Must(Permissions.All.Contains).WithErrorCode(ValidationErrorCodes.UnknownPermission));
    }
}
