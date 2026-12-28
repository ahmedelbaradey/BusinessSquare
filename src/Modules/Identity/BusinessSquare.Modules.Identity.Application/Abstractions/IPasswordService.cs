namespace BusinessSquare.Modules.Identity.Application.Abstractions;

public interface IPasswordService
{
    Task ChangeAsync(Guid userId, string currentPassword, string newPassword, CancellationToken ct);
}
