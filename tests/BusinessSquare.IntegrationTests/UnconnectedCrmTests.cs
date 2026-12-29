using Microsoft.AspNetCore.Hosting;
using Xunit;

namespace BusinessSquare.IntegrationTests;

/// <summary>Until there is access to HubSpot, nothing pretends that there is.</summary>
public class UnconnectedCrmTests(UnconnectedApiFactory api) : IClassFixture<UnconnectedApiFactory>
{
    [Fact]
    public async Task Requests_are_kept_and_say_why_they_wait()
    {
        var unit = await api.NewPublishedUnitAsync((await api.NewFloorAsync(await api.NewCompanyAsync())).Floor);
        var lead = await api.NewLeadAsync(unit);
        await api.DeliverAsync();
        var data = (await api.Admin.GetAsync($"leads/{lead}")).Data;
        Assert.Equal(("Waiting", "NotConnected"), (data.GetProperty("delivery").GetString(), data.GetProperty("deliveryProblem").GetString()));
        Assert.False(await api.ScalarAsync<bool>("SELECT EXISTS (SELECT 1 FROM information_schema.schemata WHERE schema_name = 'crm_stand_in')"));
    }

    [Fact]
    public void The_stand_in_does_not_start_in_production()
    {
        using var server = api.WithWebHostBuilder(x => x.UseEnvironment("Production").UseSetting("Crm:Provider", "StandIn"));
        Assert.Contains("StandIn", Assert.ThrowsAny<Exception>(() => server.CreateClient()).ToString());
    }
}
