using BusinessSquare.BuildingBlocks.Application.Validation;
using BusinessSquare.Modules.Inventory.Application.Features.Units.Common;
using FluentValidation;

namespace BusinessSquare.Modules.Inventory.Application.Features.Units.Commands.CreateUnit;

internal sealed class CreateUnitCommandValidator : AbstractValidator<CreateUnitCommand>
{
    public CreateUnitCommandValidator()
    {
        RuleFor(x => x.FloorId).NotEmpty();
        RuleFor(x => x.Code).IsRecordCode();
        RuleFor(x => x.Details).NotNull().SetValidator(new UnitDetailsValidator());
    }
}
