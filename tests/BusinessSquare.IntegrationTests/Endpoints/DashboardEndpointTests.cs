using Xunit;

namespace BusinessSquare.IntegrationTests.Endpoints;

[Collection(EndpointCollection.Name)]
public class DashboardEndpointTests(ApiFactory api)
{
    [Fact, Covers("GET dashboard/summary")]
    public async Task Summary_counts_only_what_the_user_can_see()
    {
        var company = await api.NewCompanyAsync();
        await api.NewUnitAsync((await api.NewFloorAsync(company)).Floor);
        var (user, _, _) = await api.NewUserAsync("Finance", company);
        var data = (await user.GetAsync("dashboard/summary")).Data;
        Assert.Equal(1, data.GetProperty("totalUnits").GetInt32());
        Assert.Equal(0, data.GetProperty("occupancy").GetProperty("occupiedUnits").GetInt32());
    }
}
