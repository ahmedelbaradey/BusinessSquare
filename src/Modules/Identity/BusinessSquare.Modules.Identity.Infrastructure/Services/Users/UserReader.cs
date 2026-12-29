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

/// <summary>Super admins see everybody. Others see the people who work where they do, and only the roles those people hold there.</summary>
internal sealed class UserReader(IdentityModuleDbContext db, IAccessScope scope) : IUserReader
{
    public async Task<PaginatedResult<UserDto>> ListAsync(ListUsersQuery query, CancellationToken ct)
    {
        var source = VisibleUsers();
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var pattern = query.Search.ToLikePattern();
            source = source.Where(x => EF.Functions.ILike(x.FullName, pattern, QueryExtensions.LikeEscape) || EF.Functions.ILike(x.Email!, pattern, QueryExtensions.LikeEscape));
        }
        var (everything, places) = (scope.IsUnrestricted, scope.OrganizationIds);
        return await source.OrderBy(x => x.FullName).ThenBy(x => x.Id).Select(x => new UserDto(
            x.Id, x.FullName, x.Email!, x.PhoneNumber, x.PreferredLanguage, x.AccountStatus,
            db.Roles.Where(r => (everything && x.UserRoles.Any(u => u.RoleId == r.Id))
                || x.OrganizationRoles.Any(o => o.RoleId == r.Id && (everything || places.Contains(o.OrganizationId)))).OrderBy(r => r.Name).Select(r => r.Name!).ToList(),
            x.CreatedAt)).ToPageAsync(query, ct);
    }

    public async Task<UserDetailsDto> GetAsync(Guid id, CancellationToken ct)
    {
        var user = await VisibleUsers().Include(x => x.UserRoles).ThenInclude(x => x.Role).Include(x => x.OrganizationRoles).ThenInclude(x => x.Role)
            .SingleOrDefaultAsync(x => x.Id == id, ct) ?? throw new NotFoundException(UserErrorCodes.NotFound);
        var organizationRoles = user.OrganizationRoles.Where(x => scope.CanAccessOrganization(x.OrganizationId)).GroupBy(x => x.OrganizationId, x => x.Role.Name!)
            .Select(x => new OrganizationRolesDto(x.Key, null, [.. x.Order()]));
        return new UserDetailsDto(
            user.Id, user.FullName, user.Email!, user.PhoneNumber, user.PreferredLanguage, user.AccountStatus, user.LastStatusReason,
            scope.IsUnrestricted ? [.. user.UserRoles.Select(x => x.Role.Name!).Order()] : [], [.. organizationRoles], user.CreatedAt);
    }

    private IQueryable<User> VisibleUsers()
    {
        var places = scope.OrganizationIds;
        return scope.IsUnrestricted ? db.Users.AsNoTracking() : db.Users.AsNoTracking().Where(x => x.OrganizationRoles.Any(o => places.Contains(o.OrganizationId)));
    }
}
