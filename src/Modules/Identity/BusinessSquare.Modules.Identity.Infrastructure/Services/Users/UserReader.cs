using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Identity.Application.Abstractions;
using BusinessSquare.Modules.Identity.Application.Features.Users.Dtos;
using BusinessSquare.Modules.Identity.Application.Features.Users.Queries.ListUsers;
using BusinessSquare.Modules.Identity.Domain;
using BusinessSquare.Modules.Identity.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Identity.Infrastructure.Services.Users;

internal sealed class UserReader(IdentityModuleDbContext db) : IUserReader
{
    public async Task<PaginatedResult<UserDto>> ListAsync(ListUsersQuery query, CancellationToken ct)
    {
        var source = db.Users.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var pattern = query.Search.ToLikePattern();
            source = source.Where(x => EF.Functions.ILike(x.FullName, pattern, QueryExtensions.LikeEscape) || EF.Functions.ILike(x.Email!, pattern, QueryExtensions.LikeEscape));
        }
        return await source.OrderBy(x => x.FullName).ThenBy(x => x.Id).Select(x => new UserDto(
            x.Id, x.FullName, x.Email!, x.PhoneNumber, x.PreferredLanguage, x.AccountStatus,
            db.Roles.Where(r => x.UserRoles.Any(u => u.RoleId == r.Id) || x.OrganizationRoles.Any(o => o.RoleId == r.Id)).OrderBy(r => r.Name).Select(r => r.Name!).ToList(),
            x.CreatedAt)).ToPageAsync(query, ct);
    }

    public async Task<UserDetailsDto> GetAsync(Guid id, CancellationToken ct)
    {
        var user = await db.Users.AsNoTracking().Include(x => x.UserRoles).ThenInclude(x => x.Role).Include(x => x.OrganizationRoles).ThenInclude(x => x.Role)
            .SingleOrDefaultAsync(x => x.Id == id, ct) ?? throw new NotFoundException(UserErrorCodes.NotFound);
        var organizationRoles = user.OrganizationRoles.GroupBy(x => x.OrganizationId, x => x.Role.Name!)
            .Select(x => new OrganizationRolesDto(x.Key, null, [.. x.Order()]));
        return new UserDetailsDto(
            user.Id, user.FullName, user.Email!, user.PhoneNumber, user.PreferredLanguage, user.AccountStatus, user.LastStatusReason,
            [.. user.UserRoles.Select(x => x.Role.Name!).Order()], [.. organizationRoles], user.CreatedAt);
    }
}
