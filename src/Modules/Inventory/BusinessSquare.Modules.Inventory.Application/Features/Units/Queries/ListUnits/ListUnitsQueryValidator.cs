using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Inventory.Domain;
using FluentValidation;

namespace BusinessSquare.Modules.Inventory.Application.Features.Units.Queries.ListUnits;

internal sealed class ListUnitsQueryValidator : AbstractValidator<ListUnitsQuery>
{
    public ListUnitsQueryValidator()
    {
        Include(new PagedQueryValidator());
        RuleFor(x => x.Type).IsInEnum();
        RuleFor(x => x.PhysicalStatus).IsInEnum();
        RuleFor(x => x.AvailabilityStatus).IsInEnum();
        RuleFor(x => x.CommercialStatus).IsInEnum();
        RuleFor(x => x.PublicationStatus).IsInEnum();
    }
}
