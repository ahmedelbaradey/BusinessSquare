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
            x.UserRoles.Select(r => r.Role.Name!).ToList(), x.Memberships.Select(m => m.OrganizationId).ToList(), x.CreatedAt)).ToPageAsync(query, ct);
    }

    public async Task<UserDetailsDto> GetAsync(Guid id, CancellationToken ct) =>
        await db.Users.AsNoTracking().Where(x => x.Id == id).Select(x => new UserDetailsDto(
            x.Id, x.FullName, x.Email!, x.PhoneNumber, x.PreferredLanguage, x.AccountStatus, x.LastStatusReason,
            x.UserRoles.Select(r => r.Role.Name!).ToList(), x.Memberships.Select(m => new UserOrganizationDto(m.OrganizationId, null)).ToList(), x.CreatedAt))
            .SingleOrDefaultAsync(ct) ?? throw new NotFoundException(UserErrorCodes.NotFound);
}
