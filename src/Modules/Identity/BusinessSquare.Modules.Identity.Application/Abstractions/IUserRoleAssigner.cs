namespace BusinessSquare.Modules.Identity.Application.Abstractions;

public interface IUserRoleAssigner
{
    /// <summary>Replaces the user's roles that belong to no organization.</summary>
    Task SetAsync(Guid userId, IReadOnlyCollection<string> roles, CancellationToken ct);
}
