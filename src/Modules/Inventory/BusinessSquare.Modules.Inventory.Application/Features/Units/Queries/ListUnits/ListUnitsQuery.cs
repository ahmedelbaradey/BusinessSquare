using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Inventory.Application.Features.Units.Dtos;
using BusinessSquare.Modules.Inventory.Domain;

namespace BusinessSquare.Modules.Inventory.Application.Features.Units.Queries.ListUnits;

public sealed record ListUnitsQuery(
    int Page = 1, int PageSize = 20, string? Search = null, Guid? PropertyId = null, Guid? FloorId = null, UnitType? Type = null,
    PhysicalStatus? PhysicalStatus = null, AvailabilityStatus? AvailabilityStatus = null, CommercialStatus? CommercialStatus = null,
    PublicationStatus? PublicationStatus = null) : IPagedQuery, IQuery<BaseResponse<PaginatedResult<UnitListItemDto>>>;
