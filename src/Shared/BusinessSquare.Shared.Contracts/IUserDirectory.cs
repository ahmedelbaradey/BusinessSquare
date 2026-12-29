namespace BusinessSquare.Shared.Contracts;

/// <summary>Implemented by Identity.</summary>
public interface IUserDirectory
{
    /// <summary>The id of the user who signs in with this email, or null.</summary>
    Task<Guid?> FindByEmailAsync(string email, CancellationToken ct);
    Task<IReadOnlyDictionary<Guid, UserProfile>> GetProfilesAsync(IReadOnlyCollection<Guid> userIds, CancellationToken ct);

    /// <summary>The organizations in which one of the user's roles includes the permission. Branches of a company are not listed.</summary>
    Task<IReadOnlyList<Guid>> GetOrganizationsWithAsync(string permission, Guid userId, CancellationToken ct);

    /// <summary>Active users with a role in one of these organizations that includes the permission.</summary>
    Task<IReadOnlyDictionary<Guid, UserProfile>> GetHoldersAsync(string permission, IReadOnlyCollection<Guid> organizationIds, CancellationToken ct);
}
