using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Properties.Application.Abstractions;
using BusinessSquare.Modules.Properties.Application.Features.Properties.Dtos;

namespace BusinessSquare.Modules.Properties.Application.Features.Properties.Queries.ListProperties;

internal sealed class ListPropertiesQueryHandler(IPropertyReader properties)
    : IQueryHandler<ListPropertiesQuery, BaseResponse<PaginatedResult<PropertyListItemDto>>>
{
    public async Task<BaseResponse<PaginatedResult<PropertyListItemDto>>> Handle(ListPropertiesQuery request, CancellationToken ct) =>
        Response.Success(await properties.ListAsync(request, ct));
}
