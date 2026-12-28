using BusinessSquare.Modules.Identity.Application.Features.Users.Commands.CreateUser;

namespace BusinessSquare.Modules.Identity.Application.Abstractions;

public interface IUserCreator
{
    Task<Guid> CreateAsync(CreateUserCommand command, CancellationToken ct);
}
