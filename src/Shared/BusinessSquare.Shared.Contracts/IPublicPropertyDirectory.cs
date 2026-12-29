namespace BusinessSquare.Shared.Contracts;

/// <summary>Implemented by Property. For the website, so it does not depend on the caller. Ask only about places with published units.</summary>
public interface IPublicPropertyDirectory
{
    Task<IReadOnlyDictionary<Guid, PublicProperty>> GetActiveAsync(CancellationToken ct);
    Task<FloorLabel?> FindFloorLabelAsync(Guid floorId, CancellationToken ct);
}
