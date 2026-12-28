using System.Net.Http.Headers;
using BusinessSquare.IntegrationTests;
using Xunit;
using Xunit.Abstractions;

namespace BusinessSquare.EndToEndTests.Journeys;

/// <summary>Restarts the server, so it cannot run against one that is already in use.</summary>
[Trait("Needs", "OwnServer")]
public class KeepingRecordsTests(TestedSystem system, ITestOutputHelper output) : Journey(system, output)
{
    [Fact]
    public async Task Records_files_and_sessions_survive_a_restart()
    {
        Step("A floor plan is uploaded");
        var company = await OpenCompanyAsync();
        var manager = (await HireAsync("Management", company)).Api;
        var unit = await AddUnitAsync(manager, await AddFloorAsync(manager, await AddPropertyAsync(manager, company, $"P-{Run}")), "101");
        var plan = "%PDF-1.7\n"u8.ToArray().Concat(Enumerable.Range(0, 200_000).Select(x => (byte)x)).ToArray();
        var file = new ByteArrayContent(plan);
        file.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
        var media = await manager.CreateAsync($"units/{unit}/media", new MultipartFormDataContent { { new StringContent("FloorPlan"), "kind" }, { file, "file", "مخطط.pdf" } });

        Step("The server stops and starts again");
        await System.RestartAsync();

        Step("The manager carries on without signing in, and the file is byte for byte the same");
        Assert.Equal("مخطط.pdf", (await UnitAsync(manager, unit)).GetProperty("media")[0].GetProperty("fileName").GetString());
        Assert.Equal(plan, await manager.Http.GetByteArrayAsync($"/api/v1/units/{unit}/media/{media}"));

        Step("Deleting it makes it unavailable");
        Is(200, await manager.DeleteAsync($"units/{unit}/media/{media}"));
        Is(404, await manager.GetAsync($"units/{unit}/media/{media}"));
    }
}
