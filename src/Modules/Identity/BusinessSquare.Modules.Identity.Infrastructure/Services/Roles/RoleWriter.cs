using System.Security.Claims;
using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.BuildingBlocks.Infrastructure;
using BusinessSquare.Modules.Identity.Application.Abstractions;
using BusinessSquare.Modules.Identity.Domain;
using BusinessSquare.Modules.Identity.Infrastructure.Persistence;
using BusinessSquare.Shared.Contracts;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Identity.Infrastructure.Services.Roles;

internal sealed class RoleWriter(IdentityModuleDbContext db, RoleManager<Role> roles, UserAuditTrail audit) : IRoleWriter
{
    public async Task<Guid> CreateAsync(string name, IReadOnlyCollection<string> permissions, CancellationToken ct)
    {
        var role = new Role { Name = name };
        var result = await roles.CreateAsync(role);
        if (!result.Succeeded) throw new ConflictException(RoleErrorCodes.DuplicateName);
        await ApplyAsync(role, permissions);
        return role.Id;
    }

    public async Task SetPermissionsAsync(Guid id, IReadOnlyCollection<string> permissions, CancellationToken ct)
    {
        var role = await FindAsync(id);
        if (role.Name == SystemRoles.SuperAdmin) throw new BusinessRuleException(RoleErrorCodes.SuperAdminIsFixed);
        await ApplyAsync(role, permissions);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var role = await FindAsync(id);
        if (role.IsSystem) throw new BusinessRuleException(RoleErrorCodes.SystemRole);
        if (await db.UserRoles.AnyAsync(x => x.RoleId == id, ct) || await db.OrganizationRoles.AnyAsync(x => x.RoleId == id, ct))
            throw new BusinessRuleException(RoleErrorCodes.InUse);
        await roles.DeleteAsync(role);
        audit.RecordAdministration(null, "RoleDeleted", role.Name!);
    }

    private async Task<Role> FindAsync(Guid id) =>
        await roles.FindByIdAsync(id.ToString()) ?? throw new NotFoundException(RoleErrorCodes.NotFound);

    private async Task ApplyAsync(Role role, IReadOnlyCollection<string> permissions)
    {
        var held = await roles.GetClaimsAsync(role);
        foreach (var claim in held.Where(x => !permissions.Contains(x.Value)))
            await roles.RemoveClaimAsync(role, claim);
        foreach (var permission in permissions.Except(held.Select(x => x.Value)))
            await roles.AddClaimAsync(role, new Claim(TokenClaims.Permission, permission));
        audit.RecordAdministration(null, "RolePermissionsChanged", $"{role.Name}: {string.Join(", ", permissions)}");
    }
}
