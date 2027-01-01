using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.Modules.Inventory.Domain;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Inventory.Application.Features.PublicUnits.Dtos;

/// <param name="IsLarge">Whether it belongs with the large spaces, which have a section of their own (R54).</param>
/// <param name="PhotoId">The first image.</param>
public sealed record PublicUnitListItemDto(
    Guid Id, string Code, UnitType Type, IReadOnlyList<DeliveryLevel> DeliveryLevels, decimal AreaSqm, bool IsLarge, int? Capacity, string? NameAr, string? NameEn, Guid PropertyId, PublicProperty? Property, Guid? PhotoId);
