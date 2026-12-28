using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Inventory.Application.Abstractions;
using BusinessSquare.Modules.Inventory.Application.Features.Units.Dtos;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Inventory.Application.Features.Units.Queries.ListUnits;

internal sealed class ListUnitsQueryHandler(IUnitReader units, IPropertyDirectory properties) : IQueryHandler<ListUnitsQuery, BaseResponse<PaginatedResult<UnitListItemDto>>>
{
    public async Task<BaseResponse<PaginatedResult<UnitListItemDto>>> Handle(ListUnitsQuery request, CancellationToken ct)
    {
        var page = await units.ListAsync(request, ct);
        var labels = await properties.GetFloorLabelsAsync(page.Items.Select(x => x.FloorId).Distinct().ToList(), ct);
        return Response.Success(page with { Items = page.Items.Select(x => x with { Location = labels.GetValueOrDefault(x.FloorId) }).ToList() });
    }
}
