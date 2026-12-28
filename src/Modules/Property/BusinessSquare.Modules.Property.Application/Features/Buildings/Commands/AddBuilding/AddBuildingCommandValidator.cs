using FluentValidation;

namespace BusinessSquare.Modules.Properties.Application.Features.Buildings.Commands.AddBuilding;

internal sealed class AddBuildingCommandValidator : AbstractValidator<AddBuildingCommand>
{
    public AddBuildingCommandValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(30).Matches("^[A-Za-z0-9-]+$");
        RuleFor(x => x.NameAr).NotEmpty().MaximumLength(200);
        RuleFor(x => x.NameEn).NotEmpty().MaximumLength(200);
    }
}
