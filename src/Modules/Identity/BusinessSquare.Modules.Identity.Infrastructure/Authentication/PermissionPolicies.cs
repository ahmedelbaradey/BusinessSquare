using BusinessSquare.BuildingBlocks.Infrastructure;
using BusinessSquare.Modules.Identity.Domain;
using BusinessSquare.Shared.Contracts;
using Microsoft.AspNetCore.Authorization;

namespace BusinessSquare.Modules.Identity.Infrastructure.Authentication;

internal static class PermissionPolicies
{
    public static void Register(AuthorizationOptions options)
    {
        // Every endpoint requires a signed-in user unless it opts out with [AllowAnonymous].
        options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
        options.AddPolicy(Policies.SuperAdminOnly, policy => policy.RequireRole(SystemRoles.SuperAdmin));
        foreach (var permission in Permissions.All)
            options.AddPolicy(permission, policy => policy.RequireClaim(TokenClaims.Permission, permission));
    }
}
