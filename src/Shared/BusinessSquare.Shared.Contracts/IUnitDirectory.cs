namespace BusinessSquare.Shared.Contracts;

/// <summary>Implemented by Inventory.</summary>
public interface IUnitDirectory
{
    /// <summary>Whether any unit exists there, regardless of the caller's scope. Guards deletes.</summary>
    Task<bool> AnyInPropertyAsync(Guid propertyId, CancellationToken ct);
    Task<bool> AnyInBuildingAsync(Guid buildingId, CancellationToken ct);
    Task<bool> AnyOnFloorAsync(Guid floorId, CancellationToken ct);
    Task<UnitCounts> CountAsync(CancellationToken ct);
    Task<IReadOnlyList<UnitPlace>> GetPlacesAsync(IReadOnlyCollection<Guid> propertyIds, CancellationToken ct);
}
