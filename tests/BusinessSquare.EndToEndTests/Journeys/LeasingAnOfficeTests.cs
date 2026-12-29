using Xunit;
using Xunit.Abstractions;

namespace BusinessSquare.EndToEndTests.Journeys;

public class LeasingAnOfficeTests(TestedSystem system, ITestOutputHelper output) : Journey(system, output)
{
    [Fact]
    public async Task From_an_empty_company_to_an_occupied_office_and_back_on_the_market()
    {
        Step("The super admin opens a company with a branch and hires its staff");
        var company = await OpenCompanyAsync();
        var branch = await OpenBranchAsync(company, "GIZA");
        var branchManager = await HireAsync("BranchManager", branch);
        var (operations, leasing, finance) = (await HireAsync("OperationsManager", branch), await HireAsync("LeasingManager", branch), await HireAsync("Finance", company));

        Step("The super admin registers a property for the branch; its manager may not, but describes the building");
        Is(403, await branchManager.Api.PostAsync("properties", new { }));
        var property = await AddPropertyAsync(Admin, branch, $"P-{Run}");
        var floor = await AddFloorAsync(branchManager.Api, property);

        Step("The super admin adds three offices");
        Is(403, await branchManager.Api.PostAsync("units", new { }));
        var office = await AddUnitAsync(Admin, floor, "301");
        await AddUnitAsync(Admin, floor, "302");
        await AddUnitAsync(Admin, floor, "303");
        Refused("common.duplicate", await Admin.PostAsync("units", new { floorId = floor, code = "301", details = new { type = "DayOffice", areaSqm = 10 } }));

        Step("Nobody can let an office that is not finished");
        Refused("unit.must_be_ready_first", await TryMoveAsync(leasing.Api, office, "availability", "Available"));
        Refused("unit.invalid_physical_transition", await TryMoveAsync(operations.Api, office, "physical-status", "Ready"));

        Step("Operations finishes the fit-out");
        await MoveAsync(operations.Api, office, "physical-status", "UnderFitOut");
        await MoveAsync(operations.Api, office, "physical-status", "Ready");

        Step("Leasing offers and publishes it; operations may not publish");
        await MoveAsync(leasing.Api, office, "availability", "Available");
        Refused("unit.not_marketable", await TryMoveAsync(leasing.Api, office, "publish"));
        await MoveAsync(leasing.Api, office, "commercial-status", "Offered");
        Is(403, await TryMoveAsync(operations.Api, office, "publish"));
        await MoveAsync(leasing.Api, office, "publish");
        Assert.Equal(1, (await leasing.Api.GetAsync($"units?propertyId={property}&publicationStatus=Published")).Total);

        Step("Negotiating takes it off the website by itself");
        await MoveAsync(leasing.Api, office, "commercial-status", "UnderNegotiation");
        Assert.Equal("Unpublished", (await UnitAsync(leasing.Api, office)).GetProperty("publicationStatus").GetString());

        Step("It is reserved, leased and occupied, in that order only");
        Refused("unit.must_be_reserved_first", await TryMoveAsync(leasing.Api, office, "commercial-status", "Leased"));
        await MoveAsync(leasing.Api, office, "availability", "Reserved");
        Refused("unit.must_be_leased_first", await TryMoveAsync(leasing.Api, office, "availability", "Occupied"));
        await MoveAsync(leasing.Api, office, "commercial-status", "Leased");
        await MoveAsync(leasing.Api, office, "availability", "Occupied");

        Step("Finance sees that one of three offices is occupied, but may not open the offices");
        var summary = (await finance.Api.GetAsync("dashboard/summary")).Data;
        Assert.Equal((1, 3, 1), (summary.GetProperty("totalProperties").GetInt32(), summary.GetProperty("totalUnits").GetInt32(), summary.GetProperty("occupiedUnits").GetInt32()));
        foreach (var path in new[] { "units", $"units/{office}", "properties", $"properties/{property}" }) Is(403, await finance.Api.GetAsync(path));

        Step("An occupied office cannot be deleted, renegotiated or refitted");
        Refused("unit.in_use", await Admin.DeleteAsync($"units/{office}"));
        Refused("unit.must_be_vacated_first", await TryMoveAsync(leasing.Api, office, "commercial-status", "Offered"));
        Refused("unit.must_be_unavailable_first", await TryMoveAsync(operations.Api, office, "physical-status", "UnderMaintenance"));

        Step("The tenant leaves, the office is refreshed and goes back on the market");
        await MoveAsync(leasing.Api, office, "availability", "Unavailable");
        await MoveAsync(leasing.Api, office, "commercial-status", "Offered");
        await MoveAsync(operations.Api, office, "physical-status", "UnderMaintenance");
        await MoveAsync(operations.Api, office, "physical-status", "Ready");
        await MoveAsync(leasing.Api, office, "availability", "Available");
        await MoveAsync(leasing.Api, office, "publish");
        Assert.Equal(0, (await finance.Api.GetAsync("dashboard/summary")).Data.GetProperty("occupiedUnits").GetInt32());
    }

    [Fact]
    public async Task Two_employees_going_for_the_same_office()
    {
        Step("One office on the market, two leasing employees looking at it");
        var company = await OpenCompanyAsync();
        var property = await AddPropertyAsync(Admin, company, $"P-{Run}");
        var office = await AddUnitAsync(Admin, await AddFloorAsync(Admin, property), "301");
        foreach (var (what, status) in new[] { ("physical-status", "UnderFitOut"), ("physical-status", "Ready"), ("availability", "Available"), ("commercial-status", "Offered") })
            await MoveAsync(Admin, office, what, status);
        var (first, second) = (await HireAsync("LeasingManager", company), await HireAsync("LeasingManager", company));
        var version = (await first.Api.GetAsync($"units/{office}")).Version;

        Step("Both reserve it from the page they have open; one is told to reload");
        Is(200, await first.Api.PutAsync($"units/{office}/availability", new { status = "Reserved", version }));
        Refused("common.concurrency_conflict", await second.Api.PutAsync($"units/{office}/availability", new { status = "Unavailable", version }));
        Assert.Equal("Reserved", (await UnitAsync(second.Api, office)).GetProperty("availabilityStatus").GetString());
    }
}
