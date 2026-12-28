using BusinessSquare.Modules.Identity.Application.Features.Roles.Dtos;

namespace BusinessSquare.Modules.Identity.Application.Abstractions;

public interface IRoleReader
{
    Task<IReadOnlyList<RoleDto>> ListAsync(CancellationToken ct);
}
