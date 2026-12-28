using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Inventory.Application.Abstractions;
using BusinessSquare.Modules.Inventory.Application.Features.Units.Dtos;
using BusinessSquare.Modules.Inventory.Domain;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Inventory.Application.Features.Units.Queries.GetUnit;

internal sealed class GetUnitQueryHandler(IUnitReader units, IPropertyDirectory properties) : IQueryHandler<GetUnitQuery, BaseResponse<UnitDto>>
{
    public async Task<BaseResponse<UnitDto>> Handle(GetUnitQuery request, CancellationToken ct)
    {
        var unit = await units.GetAsync(request.Id, ct);
        var labels = await properties.GetFloorLabelsAsync([unit.FloorId], ct);
        return Response.Success(unit with
        {
            Location = labels.GetValueOrDefault(unit.FloorId),
            Next = new UnitNextStatusesDto(
                UnitTransitions.Physical.NextStates(unit.PhysicalStatus),
                UnitTransitions.Availability.NextStates(unit.AvailabilityStatus),
                UnitTransitions.Commercial.NextStates(unit.CommercialStatus))
        });
    }
}
