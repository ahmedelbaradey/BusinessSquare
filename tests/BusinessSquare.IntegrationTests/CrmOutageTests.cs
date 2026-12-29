using System.Text.Json;
using Xunit;

namespace BusinessSquare.IntegrationTests;

/// <summary>Rule R06: an outage of the CRM never loses a request.</summary>
public class CrmOutageTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task A_request_waits_through_an_outage_and_then_arrives_once()
    {
        var company = await api.NewCompanyAsync();
        var unit = await api.NewPublishedUnitAsync((await api.NewFloorAsync(company)).Floor);
        var (sales, employee, _) = await api.NewUserAsync("Sales", company);
        await api.ExecuteAsync("ALTER SCHEMA crm_stand_in RENAME TO gone");

        var lead = await api.NewLeadAsync(unit);
        await api.AssignAsync(api.Admin, lead, employee);
        for (var i = 0; i < 3; i++) await api.DeliverAsync();
        var waiting = (await api.Admin.GetAsync($"leads/{lead}")).Data;
        Assert.Equal(("Waiting", "Unavailable"), (waiting.GetProperty("delivery").GetString(), waiting.GetProperty("deliveryProblem").GetString()));
        Assert.Equal(employee, waiting.GetProperty("proposedEmployeeId").GetGuid());
        // Not theirs until the CRM has confirmed it (R37).
        Assert.Equal((0, 404), ((await sales.GetAsync("my-leads")).Total, (await sales.GetAsync($"my-leads/{lead}")).Status));

        await api.ExecuteAsync("ALTER SCHEMA gone RENAME TO crm_stand_in");
        for (var i = 0; i < 3; i++) await api.DeliverAsync();
        Assert.Equal((1, 200), ((await sales.GetAsync("my-leads")).Total, (await sales.GetAsync($"my-leads/{lead}")).Status));
        foreach (var table in new[] { "Contacts", "Deals", "Activities" })
            Assert.Equal(1L, await api.ScalarAsync<long>($"SELECT count(*) FROM crm_stand_in.\"{table}\""));
        Assert.Equal(JsonValueKind.Null, (await api.Admin.GetAsync($"leads/{lead}")).Data.GetProperty("deliveryProblem").ValueKind);
    }
}
