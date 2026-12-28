using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Inventory.Application.Features.Units.Dtos;
using BusinessSquare.Modules.Inventory.Application.Features.Units.Queries.ListUnits;

namespace BusinessSquare.Modules.Inventory.Application.Abstractions;

public interface IUnitReader
{
    Task<PaginatedResult<UnitListItemDto>> ListAsync(ListUnitsQuery query, CancellationToken ct);
    Task<UnitDto> GetAsync(Guid id, CancellationToken ct);
}
