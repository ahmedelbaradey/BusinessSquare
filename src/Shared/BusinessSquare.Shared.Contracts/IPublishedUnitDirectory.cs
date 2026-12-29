namespace BusinessSquare.Shared.Contracts;

/// <summary>Implemented by Inventory. What the website shows to everyone, so it does not depend on the caller.</summary>
public interface IPublishedUnitDirectory
{
    /// <summary>Null when the unit is not on the website, whatever the reason.</summary>
    Task<PublishedUnit?> FindAsync(Guid unitId, CancellationToken ct);
}
