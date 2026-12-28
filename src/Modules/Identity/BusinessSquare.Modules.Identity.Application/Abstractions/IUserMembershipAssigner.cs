namespace BusinessSquare.Modules.Identity.Application.Abstractions;

public interface IUserMembershipAssigner
{
    Task SetAsync(Guid userId, IReadOnlyCollection<Guid> organizationIds, CancellationToken ct);
}
