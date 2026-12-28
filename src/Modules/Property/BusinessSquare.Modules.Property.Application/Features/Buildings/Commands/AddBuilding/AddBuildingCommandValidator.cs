using BusinessSquare.BuildingBlocks.Application.Validation;
using FluentValidation;

namespace BusinessSquare.Modules.Properties.Application.Features.Buildings.Commands.AddBuilding;

internal sealed class AddBuildingCommandValidator : AbstractValidator<AddBuildingCommand>
{
    public AddBuildingCommandValidator()
    {
        RuleFor(x => x.Code).IsRecordCode();
        RuleFor(x => x.NameAr).NotEmpty().MaximumLength(200);
        RuleFor(x => x.NameEn).NotEmpty().MaximumLength(200);
    }
}
