namespace BusinessSquare.Shared.Contracts;

/// <summary>Implemented by Property. Results are limited to what the caller may access.</summary>
public interface IPropertyDirectory
{
    Task<PropertySummary?> FindPropertyAsync(Guid propertyId, CancellationToken ct);
    Task<FloorLocation?> FindFloorAsync(Guid floorId, CancellationToken ct);
    Task<IReadOnlyDictionary<Guid, FloorLabel>> GetFloorLabelsAsync(IReadOnlyCollection<Guid> floorIds, CancellationToken ct);
    Task<PropertyCounts> CountAsync(CancellationToken ct);
    Task<IReadOnlyList<BuildingPlace>> GetBuildingsAsync(IReadOnlyCollection<Guid> propertyIds, CancellationToken ct);
    Task<IReadOnlyDictionary<Guid, LocalizedName>> GetNamesAsync(IReadOnlyCollection<Guid> propertyIds, CancellationToken ct);
}
