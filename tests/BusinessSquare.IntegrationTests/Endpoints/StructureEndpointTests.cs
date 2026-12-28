using System.Text.Json;
using Xunit;

namespace BusinessSquare.IntegrationTests.Endpoints;

/// <summary>Buildings and floors.</summary>
[Collection(EndpointCollection.Name)]
public class StructureEndpointTests(ApiFactory api)
{
    [Fact, Covers("POST properties/{id}/buildings")]
    public async Task Add_building_puts_it_in_the_property()
    {
        var (property, building, _) = await NewFloorAsync();
        Assert.Equal(building, (await BuildingsAsync(property))[0].GetProperty("id").GetGuid());
    }

    [Fact, Covers("PUT properties/{id}/buildings/{buildingId}")]
    public async Task Update_building_renames_it()
    {
        var (property, building, _) = await NewFloorAsync();
        var version = (await BuildingsAsync(property))[0].GetProperty("version").GetUInt32();
        Assert.Equal(200, (await api.Admin.PutAsync($"properties/{property}/buildings/{building}", new { nameAr = "شمال", nameEn = "North", version })).Status);
        Assert.Equal("North", (await BuildingsAsync(property))[0].GetProperty("nameEn").GetString());
    }

    [Fact, Covers("DELETE properties/{id}/buildings/{buildingId}")]
    public async Task Delete_building_waits_until_its_floors_are_gone()
    {
        var (property, building, floor) = await NewFloorAsync();
        Assert.Equal("building.not_empty", (await api.Admin.DeleteAsync($"properties/{property}/buildings/{building}")).Code);
        await api.Admin.DeleteAsync($"properties/{property}/floors/{floor}");
        Assert.Equal(200, (await api.Admin.DeleteAsync($"properties/{property}/buildings/{building}")).Status);
        Assert.Empty(await BuildingsAsync(property));
    }

    [Fact, Covers("POST properties/{id}/buildings/{buildingId}/floors")]
    public async Task Add_floor_refuses_a_number_already_in_use()
    {
        var (property, building, _) = await NewFloorAsync();
        Assert.Equal(409, (await api.Admin.PostAsync($"properties/{property}/buildings/{building}/floors", new { number = 1 })).Status);
        Assert.Equal(201, (await api.Admin.PostAsync($"properties/{property}/buildings/{building}/floors", new { number = -1 })).Status);
    }

    [Fact, Covers("PUT properties/{id}/floors/{floorId}")]
    public async Task Update_floor_saves_its_area()
    {
        var (property, _, floor) = await NewFloorAsync();
        var version = (await FloorsAsync(property))[0].GetProperty("version").GetUInt32();
        Assert.Equal(200, (await api.Admin.PutAsync($"properties/{property}/floors/{floor}", new { grossAreaSqm = 750.5m, version })).Status);
        Assert.Equal(750.5m, (await FloorsAsync(property))[0].GetProperty("grossAreaSqm").GetDecimal());
    }

    [Fact, Covers("DELETE properties/{id}/floors/{floorId}")]
    public async Task Delete_floor_removes_it()
    {
        var (property, _, floor) = await NewFloorAsync();
        Assert.Equal(200, (await api.Admin.DeleteAsync($"properties/{property}/floors/{floor}")).Status);
        Assert.Empty(await FloorsAsync(property));
    }

    private async Task<(Guid Property, Guid Building, Guid Floor)> NewFloorAsync() => await api.NewFloorAsync(await api.NewCompanyAsync());

    private async Task<List<JsonElement>> BuildingsAsync(Guid property) =>
        [.. (await api.Admin.GetAsync($"properties/{property}")).Data.GetProperty("buildings").EnumerateArray()];

    private async Task<List<JsonElement>> FloorsAsync(Guid property) =>
        [.. (await BuildingsAsync(property))[0].GetProperty("floors").EnumerateArray()];
}
