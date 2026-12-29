using BusinessSquare.IntegrationTests;
using Xunit;
using Xunit.Abstractions;

namespace BusinessSquare.EndToEndTests.Journeys;

public class WorkingHereTests(TestedSystem system, ITestOutputHelper output) : Journey(system, output)
{
    [Fact]
    public async Task An_employee_is_hired_moves_branch_is_promoted_and_leaves()
    {
        var company = await OpenCompanyAsync();
        var (giza, cairo) = (await OpenBranchAsync(company, "GIZA"), await OpenBranchAsync(company, "CAIRO"));
        var (gizaTower, cairoTower) = (await AddPropertyAsync(Admin, giza, $"G-{Run}"), await AddPropertyAsync(Admin, cairo, $"C-{Run}"));

        Step("Hired in Giza, they see Giza's property only");
        var sara = await HireAsync("Operations", giza);
        Is(200, await sara.Api.GetAsync($"properties/{gizaTower}"));
        Is(404, await sara.Api.GetAsync($"properties/{cairoTower}"));

        Step("They change their password; the phone they left signed in is signed out");
        var phone = await System.SignInAsync(sara.Email, sara.Password);
        const string password = "My-0wn-Passw0rd";
        Refused("auth.wrong_password", await sara.Api.PostAsync("auth/change-password", new { currentPassword = "guess", newPassword = password }));
        Is(200, await sara.Api.PostAsync("auth/change-password", new { currentPassword = sara.Password, newPassword = password }));
        Is(401, await phone.GetAsync("auth/me"));

        Step("They move to Cairo, sign in again and no longer see Giza");
        Is(200, await Admin.PutAsync($"users/{sara.Id}/roles", RoleChoice.Only("Operations", cairo)));
        Is(401, await sara.Api.GetAsync("auth/me"));
        var moved = await System.SignInAsync(sara.Email, password);
        Is(404, await moved.GetAsync($"properties/{gizaTower}"));
        Is(200, await moved.GetAsync($"properties/{cairoTower}"));

        Step("Promoted to manager of Cairo, with Finance in Giza, they add units in Cairo and only look at Giza");
        Is(200, await Admin.PutAsync($"users/{sara.Id}/roles", RoleChoice.Only(RoleChoice.In(cairo, "BranchManager"), RoleChoice.In(giza, "Finance"))));
        var promoted = await System.SignInAsync(sara.Email, password);
        await AddUnitAsync(promoted, await AddFloorAsync(Admin, cairoTower), "101");
        var gizaFloor = await AddFloorAsync(Admin, gizaTower);
        Is(200, await promoted.GetAsync($"properties/{gizaTower}"));
        Refused("floor.not_found", await promoted.PostAsync("units", new { floorId = gizaFloor, code = "101", details = new { type = "PrivateOffice", areaSqm = 40 } }));

        Step("The access token is renewed during a long day");
        var renewed = await System.Anonymous().PostAsync("auth/refresh", new { refreshToken = promoted.RefreshToken });
        Is(200, renewed);
        promoted.UseToken(renewed.Data.GetProperty("accessToken").GetString()!);
        Is(200, await promoted.GetAsync("units"));

        Step("They leave: signed out everywhere, and unable to come back");
        Is(200, await Admin.PutAsync($"users/{sara.Id}/status", new { status = "Suspended", reason = "Left the company" }));
        Is(401, await promoted.GetAsync("units"));
        Refused("auth.invalid_credentials", await System.TrySignInAsync(System.Anonymous(), sara.Email, password));
    }

    [Fact]
    public async Task Two_companies_work_side_by_side_without_noticing_each_other()
    {
        Step("Two companies use the same codes for their own things");
        var (one, two) = (await OpenCompanyAsync("ONE"), await OpenCompanyAsync("TWO"));
        var (mona, karim) = (await HireAsync("Management", one), await HireAsync("Management", two));
        var units = new Dictionary<ApiClient, Guid>();
        foreach (var (manager, company) in new[] { (mona, one), (karim, two) })
        {
            var property = await AddPropertyAsync(manager.Api, company, "SAME");
            units[manager.Api] = await AddUnitAsync(manager.Api, await AddFloorAsync(manager.Api, property), "101");
        }

        Step("Each sees one of everything");
        foreach (var manager in new[] { mona, karim })
        foreach (var list in new[] { "organizations", "properties", "units" })
            Assert.Equal(1, (await manager.Api.GetAsync(list)).Total);

        Step("Knowing the other one's id does not help");
        Is(404, await karim.Api.GetAsync($"units/{units[mona.Api]}"));
        Is(404, await karim.Api.DeleteAsync($"units/{units[mona.Api]}"));
        Is(404, await karim.Api.PostAsync("properties", new { operatorOrganizationId = one, code = "X", operatingModel = "CompanyOwned", details = new { nameAr = "x", nameEn = "x", governorate = "x", city = "x", addressAr = "x", addressEn = "x" } }));
        Is(200, await mona.Api.GetAsync($"units/{units[mona.Api]}"));
    }
}
