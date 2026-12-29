using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Inventory.Application.Features.PublicUnits.Dtos;
using BusinessSquare.Modules.Inventory.Application.Features.PublicUnits.Queries.ListPublicUnits;

namespace BusinessSquare.Modules.Inventory.Application.Abstractions;

/// <summary>Units on the website. Does not depend on the caller, and finds nothing that is not published.</summary>
public interface IPublicUnitReader
{
    /// <param name="propertyIds">Only units in these properties.</param>
    Task<PaginatedResult<PublicUnitListItemDto>> ListAsync(ListPublicUnitsQuery query, IReadOnlyCollection<Guid> propertyIds, CancellationToken ct);
    Task<PublicUnitDto> GetAsync(Guid id, CancellationToken ct);
    Task<IReadOnlyList<Guid>> ListPropertyIdsAsync(CancellationToken ct);
    Task<MediaContent> OpenMediaAsync(Guid unitId, Guid mediaId, CancellationToken ct);
}
