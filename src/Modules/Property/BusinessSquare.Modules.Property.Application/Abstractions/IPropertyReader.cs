using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Properties.Application.Features.Properties.Dtos;
using BusinessSquare.Modules.Properties.Application.Features.Properties.Queries.ListProperties;
using BusinessSquare.Modules.Properties.Application.Features.Properties.Queries.ListPropertyNames;

namespace BusinessSquare.Modules.Properties.Application.Abstractions;

public interface IPropertyReader
{
    Task<PaginatedResult<PropertyListItemDto>> ListAsync(ListPropertiesQuery query, CancellationToken ct);
    Task<PaginatedResult<PropertyNameDto>> ListNamesAsync(ListPropertyNamesQuery query, CancellationToken ct);
    Task<PropertyDto> GetAsync(Guid id, CancellationToken ct);
}
