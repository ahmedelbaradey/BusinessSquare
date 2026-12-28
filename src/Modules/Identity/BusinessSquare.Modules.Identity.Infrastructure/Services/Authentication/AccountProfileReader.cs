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
        var user = await db.Users.AsNoTracking().Include(x => x.Memberships).SingleOrDefaultAsync(x => x.Id == userId, ct)
            ?? throw new NotFoundException(UserErrorCodes.NotFound);
        var (roles, permissions) = await grants.GetAsync(userId, ct);
        return new MeResponse(user.Id, user.FullName, user.Email!, user.PreferredLanguage, roles.Contains(SystemRoles.SuperAdmin),
            roles, permissions, user.Memberships.Select(x => x.OrganizationId).ToList());
    }
}
