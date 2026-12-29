using Xunit;

namespace BusinessSquare.IntegrationTests.Endpoints;

[Collection(EndpointCollection.Name)]
public class UnitEndpointTests(ApiFactory api)
{
    [Fact, Covers("GET units")]
    public async Task List_filters_by_property_and_status()
    {
        var (property, _, floor) = await api.NewFloorAsync(await api.NewCompanyAsync());
        await api.NewUnitAsync(floor);
        await api.MoveUnitAsync(await api.NewUnitAsync(floor), ApiFactory.MakeAvailable);
        Assert.Equal(2, (await api.Admin.GetAsync($"units?propertyId={property}")).Total);
        Assert.Equal(1, (await api.Admin.GetAsync($"units?propertyId={property}&availabilityStatus=Open&type=PrivateOffice")).Total);
        Assert.Equal(400, (await api.Admin.GetAsync("units?type=Castle")).Status);
    }

    [Fact, Covers("GET units/{id}")]
    public async Task Get_says_where_the_unit_is_and_what_can_happen_next()
    {
        var data = (await api.Admin.GetAsync($"units/{await NewUnitAsync()}")).Data;
        Assert.Equal(1, data.GetProperty("location").GetProperty("floorNumber").GetInt32());
        Assert.Equal("OffMarket", data.GetProperty("label").GetString());
        Assert.Contains("Ready", data.GetProperty("next").GetProperty("physical").EnumerateArray().Select(x => x.GetString()));
    }

    [Fact, Covers("POST units")]
    public async Task Create_starts_an_unpublished_unit()
    {
        var data = (await api.Admin.GetAsync($"units/{await NewUnitAsync()}")).Data;
        Assert.Equal(("OffMarket", "Hidden"), (data.GetProperty("availabilityStatus").GetString(), data.GetProperty("publicationStatus").GetString()));
    }

    [Fact, Covers("PUT units/{id}")]
    public async Task Update_saves_the_details()
    {
        var (_, _, floor) = await api.NewFloorAsync(await api.NewCompanyAsync());
        var id = await api.NewUnitAsync(floor);
        var version = (await api.Admin.GetAsync($"units/{id}")).Version;
        Assert.Equal(200, (await api.Admin.PutAsync($"units/{id}", new { floorId = floor, details = ApiFactory.UnitDetails(72.5m), version })).Status);
        Assert.Equal(72.5m, (await api.Admin.GetAsync($"units/{id}")).Data.GetProperty("areaSqm").GetDecimal());
    }

    [Fact, Covers("DELETE units/{id}")]
    public async Task Delete_refuses_a_unit_in_use()
    {
        var free = await NewUnitAsync();
        Assert.Equal(200, (await api.Admin.DeleteAsync($"units/{free}")).Status);
        Assert.Equal(404, (await api.Admin.GetAsync($"units/{free}")).Status);

        var occupied = await NewUnitAsync();
        await api.MoveUnitAsync(occupied, [.. ApiFactory.MakeAvailable, .. ApiFactory.Occupy]);
        Assert.Equal((422, "unit.in_use"), await api.Admin.DeleteAsync($"units/{occupied}") is var refused ? (refused.Status, refused.Code) : default);
    }

    private async Task<Guid> NewUnitAsync() => await api.NewUnitAsync((await api.NewFloorAsync(await api.NewCompanyAsync())).Floor);
}
