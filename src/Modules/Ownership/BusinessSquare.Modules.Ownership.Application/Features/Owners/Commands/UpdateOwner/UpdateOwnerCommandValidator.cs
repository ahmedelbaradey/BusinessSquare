using BusinessSquare.Modules.Ownership.Application.Features.Owners.Common;
using FluentValidation;

namespace BusinessSquare.Modules.Ownership.Application.Features.Owners.Commands.UpdateOwner;

internal sealed class UpdateOwnerCommandValidator : AbstractValidator<UpdateOwnerCommand>
{
    public UpdateOwnerCommandValidator() => RuleFor(x => x.Details).NotNull().SetValidator(new OwnerDetailsValidator());
}
