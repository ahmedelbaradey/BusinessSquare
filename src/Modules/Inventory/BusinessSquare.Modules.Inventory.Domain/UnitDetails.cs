namespace BusinessSquare.Modules.Inventory.Domain;

public sealed record UnitDetails(
    UnitType Type, decimal AreaSqm, int? Capacity, string? NameAr, string? NameEn, string? DescriptionAr, string? DescriptionEn);
