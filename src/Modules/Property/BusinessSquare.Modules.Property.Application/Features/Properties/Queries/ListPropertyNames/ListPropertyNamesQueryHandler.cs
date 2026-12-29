using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Properties.Application.Abstractions;
using BusinessSquare.Modules.Properties.Application.Features.Properties.Dtos;

namespace BusinessSquare.Modules.Properties.Application.Features.Properties.Queries.ListPropertyNames;

internal sealed class ListPropertyNamesQueryHandler(IPropertyReader properties)
    : IQueryHandler<ListPropertyNamesQuery, BaseResponse<PaginatedResult<PropertyNameDto>>>
{
    public async Task<BaseResponse<PaginatedResult<PropertyNameDto>>> Handle(ListPropertyNamesQuery request, CancellationToken ct) =>
        Response.Success(await properties.ListNamesAsync(request, ct));
}
