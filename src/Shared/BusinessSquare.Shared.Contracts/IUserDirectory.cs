namespace BusinessSquare.Shared.Contracts;

/// <summary>Implemented by Identity.</summary>
public interface IUserDirectory
{
    /// <summary>The id of the user who signs in with this email, or null.</summary>
    Task<Guid?> FindByEmailAsync(string email, CancellationToken ct);
    Task<IReadOnlyDictionary<Guid, UserProfile>> GetProfilesAsync(IReadOnlyCollection<Guid> userIds, CancellationToken ct);
    Task<IReadOnlyList<Guid>> GetOrganizationMembershipsAsync(Guid userId, CancellationToken ct);
}
