using P = BusinessSquare.Shared.Contracts.Permissions;
using System.Security.Claims;
using BusinessSquare.BuildingBlocks.Infrastructure;
using BusinessSquare.Modules.Identity.Domain;
using BusinessSquare.Shared.Contracts;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace BusinessSquare.Modules.Identity.Infrastructure.Persistence;

/// <summary>Reference data only. The first super admin comes from configuration; there are no default passwords.</summary>
internal sealed class IdentitySeeder(
    IdentityModuleDbContext db, RoleManager<Role> roles, UserManager<User> users, IConfiguration configuration, ILogger<IdentitySeeder> logger)
{
    /// <summary>
    /// Starting permissions of a role, from the access table in spec/permissions.json. Applied only when the role is first created,
    /// so later edits are kept. The super admin role is fixed and always matches this list.
    /// </summary>
    internal static readonly IReadOnlyDictionary<string, string[]> DefaultPermissions = new Dictionary<string, string[]>
    {
        [SystemRoles.SuperAdmin] = [.. P.OfSuperAdmin],
        [SystemRoles.Management] =
        [
            P.Dashboard.View, P.Organizations.View, P.Organizations.Manage, P.Properties.View, P.Units.View, P.Owners.View,
            P.Agreements.View, P.Agreements.Approve, P.Tenants.View, P.Leads.View, P.Viewings.View, P.PortalUsers.View, P.Users.View
        ],
        [SystemRoles.BranchManager] =
        [
            P.Dashboard.View, P.Organizations.View, P.Properties.View, P.Properties.Edit, P.Units.View, P.Units.Edit, P.Units.Publish, P.Units.ChangeAvailability,
            P.Owners.View, P.Tenants.View, P.Viewings.View, P.Viewings.Manage, P.PortalUsers.View, P.PortalUsers.Manage
        ],
        [SystemRoles.LeasingManager] =
        [
            P.Dashboard.View, P.Organizations.View, P.Properties.View, P.Properties.Edit, P.Units.View, P.Units.Edit, P.Units.Publish, P.Units.ChangeAvailability,
            P.Owners.View, P.Owners.Manage, P.Tenants.View, P.Tenants.Manage, P.Leads.View, P.Leads.Manage, P.Viewings.View, P.Viewings.Manage
        ],
        // Offers and commissions of their own are still to come.
        [SystemRoles.Sales] = [P.Organizations.View, P.Leads.ViewOwn, P.Viewings.ManageOwn],
        [SystemRoles.OperationsManager] =
        [
            P.Dashboard.View, P.Organizations.View, P.Properties.View, P.Properties.Edit, P.Units.View, P.Units.Edit, P.Units.ChangeCondition, P.Owners.View, P.Tenants.View
        ],
        [SystemRoles.Finance] =
        [
            P.Dashboard.View, P.Organizations.View, P.Owners.View, P.Owners.Manage, P.Agreements.View, P.Agreements.Manage, P.Tenants.View, P.Tenants.Manage
        ],
        [SystemRoles.CustomerService] =
        [
            P.Dashboard.View, P.Organizations.View, P.Properties.View, P.Units.View, P.Owners.View, P.Owners.Manage,
            P.Tenants.View, P.Tenants.Manage, P.Leads.View, P.Viewings.View, P.Viewings.Manage, P.PortalUsers.View, P.PortalUsers.Manage
        ],
        // Portal roles hold no staff permission; the portals get their own endpoints.
        [SystemRoles.Owner] = [],
        [SystemRoles.TenantAdministrator] = [],
        [SystemRoles.TenantEmployee] = []
    };

    public async Task SeedAsync(CancellationToken ct)
    {
        var known = await db.Permissions.Select(x => x.Code).ToListAsync(ct);
        db.Permissions.AddRange(P.All.Except(known).Select(code => new Permission { Code = code, Module = code.Split('.')[0] }));
        await db.SaveChangesAsync(ct);

        foreach (var (name, permissions) in DefaultPermissions)
        {
            var role = await roles.FindByNameAsync(name);
            if (role is null)
            {
                role = new Role { Name = name, IsSystem = true };
                Ensure(await roles.CreateAsync(role));
            }
            else if (name != SystemRoles.SuperAdmin) continue;

            var held = await roles.GetClaimsAsync(role);
            foreach (var claim in held.Where(x => !permissions.Contains(x.Value)))
                Ensure(await roles.RemoveClaimAsync(role, claim));
            foreach (var permission in permissions.Except(held.Select(x => x.Value)))
                Ensure(await roles.AddClaimAsync(role, new Claim(TokenClaims.Permission, permission)));
        }

        await SeedAdminAsync();
    }

    private async Task SeedAdminAsync()
    {
        if ((await users.GetUsersInRoleAsync(SystemRoles.SuperAdmin)).Count > 0) return;

        var email = configuration["AdminSeed:Email"];
        var password = configuration["AdminSeed:Password"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning("No super admin exists and AdminSeed is not configured; nobody can sign in yet");
            return;
        }

        var admin = new User { UserName = email, Email = email, EmailConfirmed = true, FullName = "Administrator" };
        Ensure(await users.CreateAsync(admin, password));
        Ensure(await users.AddToRoleAsync(admin, SystemRoles.SuperAdmin));
        logger.LogInformation("Created the initial super admin {UserId}", admin.Id);
    }

    private static void Ensure(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException("Identity seeding failed: " + string.Join(", ", result.Errors.Select(x => x.Code)));
    }
}
