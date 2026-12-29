using BusinessSquare.IntegrationTests;
using Xunit;
using Xunit.Abstractions;

namespace BusinessSquare.EndToEndTests.Journeys;

public class OwningAPropertyTests(TestedSystem system, ITestOutputHelper output) : Journey(system, output)
{
    [Fact]
    public async Task Partners_buy_a_property_sign_an_agreement_and_one_of_them_sells()
    {
        var company = await OpenCompanyAsync();
        var (management, finance) = (await HireAsync("Management", company), await HireAsync("Finance", company));
        var property = await AddPropertyAsync(Admin, company, $"P-{Run}");
        var (ownerships, agreements) = ($"properties/{property}/ownerships", $"properties/{property}/agreements");

        Step("Finance registers three owners; two of them hold 60% and 40%");
        var (nadia, omar, laila) = (await OwnerAsync("Nadia"), await OwnerAsync("Omar"), await OwnerAsync("Laila"));
        await finance.Api.CreateAsync(ownerships, new { ownerId = nadia, sharePercentage = 60, effectiveFrom = "2026-01-01" });
        var omarsShare = await finance.Api.CreateAsync(ownerships, new { ownerId = omar, sharePercentage = 40, effectiveFrom = "2026-01-01" });
        Refused("ownership.exceeds_100", await finance.Api.PostAsync(ownerships, new { ownerId = laila, sharePercentage = 1, effectiveFrom = "2026-06-01" }));

        Step("Only an owner can sign for the whole property");
        object Agreement(Guid ownerId, string type) => new { ownerId, type, coverage = "Property", referenceNumber = $"A-{Run}", startDate = "2026-01-01", endDate = "2027-12-31" };
        Refused("agreement.party_is_not_owner", await finance.Api.PostAsync(agreements, Agreement(laila, "Management")));
        var agreement = await finance.Api.CreateAsync(agreements, Agreement(nadia, "Management"));

        Step("Finance cannot approve what it drafted, and the super admin can only read it; Management approves");
        Is(403, await SetStatusAsync(finance.Api, "Active"));
        Is(403, await SetStatusAsync(Admin, "Active"));
        Is(403, await management.Api.PostAsync(agreements, Agreement(nadia, "Management")));
        Is(200, await SetStatusAsync(management.Api, "Active"));

        Step("Omar sells his share to Laila without a gap");
        var version = (await management.Api.GetAsync(ownerships)).Data.EnumerateArray().Single(x => x.GetProperty("id").GetGuid() == omarsShare).GetProperty("version").GetUInt32();
        Is(200, await finance.Api.PostAsync($"{ownerships}/{omarsShare}/end", new { lastDay = "2026-05-31", version }));
        await finance.Api.CreateAsync(ownerships, new { ownerId = laila, sharePercentage = 40, effectiveFrom = "2026-06-01" });
        Assert.Equal(3, (await finance.Api.GetAsync(ownerships)).Data.GetArrayLength());

        Step("The agreement is terminated, for good");
        Is(200, await SetStatusAsync(management.Api, "Terminated"));
        Refused("agreement.invalid_transition", await SetStatusAsync(management.Api, "Active"));

        Task<Guid> OwnerAsync(string name) => finance.Api.CreateAsync("owners", new { organizationId = company, details = new { type = "Individual", nameAr = name, nameEn = name } });

        async Task<ApiResult> SetStatusAsync(ApiClient api, string status)
        {
            var current = Assert.Single((await api.GetAsync(agreements)).Data.EnumerateArray()).GetProperty("version").GetUInt32();
            return await api.PutAsync($"{agreements}/{agreement}/status", new { status, version = current });
        }
    }

    [Fact]
    public async Task One_floor_is_let_for_its_owner_and_no_longer_counts_as_ours()
    {
        Step("A building we run, with an occupied office on one floor and an empty one on another");
        var company = await OpenCompanyAsync();
        var (management, finance) = (await HireAsync("Management", company), await HireAsync("Finance", company));
        var (operations, leasing) = (await HireAsync("OperationsManager", company), await HireAsync("LeasingManager", company));
        var property = await AddPropertyAsync(Admin, company, $"P-{Run}");
        var (ours, theirs) = (await AddFloorAsync(Admin, property), await AddFloorAsync(Admin, property, "B2"));
        var (occupied, empty) = (await AddUnitAsync(Admin, ours, "301", 80), await AddUnitAsync(Admin, theirs, "401", 120));
        foreach (var unit in new[] { occupied, empty })
        {
            await MoveAsync(operations.Api, unit, "physical-status", "Ready");
            await MoveAsync(leasing.Api, unit, "availability", "Open");
        }
        foreach (var status in new[] { "Reserved", "Signed", "Occupied" }) await MoveAsync(leasing.Api, occupied, "commercial-status", status);
        Assert.Equal((40m, 1, 2), await OccupancyAsync());

        Step("Finance drafts a Fill agreement for the other floor, with an owner who has no share of the property");
        Is(403, await finance.Api.GetAsync($"properties/{property}"));
        Assert.Equal(1, (await finance.Api.GetAsync($"properties/names?propertyId={property}")).Total);
        var place = (await finance.Api.GetAsync($"properties/{property}/agreements/places")).Data.EnumerateArray().Single(x => x.GetProperty("id").GetGuid() == theirs);
        Assert.Equal("Floor", place.GetProperty("coverage").GetString());
        var landlord = await finance.Api.CreateAsync("owners", new { organizationId = company, details = new { type = "Individual", nameAr = "هالة", nameEn = "Hala" } });
        var agreement = await finance.Api.CreateAsync($"properties/{property}/agreements",
            new { ownerId = landlord, type = "Fill", coverage = "Floor", placeId = theirs, referenceNumber = $"F-{Run}", startDate = "2026-01-01" });
        Assert.Equal((40m, 1, 2), await OccupancyAsync());

        Step("Once Management approves it, only our own floor counts");
        Is(200, await SetStatusAsync("Active"));
        Assert.Equal((100m, 1, 1), await OccupancyAsync());
        Is(200, await Admin.DeleteAsync($"units/{empty}"));
        Refused("agreement.still_covers", await Admin.DeleteAsync($"properties/{property}/floors/{theirs}"));

        Step("After it ends the floor can go");
        Is(200, await SetStatusAsync("Terminated"));
        Is(200, await Admin.DeleteAsync($"properties/{property}/floors/{theirs}"));

        async Task<(decimal, int, int)> OccupancyAsync()
        {
            var x = (await finance.Api.GetAsync("dashboard/summary")).Data.GetProperty("occupancy");
            return (x.GetProperty("rate").GetDecimal(), x.GetProperty("occupiedUnits").GetInt32(), x.GetProperty("lettableUnits").GetInt32());
        }

        async Task<ApiResult> SetStatusAsync(string status)
        {
            var listed = Assert.Single((await management.Api.GetAsync($"agreements?search=F-{Run}")).Data.GetProperty("items").EnumerateArray());
            return await management.Api.PutAsync($"properties/{property}/agreements/{agreement}/status", new { status, version = listed.GetProperty("version").GetUInt32() });
        }
    }
}
