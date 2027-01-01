using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.Modules.Inventory.Domain;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Inventory.Application.Features.Units.Dtos;

public sealed record UnitDto(
    Guid Id, string Code, UnitType Type, IReadOnlyList<DeliveryLevel> DeliveryLevels, decimal AreaSqm, int? Capacity, string? NameAr, string? NameEn, string? DescriptionAr, string? DescriptionEn,
    Guid OperatorOrganizationId, Guid PropertyId, Guid BuildingId, Guid FloorId, FloorLabel? Location,
    PhysicalStatus PhysicalStatus, AvailabilityStatus AvailabilityStatus, CommercialStatus CommercialStatus, PublicationStatus PublicationStatus, UnitLabel Label,
    string? BlockReason, DateOnly? BlockedUntil,
    UnitNextStatusesDto? Next, IReadOnlyList<UnitMediaDto> Media, DateTimeOffset CreatedAt, DateTimeOffset? UpdatedAt, uint Version);
