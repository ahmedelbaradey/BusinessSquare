using Xunit;

namespace BusinessSquare.IntegrationTests;

/// <summary>Rule R30 of the kit: occupied area divided by the area we let ourselves, with the number of units beside it.</summary>
public class OccupancyTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Goes_by_area_and_not_by_the_number_of_units()
    {
        var (_, _, _, floor) = await NewPropertyAsync();
        await OccupyAsync(await NewUnitAsync(floor, 300));
        foreach (var area in new[] { 50, 25.5m, 24.5m }) await OpenAsync(await NewUnitAsync(floor, area));
        Assert.Equal((75m, 300m, 400m, 1, 4), await MeasureAsync());
    }

    [Fact]
    public async Task Has_no_rate_when_there_is_nothing_to_let()
    {
        var (_, _, _, floor) = await NewPropertyAsync();
        await NewUnitAsync(floor, 50); // New units are off the market.
        Assert.Equal((null, 0m, 0m, 0, 0), await MeasureAsync());
    }

    [Fact]
    public async Task Leaves_out_meeting_rooms_day_offices_and_units_off_the_market_but_not_blocked_ones()
    {
        var (_, _, _, floor) = await NewPropertyAsync();
        await OccupyAsync(await NewUnitAsync(floor, 100));
        foreach (var type in new[] { "MeetingRoom", "DayOffice" }) await OccupyAsync(await NewUnitAsync(floor, 40, type));
        await NewUnitAsync(floor, 500);
        var blocked = await NewUnitAsync(floor, 100);
        await OpenAsync(blocked);
        var version = (await api.Admin.GetAsync($"units/{blocked}")).Version;
        Assert.Equal(200, (await api.Admin.PostAsync($"units/{blocked}/block", new { reason = "Works", until = "2099-12-31", version })).Status);
        Assert.Equal((50m, 100m, 200m, 1, 2), await MeasureAsync());
    }

    [Theory]
    [InlineData("Property")]
    [InlineData("Building")]
    [InlineData("Floor")]
    [InlineData("Unit")]
    public async Task Leaves_out_whatever_a_running_Fill_agreement_covers(string coverage)
    {
        var (company, property, building, floor) = await NewPropertyAsync();
        var (occupied, vacant) = (await NewUnitAsync(floor, 100), await NewUnitAsync(floor, 100));
        await OccupyAsync(occupied);
        await OpenAsync(vacant);
        if (coverage == "Property")
        {
            // Only a whole property is signed for by someone with a share in it.
            var owner = await api.NewOwnerAsync(company);
            await api.Admin.CreateAsync($"properties/{property}/ownerships", new { ownerId = owner, sharePercentage = 100, effectiveFrom = "2026-01-01" });
            var body = new { ownerId = owner, type = "Fill", coverage, referenceNumber = api.Unique("AG"), startDate = "2026-01-01" };
            var id = await api.Admin.CreateAsync($"properties/{property}/agreements", body);
            Assert.Equal((50m, 100m, 200m, 1, 2), await MeasureAsync()); // Still a draft.
            await api.SetAgreementStatusAsync(property, id, "Active");
            Assert.Equal((null, 0m, 0m, 0, 0), await MeasureAsync());
            await api.SetAgreementStatusAsync(property, id, "Terminated");
            Assert.Equal((50m, 100m, 200m, 1, 2), await MeasureAsync());
            return;
        }
        await api.NewAgreementAsync(company, property, "Fill", coverage, coverage switch { "Building" => building, "Floor" => floor, _ => vacant });
        Assert.Equal(coverage == "Unit" ? (100m, 100m, 100m, 1, 1) : (null, 0m, 0m, 0, 0), await MeasureAsync());
    }

    [Theory]
    [InlineData("Management", "2026-01-01", null)]
    [InlineData("Fill", "2020-01-01", "2020-12-31")]
    [InlineData("Fill", "2099-01-01", null)]
    public async Task Counts_units_whose_Fill_agreement_is_over_or_not_begun_and_those_we_manage(string type, string start, string? end)
    {
        var (company, property, building, floor) = await NewPropertyAsync();
        await OpenAsync(await NewUnitAsync(floor, 100));
        await api.NewAgreementAsync(company, property, type, "Building", building, start, end);
        Assert.Equal((0m, 0m, 100m, 0, 1), await MeasureAsync());
    }

    [Fact]
    public async Task The_agreement_for_the_smallest_place_decides()
    {
        var (company, property, building, floor) = await NewPropertyAsync();
        var (managed, filled) = (await NewUnitAsync(floor, 60), await NewUnitAsync(floor, 40));
        await OccupyAsync(managed);
        await OpenAsync(filled);
        await api.NewAgreementAsync(company, property, "Fill", "Building", building);
        await api.NewAgreementAsync(company, property, "Management", "Unit", managed);
        Assert.Equal((100m, 60m, 60m, 1, 1), await MeasureAsync());
    }

    private ApiClient? _finance;

    private async Task<(Guid Company, Guid Property, Guid Building, Guid Floor)> NewPropertyAsync()
    {
        var company = await api.NewCompanyAsync();
        var (property, building, floor) = await api.NewFloorAsync(company);
        _finance = (await api.NewUserAsync("Finance", company)).Client;
        return (company, property, building, floor);
    }

    private Task<Guid> NewUnitAsync(Guid floor, decimal areaSqm, string type = "PrivateOffice") =>
        api.Admin.CreateAsync("units", new { floorId = floor, code = api.Unique("U"), details = new { type, areaSqm } });

    private Task OpenAsync(Guid unit) => api.MoveUnitAsync(unit, ApiFactory.MakeAvailable);
    private Task OccupyAsync(Guid unit) => api.MoveUnitAsync(unit, [.. ApiFactory.MakeAvailable, .. ApiFactory.Occupy]);

    private async Task<(decimal? Rate, decimal Occupied, decimal Lettable, int OccupiedUnits, int LettableUnits)> MeasureAsync()
    {
        var x = (await _finance!.GetAsync("dashboard/summary")).Data.GetProperty("occupancy");
        decimal? rate = x.GetProperty("rate").ValueKind == System.Text.Json.JsonValueKind.Null ? null : x.GetProperty("rate").GetDecimal();
        return (rate, x.GetProperty("occupiedAreaSqm").GetDecimal(), x.GetProperty("lettableAreaSqm").GetDecimal(),
            x.GetProperty("occupiedUnits").GetInt32(), x.GetProperty("lettableUnits").GetInt32());
    }
}
