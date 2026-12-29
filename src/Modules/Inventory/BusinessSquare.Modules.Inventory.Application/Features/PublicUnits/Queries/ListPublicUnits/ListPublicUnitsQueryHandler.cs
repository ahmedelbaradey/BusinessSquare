using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Inventory.Application.Abstractions;
using BusinessSquare.Modules.Inventory.Application.Features.PublicUnits.Dtos;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Inventory.Application.Features.PublicUnits.Queries.ListPublicUnits;

internal sealed class ListPublicUnitsQueryHandler(IPublicUnitReader units, IPublicPropertyDirectory properties) : IQueryHandler<ListPublicUnitsQuery, BaseResponse<PaginatedResult<PublicUnitListItemDto>>>
{
    public async Task<BaseResponse<PaginatedResult<PublicUnitListItemDto>>> Handle(ListPublicUnitsQuery request, CancellationToken ct)
    {
        var places = await properties.GetActiveAsync(ct);
        var wanted = places.Values.Where(x => string.IsNullOrWhiteSpace(request.City) || x.City.Equals(request.City.Trim(), StringComparison.OrdinalIgnoreCase)).Select(x => x.Id).ToList();
        var page = await units.ListAsync(request, wanted, ct);
        return Response.Success(page with { Items = [.. page.Items.Select(x => x with { Property = places.GetValueOrDefault(x.PropertyId) })] });
    }
}
