using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Properties.Application.Features.Properties.Dtos;
using BusinessSquare.Modules.Properties.Application.Features.Properties.Queries.ListProperties;

namespace BusinessSquare.Modules.Properties.Application.Abstractions;

public interface IPropertyReader
{
    Task<PaginatedResult<PropertyListItemDto>> ListAsync(ListPropertiesQuery query, CancellationToken ct);
    Task<PropertyDto> GetAsync(Guid id, CancellationToken ct);
}
