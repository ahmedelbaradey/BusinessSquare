using System.Text.Json;
using Xunit;

namespace BusinessSquare.IntegrationTests.EdgeCases;

public class ListTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    [Theory]
    [InlineData("page=0", 422)]
    [InlineData("page=-1", 422)]
    [InlineData("page=1000001", 422)]
    [InlineData("pageSize=0", 422)]
    [InlineData("pageSize=101", 422)]
    [InlineData("page=abc", 400)]
    [InlineData("page=1.5", 400)]
    [InlineData("page=99999999999", 400)]
    [InlineData("page=1000000&pageSize=100", 200)]
    [InlineData("pageSize=100", 200)]
    [InlineData("", 200)]
    public async Task Page_limits_hold_for_every_list(string query, int status)
    {
        foreach (var list in new[] { "users", "organizations", "tenants", "owners", "properties", "units" })
            Assert.True((await api.Admin.GetAsync($"{list}?{query}")).Status == status, $"{list}?{query}");
    }

    [Fact]
    public async Task Paging_shows_every_record_once()
    {
        var (_, _, floor) = await api.NewFloorAsync(await api.NewCompanyAsync());
        var created = new List<Guid>();
        for (var i = 0; i < 7; i++) created.Add(await api.NewUnitAsync(floor));

        var seen = new List<Guid>();
        for (var page = 1; page <= 3; page++)
        {
            var result = await api.Admin.GetAsync($"units?floorId={floor}&pageSize=3&page={page}");
            Assert.Equal((7, 3), (result.Total, result.Data.GetProperty("totalPages").GetInt32()));
            seen.AddRange(Items(result).Select(x => x.GetProperty("id").GetGuid()));
        }
        Assert.Equal(created.Order(), seen.Order());

        var beyond = await api.Admin.GetAsync($"units?floorId={floor}&pageSize=3&page=4");
        Assert.Equal((7, 0), (beyond.Total, Items(beyond).Count()));
    }

    [Theory]
    [InlineData("100% Tower", "100%", true)]
    [InlineData("100 Tower", "100%", false)]
    [InlineData("A_B Tower", "A_B", true)]
    [InlineData("AxB Tower", "A_B", false)]
    [InlineData("Back\\slash", "k\\s", true)]
    [InlineData("O'Hara Plaza", "o'hara", true)]
    [InlineData("Nile Plaza", "  nile  ", true)]
    [InlineData("Nile Plaza", "NILE plaza", true)]
    [InlineData("Nile Plaza", "nileplaza", false)]
    [InlineData("برج النيل", "النيل", true)]
    [InlineData("Tower 🏢", "🏢", true)]
    [InlineData("Plain", "' OR '1'='1", false)]
    public async Task Search_takes_every_character_literally(string name, string search, bool found)
    {
        var company = await api.NewCompanyAsync();
        await api.Admin.CreateAsync("properties", new { operatorOrganizationId = company, code = "P", operatingModel = "CompanyOwned", details = ApiFactory.PropertyDetails(name) });
        Assert.Equal(found ? 1 : 0, (await api.Admin.GetAsync($"properties?organizationId={company}&search={Uri.EscapeDataString(search)}")).Total);
    }

    [Fact]
    public async Task Filters_narrow_each_other()
    {
        var (property, _, floor) = await api.NewFloorAsync(await api.NewCompanyAsync());
        var (ready, _) = (await api.NewUnitAsync(floor), await api.NewUnitAsync(floor));
        await api.MoveUnitAsync(ready, [.. ApiFactory.MakeAvailable, "publish"]);

        async Task<int> Count(string filter) => (await api.Admin.GetAsync($"units?propertyId={property}&{filter}")).Total;
        Assert.Equal(2, await Count("type=PrivateOffice"));
        Assert.Equal(1, await Count("type=PrivateOffice&availabilityStatus=Available&commercialStatus=Offered&publicationStatus=Published&physicalStatus=Ready"));
        Assert.Equal(0, await Count("type=MeetingRoom&availabilityStatus=Available"));
        Assert.Equal(0, await Count($"floorId={Guid.NewGuid()}"));
    }

    private static IEnumerable<JsonElement> Items(ApiResult result) => result.Data.GetProperty("items").EnumerateArray();
}
