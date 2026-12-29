using System.Text.RegularExpressions;
using BusinessSquare.Shared.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace BusinessSquare.IntegrationTests.Security;

/// <summary>
/// Every role against every endpoint. The table is written out here on purpose instead of being read from the code:
/// granting a role more than this has to be a decision, not an accident.
/// </summary>
public class RolePermissionMatrixTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    [Theory]
    [InlineData("SuperAdmin",
        "Dashboard.View Organizations.View Organizations.Manage Properties.View Properties.Create Properties.Edit Properties.Delete " +
        "Units.View Units.Create Units.Edit Units.Delete Units.Publish Units.ChangeCondition Units.ChangeAvailability Owners.View Agreements.View Tenants.View Leads.View Viewings.View PortalUsers.View PortalUsers.Manage Users.View " + Policies.SuperAdminOnly)]
    [InlineData("Management",
        "Dashboard.View Organizations.View Organizations.Manage Properties.View Units.View Owners.View Agreements.View Agreements.Approve Tenants.View Leads.View Viewings.View PortalUsers.View Users.View")]
    [InlineData("BranchManager",
        "Dashboard.View Organizations.View Properties.View Properties.Edit Units.View Units.Edit Units.Publish Units.ChangeAvailability Owners.View Tenants.View Viewings.View Viewings.Manage PortalUsers.View PortalUsers.Manage")]
    [InlineData("LeasingManager",
        "Dashboard.View Organizations.View Properties.View Properties.Edit Units.View Units.Edit Units.Publish Units.ChangeAvailability Owners.View Owners.Manage Tenants.View Tenants.Manage Leads.View Leads.Manage Viewings.View Viewings.Manage")]
    [InlineData("Sales", "Organizations.View Leads.ViewOwn Viewings.ManageOwn")]
    [InlineData("OperationsManager", "Dashboard.View Organizations.View Properties.View Properties.Edit Units.View Units.Edit Units.ChangeCondition Owners.View Tenants.View")]
    [InlineData("Finance", "Dashboard.View Organizations.View Owners.View Owners.Manage Agreements.View Agreements.Manage Tenants.View Tenants.Manage")]
    [InlineData("CustomerService",
        "Dashboard.View Organizations.View Properties.View Units.View Owners.View Owners.Manage Tenants.View Tenants.Manage Leads.View Viewings.View Viewings.Manage PortalUsers.View PortalUsers.Manage")]
    [InlineData("Owner", "")]
    [InlineData("TenantAdministrator", "")]
    [InlineData("TenantEmployee", "")]
    public async Task A_role_reaches_exactly_the_endpoints_it_should(string role, string granted)
    {
        var allowed = granted.Split(' ').ToHashSet();
        var (client, _, _) = await api.NewUserAsync(role);
        var (wrong, tried) = (new List<string>(), 0);
        foreach (var endpoint in api.Services.GetRequiredService<EndpointDataSource>().Endpoints.OfType<RouteEndpoint>())
        {
            var policies = endpoint.Metadata.GetOrderedMetadata<IAuthorizeData>().Select(x => x.Policy).OfType<string>().ToList();
            if (policies.Count == 0) continue;
            tried++;
            var method = endpoint.Metadata.GetMetadata<HttpMethodMetadata>()!.HttpMethods[0];
            var path = "/" + Regex.Replace(endpoint.RoutePattern.RawText!.TrimStart('/'), @"\{[^}]+\}", _ => Guid.NewGuid().ToString());
            using var response = await client.Http.SendAsync(new HttpRequestMessage(new HttpMethod(method), path));
            var (refused, shouldRefuse) = ((int)response.StatusCode == 403, !policies.All(allowed.Contains));
            if (refused != shouldRefuse) wrong.Add($"{method} {path} answered {(int)response.StatusCode}, needs {string.Join('+', policies)}");
        }
        Assert.Empty(wrong);
        Assert.True(tried > 50, $"only {tried} endpoints were tried");
    }
}
