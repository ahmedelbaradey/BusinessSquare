using BusinessSquare.BuildingBlocks.Domain;

namespace BusinessSquare.Modules.Inventory.Domain;

/// <param name="DeliveryLevels">All that the unit can be handed over as. None yet is fine until it is published.</param>
public sealed record UnitDetails(
    UnitType Type, decimal AreaSqm, int? Capacity, string? NameAr, string? NameEn, string? DescriptionAr, string? DescriptionEn,
    IReadOnlyList<DeliveryLevel>? DeliveryLevels = null);
