using Xunit;

namespace BusinessSquare.IntegrationTests.Endpoints;

[Collection(EndpointCollection.Name)]
public class UnitStatusEndpointTests(ApiFactory api)
{
    [Fact, Covers("PUT units/{id}/physical-status")]
    public Task Physical_status_moves_one_step_at_a_time() =>
        Changes("physicalStatus", "UnderFitOut", before: [], step: "physical-status:UnderFitOut");

    [Fact, Covers("PUT units/{id}/availability")]
    public Task Availability_opens_a_ready_unit() =>
        Changes("availabilityStatus", "Available", ["physical-status:UnderFitOut", "physical-status:Ready"], "availability:Available");

    [Fact, Covers("PUT units/{id}/commercial-status")]
    public Task Commercial_status_offers_a_unit() =>
        Changes("commercialStatus", "Offered", before: [], step: "commercial-status:Offered");

    [Fact, Covers("POST units/{id}/publish")]
    public Task Publish_shows_a_marketable_unit() => Changes("publicationStatus", "Published", ApiFactory.MakeAvailable, "publish");

    [Fact, Covers("POST units/{id}/unpublish")]
    public Task Unpublish_withdraws_it() => Changes("publicationStatus", "Unpublished", [.. ApiFactory.MakeAvailable, "publish"], "unpublish");

    private async Task Changes(string field, string expected, string[] before, string step)
    {
        var unit = await api.NewUnitAsync((await api.NewFloorAsync(await api.NewCompanyAsync())).Floor);
        await api.MoveUnitAsync(unit, before);
        Assert.NotEqual(expected, (await api.Admin.GetAsync($"units/{unit}")).Data.GetProperty(field).GetString());
        await api.MoveUnitAsync(unit, step);
        Assert.Equal(expected, (await api.Admin.GetAsync($"units/{unit}")).Data.GetProperty(field).GetString());
    }
}
