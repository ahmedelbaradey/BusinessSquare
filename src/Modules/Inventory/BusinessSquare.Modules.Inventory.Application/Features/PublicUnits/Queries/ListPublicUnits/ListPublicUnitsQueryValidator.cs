using BusinessSquare.BuildingBlocks.Application;
using FluentValidation;

namespace BusinessSquare.Modules.Inventory.Application.Features.PublicUnits.Queries.ListPublicUnits;

internal sealed class ListPublicUnitsQueryValidator : AbstractValidator<ListPublicUnitsQuery>
{
    public ListPublicUnitsQueryValidator()
    {
        Include(new PagedQueryValidator());
        RuleFor(x => x.City).MaximumLength(100);
        RuleFor(x => x.Type).IsInEnum();
        RuleFor(x => x.DeliveryLevel).IsInEnum();
        RuleFor(x => x.AreaFrom).GreaterThanOrEqualTo(0);
        RuleFor(x => x.AreaBelow).GreaterThanOrEqualTo(0);
    }
}
