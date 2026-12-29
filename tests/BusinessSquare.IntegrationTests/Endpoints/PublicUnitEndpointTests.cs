using System.Net;
using System.Text.Json;
using Xunit;

namespace BusinessSquare.IntegrationTests.Endpoints;

[Collection(EndpointCollection.Name)]
public class PublicUnitEndpointTests(ApiFactory api)
{
    [Fact, Covers("GET public/units")]
    public async Task List_shows_published_units_only_to_anyone()
    {
        var (_, _, floor) = await api.NewFloorAsync(await api.NewCompanyAsync());
        var (published, hidden) = (await api.NewPublishedUnitAsync(floor), await api.NewUnitAsync(floor));
        var items = (await api.Anonymous().GetAsync("public/units?pageSize=100")).Data.GetProperty("items").EnumerateArray().ToDictionary(x => x.GetProperty("id").GetGuid());
        Assert.False(items.ContainsKey(hidden));
        Assert.Equal("New Cairo", items[published].GetProperty("property").GetProperty("city").GetString());
        Assert.Equal((JsonValueKind.String, false), (items[published].GetProperty("photoId").ValueKind, items[published].GetProperty("isLarge").GetBoolean()));
    }

    [Fact, Covers("GET public/units/{id}")]
    public async Task Get_describes_a_unit_until_it_is_taken()
    {
        var unit = await NewUnitAsync();
        var data = (await api.Anonymous().GetAsync($"public/units/{unit}")).Data;
        Assert.Equal(("90th Street", 1), (data.GetProperty("property").GetProperty("address").GetProperty("en").GetString(), data.GetProperty("location").GetProperty("floorNumber").GetInt32()));
        await api.MoveUnitAsync(unit, "commercial-status:Reserved");
        Assert.Equal((404, "unit.no_longer_available"), await api.Anonymous().GetAsync($"public/units/{unit}") is var gone ? (gone.Status, gone.Code) : default);
    }

    [Fact, Covers("GET public/units/{id}/media/{mediaId}")]
    public async Task Download_shows_the_images_of_a_unit_while_it_is_published()
    {
        var unit = await NewUnitAsync();
        var photo = (await api.Anonymous().GetAsync($"public/units/{unit}")).Data.GetProperty("files")[0].GetProperty("id").GetGuid();
        var path = $"public/units/{unit}/media/{photo}";
        using var response = await api.CreateClient().GetAsync($"/api/v1/{path}");
        CallLog.Record("GET", path, (int)response.StatusCode);
        Assert.Equal((HttpStatusCode.OK, "image/png", null), (response.StatusCode, response.Content.Headers.ContentType?.MediaType, response.Content.Headers.ContentDisposition));
        await api.MoveUnitAsync(unit, "unpublish");
        Assert.Equal(404, (await api.Anonymous().GetAsync(path)).Status);
    }

    [Fact, Covers("GET public/cities")]
    public async Task Cities_are_those_with_a_published_unit()
    {
        var company = await api.NewCompanyAsync();
        async Task AddAsync(string city, bool publish)
        {
            var property = await api.Admin.CreateAsync("properties", new { operatorOrganizationId = company, code = api.Unique("P"), details = new
                { nameAr = "برج", nameEn = "Tower", governorate = "Giza", city, addressAr = "شارع", addressEn = "Street" } });
            var building = await api.Admin.CreateAsync($"properties/{property}/buildings", new { code = "B1", nameAr = "مبنى", nameEn = "Building" });
            var floor = await api.Admin.CreateAsync($"properties/{property}/buildings/{building}/floors", new { number = 1 });
            if (publish) await api.NewPublishedUnitAsync(floor);
            else await api.NewUnitAsync(floor);
        }
        await AddAsync("Sheikh Zayed", publish: true);
        await AddAsync("Nowhere yet", publish: false);
        var cities = (await api.Anonymous().GetAsync("public/cities")).Data.EnumerateArray().Select(x => x.GetString()).ToList();
        Assert.Contains("Sheikh Zayed", cities);
        Assert.DoesNotContain("Nowhere yet", cities);
    }

    private async Task<Guid> NewUnitAsync() => await api.NewPublishedUnitAsync((await api.NewFloorAsync(await api.NewCompanyAsync())).Floor);
}
