using BusinessSquare.Modules.Identity.Application.Abstractions;
using BusinessSquare.Modules.Identity.Application.Features.Roles.Dtos;
using BusinessSquare.Modules.Identity.Infrastructure.Persistence;
using BusinessSquare.Shared.Contracts;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Identity.Infrastructure.Services.Roles;

internal sealed class RoleReader(IdentityModuleDbContext db) : IRoleReader
{
    public async Task<IReadOnlyList<RoleDto>> ListAsync(CancellationToken ct) =>
        await db.Roles.OrderBy(x => x.Name).Select(x => new RoleDto(x.Id, x.Name!, x.IsSystem, !SystemRoles.WithoutOrganization.Contains(x.Name!),
            db.RoleClaims.Where(c => c.RoleId == x.Id).Select(c => c.ClaimValue!).ToList())).ToListAsync(ct);
}
