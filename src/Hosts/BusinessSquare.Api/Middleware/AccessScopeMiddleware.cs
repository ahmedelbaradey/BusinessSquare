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
            var needed = EndpointPermissions.Of(context.GetEndpoint());
            // A super admin who also works somewhere, for example in Finance, has that role's permissions only there.
            if (currentUser.IsInRole(SystemRoles.SuperAdmin) && needed.All(Permissions.OfSuperAdmin.Contains)) scope.GrantUnrestricted();
            else scope.Grant(await organizations.ResolveAsync(userId, needed, ct), await tenants.GetTenantMembershipsAsync(userId, ct));
        }
        await next(context);
    }
}
