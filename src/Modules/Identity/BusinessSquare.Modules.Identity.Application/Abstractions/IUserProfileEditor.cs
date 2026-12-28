using BusinessSquare.Modules.Identity.Application.Features.Users.Commands.UpdateUser;

namespace BusinessSquare.Modules.Identity.Application.Abstractions;

public interface IUserProfileEditor
{
    Task UpdateAsync(UpdateUserCommand command, CancellationToken ct);
}
