namespace BusinessSquare.Shared.Contracts;

/// <summary>Implemented by Identity.</summary>
public interface IUserDirectory
{
    Task<bool> ExistsAsync(Guid userId, CancellationToken ct);
    Task<IReadOnlyList<Guid>> GetOrganizationMembershipsAsync(Guid userId, CancellationToken ct);
}
