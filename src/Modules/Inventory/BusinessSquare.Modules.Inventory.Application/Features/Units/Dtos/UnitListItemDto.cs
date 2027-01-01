using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.Modules.Inventory.Domain;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Inventory.Application.Features.Units.Dtos;

public sealed record UnitListItemDto(
    Guid Id, string Code, UnitType Type, IReadOnlyList<DeliveryLevel> DeliveryLevels, decimal AreaSqm, int? Capacity, Guid PropertyId, Guid FloorId, FloorLabel? Location,
    PhysicalStatus PhysicalStatus, AvailabilityStatus AvailabilityStatus, CommercialStatus CommercialStatus, PublicationStatus PublicationStatus, UnitLabel Label);
