namespace BusinessSquare.Shared.Contracts;

/// <summary>A building and its floors, by name only.</summary>
public sealed record BuildingPlace(Guid Id, Guid PropertyId, LocalizedName Name, IReadOnlyList<FloorPlace> Floors);
