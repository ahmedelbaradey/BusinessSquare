using BusinessSquare.Modules.Inventory.Application.Features.Units.Common;
using FluentValidation;

namespace BusinessSquare.Modules.Inventory.Application.Features.Units.Commands.UpdateUnit;

internal sealed class UpdateUnitCommandValidator : AbstractValidator<UpdateUnitCommand>
{
    public UpdateUnitCommandValidator()
    {
        RuleFor(x => x.FloorId).NotEmpty();
        RuleFor(x => x.Details).NotNull().SetValidator(new UnitDetailsValidator());
    }
}
