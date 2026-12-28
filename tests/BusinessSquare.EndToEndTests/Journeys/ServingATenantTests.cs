using Xunit;
using Xunit.Abstractions;

namespace BusinessSquare.EndToEndTests.Journeys;

public class ServingATenantTests(TestedSystem system, ITestOutputHelper output) : Journey(system, output)
{
    [Fact]
    public async Task A_tenant_company_is_registered_gets_members_and_is_suspended()
    {
        Step("Leasing registers a company that rents space");
        var company = await OpenCompanyAsync();
        var leasing = await HireAsync("LeasingEmployee", company);
        var tenant = await leasing.Api.CreateAsync("tenants", new { servicingOrganizationId = company, nameAr = "شركة ناشئة", nameEn = $"Startup {Run}", contactEmail = "hello@startup.example" });
        Assert.Equal(1, (await leasing.Api.GetAsync($"tenants?search={Run}")).Total);

        Step("Its administrator and an employee get accounts and are added once each");
        var (administrator, employee) = (await HireAsync("TenantAdministrator"), await HireAsync("TenantEmployee"));
        Is(200, await leasing.Api.PostAsync($"tenants/{tenant}/members", new { email = administrator.Email, role = "Administrator" }));
        Is(200, await leasing.Api.PostAsync($"tenants/{tenant}/members", new { email = employee.Email, role = "Employee" }));
        Refused("tenant.already_member", await leasing.Api.PostAsync($"tenants/{tenant}/members", new { email = employee.Email, role = "Employee" }));
        Refused("user.not_found", await leasing.Api.PostAsync($"tenants/{tenant}/members", new { email = "nobody@e2e.local", role = "Employee" }));

        Step("They can sign in, but see nothing meant for staff");
        Is(200, await administrator.Api.GetAsync("auth/me"));
        foreach (var path in new[] { $"tenants/{tenant}", "tenants", "units", "owners", "dashboard/summary", "users" }) Is(403, await administrator.Api.GetAsync(path));

        Step("The employee leaves, and the tenant is suspended");
        Is(200, await leasing.Api.DeleteAsync($"tenants/{tenant}/members/{employee.Id}"));
        var version = (await leasing.Api.GetAsync($"tenants/{tenant}")).Version;
        Is(200, await leasing.Api.PutAsync($"tenants/{tenant}", new { nameAr = "شركة ناشئة", nameEn = $"Startup {Run}", status = "Suspended", version }));
        var after = (await leasing.Api.GetAsync($"tenants/{tenant}")).Data;
        Assert.Equal(("Suspended", 1), (after.GetProperty("status").GetString(), after.GetProperty("members").GetArrayLength()));
    }
}
