using FluentValidation;

namespace BusinessSquare.Modules.Properties.Application.Features.Floors.Commands.AddFloor;

internal sealed class AddFloorCommandValidator : AbstractValidator<AddFloorCommand>
{
    public AddFloorCommandValidator()
    {
        RuleFor(x => x.Number).InclusiveBetween(-10, 200);
        RuleFor(x => x.GrossAreaSqm).GreaterThan(0).LessThan(1_000_000);
    }
}
