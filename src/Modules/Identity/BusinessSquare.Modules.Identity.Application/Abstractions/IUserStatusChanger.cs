using BusinessSquare.Modules.Identity.Domain;

namespace BusinessSquare.Modules.Identity.Application.Abstractions;

public interface IUserStatusChanger
{
    Task ChangeAsync(Guid userId, AccountStatus status, string? reason, CancellationToken ct);
}
