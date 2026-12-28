using FluentValidation;

namespace BusinessSquare.Modules.Properties.Application.Features.Floors.Commands.UpdateFloor;

internal sealed class UpdateFloorCommandValidator : AbstractValidator<UpdateFloorCommand>
{
    public UpdateFloorCommandValidator() => RuleFor(x => x.GrossAreaSqm).GreaterThan(0).LessThan(1_000_000);
}
