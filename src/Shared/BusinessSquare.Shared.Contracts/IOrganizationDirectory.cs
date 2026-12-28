namespace BusinessSquare.Shared.Contracts;

/// <summary>Implemented by Organizations.</summary>
public interface IOrganizationDirectory
{
    /// <summary>The given organizations plus every branch beneath them, active ones only. Ignores the caller's scope.</summary>
    Task<IReadOnlyList<Guid>> ExpandToBranchesAsync(IReadOnlyCollection<Guid> organizationIds, CancellationToken ct);
    Task<bool> IsActiveAsync(Guid organizationId, CancellationToken ct);
    Task<IReadOnlyDictionary<Guid, LocalizedName>> GetNamesAsync(IReadOnlyCollection<Guid> organizationIds, CancellationToken ct);
}
