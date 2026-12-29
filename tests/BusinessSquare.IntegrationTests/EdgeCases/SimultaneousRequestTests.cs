using BusinessSquare.IntegrationTests.Samples;
using Xunit;

namespace BusinessSquare.IntegrationTests.EdgeCases;

/// <summary>Two people pressing the same button at the same moment.</summary>
public class SimultaneousRequestTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    [Theory]
    [InlineData("POST organizations")]
    [InlineData("POST properties")]
    [InlineData("POST properties/{id}/buildings")]
    [InlineData("POST properties/{id}/buildings/{buildingId}/floors")]
    [InlineData("POST units")]
    [InlineData("POST users")]
    [InlineData("POST roles")]
    [InlineData("POST tenants/{id}/members")]
    [InlineData("POST properties/{propertyId}/agreements")]
    public async Task The_same_record_is_created_only_once(string operation)
    {
        var world = await World.CreateAsync(api);
        var (path, body) = (world.Path(operation.Split(' ')[1]), RequestSamples.Body(operation, world, api.Unique("SAME")).ToJsonString());
        var results = await Task.WhenAll(Enumerable.Range(0, 6).Select(_ =>
            api.Admin.PostAsync(path, new StringContent(body, System.Text.Encoding.UTF8, "application/json"))));
        Assert.Single(results, x => x.Status is 200 or 201);
        Assert.All(results.Where(x => x.Status is not (200 or 201)), x => Assert.True(x.Status == 409 && x.Message?.Length > 0, $"{x.Status} {x.Body}"));
    }

    [Theory]
    [InlineData("PUT organizations/{id}")]
    [InlineData("PUT tenants/{id}")]
    [InlineData("PUT owners/{id}")]
    [InlineData("PUT properties/{id}")]
    [InlineData("PUT properties/{id}/buildings/{buildingId}")]
    [InlineData("PUT properties/{id}/floors/{floorId}")]
    [InlineData("PUT units/{id}")]
    [InlineData("PUT units/{id}/physical-status")]
    [InlineData("PUT units/{id}/availability")]
    [InlineData("POST units/{id}/block")]
    [InlineData("POST properties/{propertyId}/ownerships/{ownershipId}/end")]
    [InlineData("PUT properties/{propertyId}/agreements/{agreementId}/status")]
    [InlineData("PUT viewings/{id}/appointment")]
    [InlineData("PUT viewings/{id}/cancellation")]
    [InlineData("PUT my-viewings/{id}/appointment")]
    public async Task A_change_based_on_an_old_or_missing_version_is_refused(string operation)
    {
        var world = await World.CreateAsync(api);
        var (method, path) = (new HttpMethod(operation.Split(' ')[0]), world.Path(operation.Split(' ')[1]));
        var stale = RequestSamples.Body(operation, world, "X", version: 1);
        Assert.Equal((409, "common.concurrency_conflict"), await api.Admin.SendAsync(method, path, stale) is var a ? (a.Status, a.Code) : default);
        stale.Remove("version");
        Assert.Contains((await api.Admin.SendAsync(method, path, stale)).Status, new[] { 400, 409 });
    }

    [Fact]
    public async Task One_unit_reserved_by_two_employees_goes_to_one_of_them()
    {
        var unit = await api.NewUnitAsync((await api.NewFloorAsync(await api.NewCompanyAsync())).Floor);
        await api.MoveUnitAsync(unit, ApiFactory.MakeAvailable);
        var version = (await api.Admin.GetAsync($"units/{unit}")).Version;
        var results = await Task.WhenAll(Enumerable.Range(0, 5).Select(_ => api.Admin.PutAsync($"units/{unit}/commercial-status", new { status = "Reserved", version })));
        Assert.Single(results, x => x.Status == 200);
        Assert.All(results.Where(x => x.Status != 200), x => Assert.Contains(x.Code, new[] { "common.concurrency_conflict", "unit.invalid_commercial_transition" }));
    }

    [Fact]
    public async Task A_unit_is_not_published_while_its_only_image_is_deleted()
    {
        for (var round = 0; round < 5; round++)
        {
            var unit = await api.NewUnitAsync((await api.NewFloorAsync(await api.NewCompanyAsync())).Floor);
            await api.MoveUnitAsync(unit, ApiFactory.MakeAvailable);
            var photo = await api.AddPhotoAsync(unit);
            var version = (await api.Admin.GetAsync($"units/{unit}")).Version;
            await Task.WhenAll(api.Admin.PostAsync($"units/{unit}/publish", new { version }), api.Admin.DeleteAsync($"units/{unit}/media/{photo}"));
            Assert.Equal("Hidden", (await api.Admin.GetAsync($"units/{unit}")).Data.GetProperty("publicationStatus").GetString());
        }
    }

    [Fact]
    public async Task A_record_deleted_twice_at_once_is_deleted_once()
    {
        var unit = await api.NewUnitAsync((await api.NewFloorAsync(await api.NewCompanyAsync())).Floor);
        var results = await Task.WhenAll(Enumerable.Range(0, 4).Select(_ => api.Admin.DeleteAsync($"units/{unit}")));
        Assert.Single(results, x => x.Status == 200);
        Assert.All(results.Where(x => x.Status != 200), x => Assert.Contains(x.Status, new[] { 404, 409 }));
    }
}
