using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Modules.Inventory.Application.Features.Units.Common;
using FluentValidation;

namespace BusinessSquare.Modules.Inventory.Application.Features.Units.Commands.CreateUnit;

internal sealed class CreateUnitCommandValidator : AbstractValidator<CreateUnitCommand>
{
    public CreateUnitCommandValidator()
    {
        RuleFor(x => x.FloorId).NotEmpty();
        RuleFor(x => x.Code).NotEmpty().MaximumLength(30).Matches("^[A-Za-z0-9-]+$").WithErrorCode(ValidationErrorCodes.CodeFormat);
        RuleFor(x => x.Details).NotNull().SetValidator(new UnitDetailsValidator());
    }
}
