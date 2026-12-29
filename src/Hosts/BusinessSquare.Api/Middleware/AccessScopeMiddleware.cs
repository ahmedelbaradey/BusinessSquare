using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Infrastructure;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Api.Middleware;

/// <summary>
/// Works out which organizations' and tenants' records the signed-in user may reach with this request, from the database, every time.
/// Taking a role away therefore takes effect on the next request, whatever the token says.
/// </summary>
internal sealed class AccessScopeMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(
        HttpContext context, AccessScope scope, ICurrentUserService currentUser, OrganizationScopeResolver organizations, ITenantMembershipDirectory tenants)
    {
        if (context.User.Identity?.IsAuthenticated == true && currentUser.UserId is { } userId)
        {
            var ct = context.RequestAborted;
            if (currentUser.IsInRole(SystemRoles.SuperAdmin)) scope.GrantUnrestricted();
            else scope.Grant(await organizations.ResolveAsync(userId, context.GetEndpoint(), ct), await tenants.GetTenantMembershipsAsync(userId, ct));
        }
        await next(context);
    }
}
