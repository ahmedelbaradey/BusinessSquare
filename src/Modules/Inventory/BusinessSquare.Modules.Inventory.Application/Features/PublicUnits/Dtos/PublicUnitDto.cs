using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.Modules.Inventory.Domain;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Inventory.Application.Features.PublicUnits.Dtos;

/// <summary>All that a visitor may know about a unit. What it costs us, who owns it and what we think of it stay out (R42).</summary>
public sealed record PublicUnitDto(
    Guid Id, string Code, UnitType Type, IReadOnlyList<DeliveryLevel> DeliveryLevels, decimal AreaSqm, int? Capacity, string? NameAr, string? NameEn, string? DescriptionAr, string? DescriptionEn,
    Guid PropertyId, PublicProperty? Property, Guid FloorId, FloorLabel? Location, IReadOnlyList<PublicUnitFileDto> Files);
