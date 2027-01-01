namespace BusinessSquare.Shared.Contracts;

/// <summary>Implemented by Organizations.</summary>
public interface IOrganizationDirectory
{
    /// <summary>For each given organization: itself and every branch beneath it, active ones only. Ignores the caller's scope.</summary>
    Task<ILookup<Guid, Guid>> ExpandToBranchesAsync(IReadOnlyCollection<Guid> organizationIds, CancellationToken ct);
    /// <summary>The organization and the company it is a branch of: wherever a role covers it. Ignores the caller's scope.</summary>
    Task<IReadOnlyList<Guid>> GetWithCompanyAsync(Guid organizationId, CancellationToken ct);
    /// <summary>
    /// The active company with this code. Without a code, or when no company has it, the active company that was added first.
    /// Null when there is none. Ignores the caller's scope.
    /// </summary>
    Task<Guid?> FindCompanyAsync(string? code, CancellationToken ct);
    Task<bool> IsActiveAsync(Guid organizationId, CancellationToken ct);
    Task<IReadOnlyDictionary<Guid, LocalizedName>> GetNamesAsync(IReadOnlyCollection<Guid> organizationIds, CancellationToken ct);
}
