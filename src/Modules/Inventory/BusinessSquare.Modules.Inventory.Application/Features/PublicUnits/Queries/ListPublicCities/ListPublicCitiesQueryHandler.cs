using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Inventory.Application.Abstractions;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Inventory.Application.Features.PublicUnits.Queries.ListPublicCities;

internal sealed class ListPublicCitiesQueryHandler(IPublicUnitReader units, IPublicPropertyDirectory properties) : IQueryHandler<ListPublicCitiesQuery, BaseResponse<IReadOnlyList<string>>>
{
    public async Task<BaseResponse<IReadOnlyList<string>>> Handle(ListPublicCitiesQuery request, CancellationToken ct)
    {
        var places = await properties.GetActiveAsync(ct);
        var used = await units.ListPropertyIdsAsync(ct);
        return Response.Success<IReadOnlyList<string>>([.. used.Select(places.GetValueOrDefault).OfType<PublicProperty>().Select(x => x.City).Distinct(StringComparer.OrdinalIgnoreCase).Order()]);
    }
}
