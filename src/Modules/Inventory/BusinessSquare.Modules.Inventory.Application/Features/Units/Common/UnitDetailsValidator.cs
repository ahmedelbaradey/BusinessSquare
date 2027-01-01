using BusinessSquare.Modules.Inventory.Domain;
using FluentValidation;

namespace BusinessSquare.Modules.Inventory.Application.Features.Units.Common;

internal sealed class UnitDetailsValidator : AbstractValidator<UnitDetails>
{
    public UnitDetailsValidator()
    {
        RuleFor(x => x.Type).IsInEnum();
        RuleForEach(x => x.DeliveryLevels).IsInEnum();
        RuleFor(x => x.AreaSqm).GreaterThan(0).LessThan(1_000_000).PrecisionScale(10, 2, true);
        RuleFor(x => x.Capacity).InclusiveBetween(1, 10_000);
        RuleFor(x => x.NameAr).MaximumLength(200);
        RuleFor(x => x.NameEn).MaximumLength(200);
        RuleFor(x => x.DescriptionAr).MaximumLength(4000);
        RuleFor(x => x.DescriptionEn).MaximumLength(4000);
    }
}
