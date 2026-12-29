namespace BusinessSquare.Shared.Contracts;

/// <summary>Implemented by Ownership.</summary>
public interface IAgreementDirectory
{
    /// <summary>
    /// Whether an agreement that has not been terminated covers exactly this property, building, floor or unit, regardless of the
    /// caller's scope. Guards deletes: hold the property's structure lock while asking.
    /// </summary>
    Task<bool> AnyCoversAsync(Guid placeId, CancellationToken ct);

    /// <summary>
    /// The places covered by an active agreement on a day, and whether we only let them for their owner (Fill). When a place and
    /// something inside it both have an agreement, the one for the smaller place counts for that place.
    /// </summary>
    Task<IReadOnlyDictionary<Guid, bool>> GetFillByPlaceAsync(DateOnly day, CancellationToken ct);
}
