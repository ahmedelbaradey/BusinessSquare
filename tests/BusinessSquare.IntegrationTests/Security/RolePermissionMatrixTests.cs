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
    private const string Everything =
        "Dashboard.View Organizations.View Organizations.Manage Properties.View Properties.Create Properties.Edit Properties.Delete " +
        "Units.View Units.Create Units.Edit Units.Delete Units.Publish Owners.View Owners.Manage Agreements.View Agreements.Manage Tenants.View Tenants.Manage";

    [Theory]
    [InlineData("SuperAdmin", Everything + " " + Policies.SuperAdminOnly)]
    [InlineData("Management", Everything)]
    [InlineData("BranchManager",
        "Dashboard.View Organizations.View Properties.View Properties.Edit Units.View Units.Create Units.Edit Units.Publish Owners.View Tenants.View Tenants.Manage")]
    [InlineData("LeasingEmployee", "Dashboard.View Organizations.View Properties.View Units.View Units.Edit Units.Publish Tenants.View Tenants.Manage")]
    [InlineData("Finance", "Dashboard.View Organizations.View Properties.View Units.View Owners.View Agreements.View Tenants.View")]
    [InlineData("Operations", "Dashboard.View Organizations.View Properties.View Properties.Edit Units.View Units.Edit")]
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
