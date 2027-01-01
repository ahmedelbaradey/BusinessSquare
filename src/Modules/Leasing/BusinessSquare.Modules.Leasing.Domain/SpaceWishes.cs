using BusinessSquare.BuildingBlocks.Domain;

namespace BusinessSquare.Modules.Leasing.Domain;

/// <summary>The space someone looks for when they ask for no unit in particular (R55). Nothing in it is required.</summary>
/// <param name="City">Null for any location.</param>
public sealed record SpaceWishes(string? City, decimal? AreaSqm, DeliveryLevel? DeliveryLevel);
