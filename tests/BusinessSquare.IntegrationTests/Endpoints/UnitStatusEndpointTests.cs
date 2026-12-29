using System.Text.Json;
using Xunit;

namespace BusinessSquare.IntegrationTests.Endpoints;

[Collection(EndpointCollection.Name)]
public class UnitStatusEndpointTests(ApiFactory api)
{
    [Fact, Covers("PUT units/{id}/physical-status")]
    public Task Physical_status_records_an_inspection() => Changes("physicalStatus", "Ready", before: [], step: "physical-status:Ready");

    [Fact, Covers("PUT units/{id}/availability")]
    public Task Availability_opens_a_unit() => Changes("availabilityStatus", "Open", before: [], step: "availability:Open");

    [Fact, Covers("POST units/{id}/block")]
    public async Task Block_keeps_the_reason_and_the_end_date_until_the_unit_is_opened()
    {
        var unit = await NewUnitAsync();
        async Task<ApiResult> BlockAsync(string reason, string until) =>
            await api.Admin.PostAsync($"units/{unit}/block", new { reason, until, version = (await ReadAsync(unit)).GetProperty("version").GetUInt32() });

        Assert.Equal(422, (await BlockAsync("", "2099-12-31")).Status);
        Assert.Equal((422, "unit.block_end_passed"), await BlockAsync("Works", "2020-01-01") is var refused ? (refused.Status, refused.Code) : default);
        Assert.Equal(200, (await BlockAsync("Works on the ceiling", "2099-12-31")).Status);
        var blocked = await ReadAsync(unit);
        Assert.Equal(("Blocked", "Blocked", "Works on the ceiling", "2099-12-31"), (blocked.GetProperty("availabilityStatus").GetString(),
            blocked.GetProperty("label").GetString(), blocked.GetProperty("blockReason").GetString(), blocked.GetProperty("blockedUntil").GetString()));

        await api.MoveUnitAsync(unit, "availability:Open");
        Assert.Equal(JsonValueKind.Null, (await ReadAsync(unit)).GetProperty("blockReason").ValueKind);
    }

    [Fact, Covers("PUT units/{id}/commercial-status")]
    public Task Commercial_status_reserves_an_open_unit() =>
        Changes("commercialStatus", "Reserved", before: ["availability:Open"], step: "commercial-status:Reserved");

    [Fact, Covers("POST units/{id}/publish")]
    public Task Publish_shows_a_unit_that_can_be_let() => Changes("publicationStatus", "Published", [.. ApiFactory.MakeAvailable, "photo"], "publish");

    [Fact, Covers("POST units/{id}/unpublish")]
    public Task Unpublish_hides_it() => Changes("publicationStatus", "Hidden", ApiFactory.Publish, "unpublish");

    private async Task<Guid> NewUnitAsync() => await api.NewUnitAsync((await api.NewFloorAsync(await api.NewCompanyAsync())).Floor);

    private async Task<JsonElement> ReadAsync(Guid unit) => (await api.Admin.GetAsync($"units/{unit}")).Data;

    private async Task Changes(string field, string expected, string[] before, string step)
    {
        var unit = await NewUnitAsync();
        await api.MoveUnitAsync(unit, before);
        Assert.NotEqual(expected, (await ReadAsync(unit)).GetProperty(field).GetString());
        await api.MoveUnitAsync(unit, step);
        Assert.Equal(expected, (await ReadAsync(unit)).GetProperty(field).GetString());
    }
}
