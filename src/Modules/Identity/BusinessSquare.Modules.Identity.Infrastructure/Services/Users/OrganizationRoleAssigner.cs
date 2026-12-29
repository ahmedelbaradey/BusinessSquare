using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Modules.Identity.Application.Abstractions;
using BusinessSquare.Modules.Identity.Application.Features.Users.Dtos;
using BusinessSquare.Modules.Identity.Domain;
using BusinessSquare.Modules.Identity.Infrastructure.Persistence;
using BusinessSquare.Modules.Identity.Infrastructure.Services.Roles;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Identity.Infrastructure.Services.Users;

internal sealed class OrganizationRoleAssigner(IdentityModuleDbContext db, RoleFinder finder, UserAuditTrail audit) : IOrganizationRoleAssigner
{
    public async Task SetAsync(Guid userId, IReadOnlyCollection<RolesInOrganization> organizationRoles, CancellationToken ct)
    {
        if (!await db.Users.AnyAsync(x => x.Id == userId, ct)) throw new NotFoundException(UserErrorCodes.NotFound);

        var roles = await finder.FindAsync(organizationRoles.SelectMany(x => x.Roles), heldInOrganization: true, ct);
        var wanted = organizationRoles.SelectMany(x => x.Roles, (x, name) => (x.OrganizationId, RoleId: roles[name].Id)).ToHashSet();
        var current = await db.OrganizationRoles.Where(x => x.UserId == userId).ToListAsync(ct);
        var removed = current.Where(x => !wanted.Contains((x.OrganizationId, x.RoleId))).ToList();
        var added = wanted.Except(current.Select(x => (x.OrganizationId, x.RoleId)))
            .Select(x => new OrganizationRole { UserId = userId, OrganizationId = x.OrganizationId, RoleId = x.RoleId }).ToList();
        db.OrganizationRoles.RemoveRange(removed);
        db.OrganizationRoles.AddRange(added);

        foreach (var organization in removed.Concat(added).Select(x => x.OrganizationId).Distinct())
        {
            var held = organizationRoles.Where(x => x.OrganizationId == organization).SelectMany(x => x.Roles).Distinct();
            audit.RecordAdministration(userId, "OrganizationRolesChanged", $"{organization}: {string.Join(", ", held)}");
        }
    }
}
