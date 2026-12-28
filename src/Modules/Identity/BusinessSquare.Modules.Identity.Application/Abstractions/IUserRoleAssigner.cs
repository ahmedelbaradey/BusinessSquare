namespace BusinessSquare.Modules.Identity.Application.Abstractions;

public interface IUserRoleAssigner
{
    Task SetAsync(Guid userId, IReadOnlyCollection<string> roles, CancellationToken ct);
}
