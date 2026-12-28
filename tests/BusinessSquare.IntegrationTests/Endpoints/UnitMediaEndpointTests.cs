using Xunit;

namespace BusinessSquare.IntegrationTests.Endpoints;

[Collection(EndpointCollection.Name)]
public class UnitMediaEndpointTests(ApiFactory api)
{
    private static readonly byte[] Plan = "%PDF-1.7 a floor plan"u8.ToArray();

    [Fact, Covers("POST units/{id}/media")]
    public async Task Upload_attaches_the_file_to_the_unit()
    {
        var (unit, media) = await UploadAsync();
        var file = Assert.Single((await api.Admin.GetAsync($"units/{unit}")).Data.GetProperty("media").EnumerateArray());
        Assert.Equal((media, "FloorPlan", "application/pdf"),
            (file.GetProperty("id").GetGuid(), file.GetProperty("kind").GetString(), file.GetProperty("contentType").GetString()));
    }

    [Fact, Covers("GET units/{id}/media/{mediaId}")]
    public async Task Download_returns_the_same_bytes()
    {
        var (unit, media) = await UploadAsync();
        var path = $"units/{unit}/media/{media}";
        using var response = await api.Admin.Http.GetAsync($"/api/v1/{path}");
        CallLog.Record("GET", path, (int)response.StatusCode);
        Assert.Equal(Plan, await response.Content.ReadAsByteArrayAsync());
    }

    [Fact, Covers("DELETE units/{id}/media/{mediaId}")]
    public async Task Delete_removes_the_file()
    {
        var (unit, media) = await UploadAsync();
        Assert.Equal(200, (await api.Admin.DeleteAsync($"units/{unit}/media/{media}")).Status);
        Assert.Equal(404, (await api.Admin.GetAsync($"units/{unit}/media/{media}")).Status);
    }

    private async Task<(Guid Unit, Guid Media)> UploadAsync()
    {
        var unit = await api.NewUnitAsync((await api.NewFloorAsync(await api.NewCompanyAsync())).Floor);
        var form = new MultipartFormDataContent { { new StringContent("FloorPlan"), "kind" }, { new ByteArrayContent(Plan), "file", "plan.pdf" } };
        return (unit, await api.Admin.CreateAsync($"units/{unit}/media", form));
    }
}
