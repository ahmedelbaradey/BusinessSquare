using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Identity.Application.Features.Users.Dtos;
using BusinessSquare.Modules.Identity.Application.Features.Users.Queries.ListUsers;

namespace BusinessSquare.Modules.Identity.Application.Abstractions;

public interface IUserReader
{
    Task<PaginatedResult<UserDto>> ListAsync(ListUsersQuery query, CancellationToken ct);
    Task<UserDetailsDto> GetAsync(Guid id, CancellationToken ct);
}
