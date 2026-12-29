using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Modules.Identity.Application.Abstractions;
using BusinessSquare.Modules.Identity.Application.Features.Account.Dtos;
using BusinessSquare.Modules.Identity.Infrastructure.Persistence;
using BusinessSquare.Shared.Contracts;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Identity.Infrastructure.Services.Authentication;

internal sealed class AccountProfileReader(IdentityModuleDbContext db, UserGrantsReader grants) : IAccountProfileReader
{
    public async Task<MeResponse> GetAsync(Guid userId, CancellationToken ct)
    {
        var user = await db.Users.AsNoTracking().SingleOrDefaultAsync(x => x.Id == userId, ct)
            ?? throw new NotFoundException(UserErrorCodes.NotFound);
        var (roles, permissions) = await grants.GetAsync(userId, ct);
        var isSuperAdmin = roles.Contains(SystemRoles.SuperAdmin);
        return new MeResponse(user.Id, user.FullName, user.Email!, user.PreferredLanguage, isSuperAdmin,
            roles, permissions, isSuperAdmin ? Permissions.OfSuperAdmin : [], await grants.GetByOrganizationAsync(userId, ct));
    }
}
