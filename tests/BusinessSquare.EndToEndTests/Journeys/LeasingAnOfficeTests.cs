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

        Step("A new office is off the market, and only operations says whether it is ready");
        Refused("unit.must_be_open_first", await TryMoveAsync(leasing.Api, office, "commercial-status", "Reserved"));
        Is(403, await TryMoveAsync(leasing.Api, office, "physical-status", "Ready"));
        Is(403, await TryMoveAsync(operations.Api, office, "availability", "Open"));
        await MoveAsync(operations.Api, office, "physical-status", "Ready");

        Step("Leasing blocks it for the painters, which takes a reason and an end date, and then opens it");
        Refused("unit.block_needs_reason", await TryMoveAsync(leasing.Api, office, "availability", "Blocked"));
        Is(200, await leasing.Api.PostAsync($"units/{office}/block", new { reason = "Painting", until = "2099-12-31", version = (await leasing.Api.GetAsync($"units/{office}")).Version }));
        Assert.Equal("Blocked", (await UnitAsync(leasing.Api, office)).GetProperty("label").GetString());
        await MoveAsync(leasing.Api, office, "availability", "Open");

        Step("It is published once it has a photo; operations may not publish");
        Refused("unit.photo_required", await TryMoveAsync(leasing.Api, office, "publish"));
        await AddPhotoAsync(leasing.Api, office);
        Is(403, await TryMoveAsync(operations.Api, office, "publish"));
        await MoveAsync(leasing.Api, office, "publish");
        Assert.Equal(1, (await leasing.Api.GetAsync($"units?propertyId={property}&publicationStatus=Published")).Total);

        Step("A reservation takes it off the website by itself");
        await MoveAsync(leasing.Api, office, "commercial-status", "Reserved");
        Assert.Equal("Hidden", (await UnitAsync(leasing.Api, office)).GetProperty("publicationStatus").GetString());

        Step("It is signed and then occupied, in that order only");
        Refused("unit.invalid_commercial_transition", await TryMoveAsync(leasing.Api, office, "commercial-status", "Occupied"));
        await MoveAsync(leasing.Api, office, "commercial-status", "Signed");
        await MoveAsync(leasing.Api, office, "commercial-status", "Occupied");

        Step("Finance sees that one of three offices is occupied, but may not open the offices");
        var summary = (await finance.Api.GetAsync("dashboard/summary")).Data;
        Assert.Equal((1, 3, 1), (summary.GetProperty("totalProperties").GetInt32(), summary.GetProperty("totalUnits").GetInt32(), summary.GetProperty("occupiedUnits").GetInt32()));
        Assert.Equal((100m, 1), summary.GetProperty("occupancy") is var x ? (x.GetProperty("rate").GetDecimal(), x.GetProperty("lettableUnits").GetInt32()) : default); // The other two are still off the market.
        foreach (var path in new[] { "units", $"units/{office}", "properties", $"properties/{property}" }) Is(403, await finance.Api.GetAsync(path));

        Step("An occupied office cannot be deleted, reserved again or taken off the market");
        Refused("unit.in_use", await Admin.DeleteAsync($"units/{office}"));
        Refused("unit.invalid_commercial_transition", await TryMoveAsync(leasing.Api, office, "commercial-status", "Reserved"));
        Refused("unit.must_be_vacant_first", await TryMoveAsync(leasing.Api, office, "availability", "OffMarket"));

        Step("The tenant leaves; the office is inspected and refreshed before it goes back on the website");
        await MoveAsync(leasing.Api, office, "commercial-status", "Vacant");
        Assert.Equal("AwaitingInspection", (await UnitAsync(leasing.Api, office)).GetProperty("physicalStatus").GetString());
        Refused("unit.not_marketable", await TryMoveAsync(leasing.Api, office, "publish"));
        await MoveAsync(operations.Api, office, "physical-status", "UnderMaintenance");
        await MoveAsync(operations.Api, office, "physical-status", "Ready");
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
        foreach (var (what, status) in new[] { ("physical-status", "Ready"), ("availability", "Open") })
            await MoveAsync(Admin, office, what, status);
        var (first, second) = (await HireAsync("LeasingManager", company), await HireAsync("LeasingManager", company));
        var version = (await first.Api.GetAsync($"units/{office}")).Version;

        Step("Both reserve it from the page they have open; one is told to reload");
        Is(200, await first.Api.PutAsync($"units/{office}/commercial-status", new { status = "Reserved", version }));
        Refused("common.concurrency_conflict", await second.Api.PutAsync($"units/{office}/availability", new { status = "OffMarket", version }));
        Assert.Equal("Reserved", (await UnitAsync(second.Api, office)).GetProperty("commercialStatus").GetString());
    }
}
