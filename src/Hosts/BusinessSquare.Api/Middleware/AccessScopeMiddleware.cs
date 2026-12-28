using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Infrastructure;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Api.Middleware;

/// <summary>
/// Works out which organizations and tenants the signed-in user may see, from the database, on every request.
/// Removing a membership therefore takes effect on the next request, whatever the token says.
/// </summary>
internal sealed class AccessScopeMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(
        HttpContext context, AccessScope scope, ICurrentUserService currentUser, IUserDirectory users,
        IOrganizationDirectory organizations, ITenantMembershipDirectory tenants)
    {
        if (context.User.Identity?.IsAuthenticated == true && currentUser.UserId is { } userId)
        {
            if (currentUser.IsInRole(SystemRoles.SuperAdmin))
            {
                scope.GrantUnrestricted();
            }
            else
            {
                var ct = context.RequestAborted;
                var memberships = await users.GetOrganizationMembershipsAsync(userId, ct);
                scope.Grant(
                    memberships.Count == 0 ? [] : await organizations.ExpandToBranchesAsync(memberships, ct),
                    await tenants.GetTenantMembershipsAsync(userId, ct));
            }
        }
        await next(context);
    }
}
