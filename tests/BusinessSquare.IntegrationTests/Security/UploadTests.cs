using System.Text;
using BusinessSquare.IntegrationTests.Samples;
using Xunit;

namespace BusinessSquare.IntegrationTests.Security;

public class UploadTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    private static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 1, 2, 3, 4, 5];
    private static readonly byte[] Pdf = "%PDF-1.7 plan"u8.ToArray();

    public static TheoryData<string, byte[]> Disguised => new()
    {
        { "a program", [0x4D, 0x5A, 0x90, 0, 3, 0, 0, 0, 4, 0, 0, 0] },
        { "a web page", Encoding.UTF8.GetBytes("<html><script>alert(1)</script></html>") },
        { "an SVG with a script", Encoding.UTF8.GetBytes("<svg xmlns='http://www.w3.org/2000/svg' onload='alert(1)'/>") },
        { "a zip archive", [0x50, 0x4B, 3, 4, 20, 0, 0, 0, 8, 0, 0, 0] },
        { "a shell script", Encoding.UTF8.GetBytes("#!/bin/sh\nrm -rf /tmp/x") },
        { "a GIF", Encoding.UTF8.GetBytes("GIF89a......") },
        { "half a PNG header", Png[..7] },
        { "a sound file with a RIFF header", Encoding.UTF8.GetBytes("RIFF....WAVEfmt ") },
        { "a PDF header that is not at the start", Encoding.UTF8.GetBytes(" %PDF-1.7") },
        { "one byte", [0xFF] }
    };

    [Theory, MemberData(nameof(Disguised))]
    public async Task A_file_that_only_pretends_to_be_a_picture_is_refused(string what, byte[] bytes)
    {
        var unit = await NewUnitAsync();
        foreach (var kind in new[] { "Image", "FloorPlan" })
        {
            var result = await UploadAsync(unit, kind, bytes, "photo.png", "image/png");
            Assert.True((result.Status, result.Code) == (422, "unit.unsupported_file"), $"{what} as {kind}: {result.Body}");
        }
    }

    [Theory]
    [InlineData("../../../etc/passwd", "passwd")]
    [InlineData("/etc/cron.d/job", "job")]
    [InlineData("photo.php.png", "photo.php.png")]
    [InlineData("مخطط الدور.png", "مخطط الدور.png")]
    [InlineData("a;b=c.png", "a;b=c.png")]
    public async Task A_file_name_is_only_ever_a_name(string sent, string kept)
    {
        var unit = await NewUnitAsync();
        var id = (await UploadAsync(unit, "Image", Png, sent)).Data.GetGuid();
        var media = (await api.Admin.GetAsync($"units/{unit}")).Data.GetProperty("media")[0];
        Assert.Equal(kept, media.GetProperty("fileName").GetString());
        Assert.StartsWith($"units/{unit:N}/", await api.ScalarAsync<string>($"SELECT \"StorageKey\" FROM inventory.\"UnitMedia\" WHERE \"Id\" = '{id}'"));
    }

    [Fact]
    public async Task A_download_is_an_attachment_that_browsers_will_not_reinterpret()
    {
        var unit = await NewUnitAsync();
        // Starts like a PDF, goes on like a web page.
        var id = (await UploadAsync(unit, "FloorPlan", "%PDF-1.7<script>alert(1)</script>"u8.ToArray(), "x.html", "text/html")).Data.GetGuid();
        var response = await api.Admin.Http.GetAsync($"/api/v1/units/{unit}/media/{id}");
        Assert.Equal("application/pdf", response.Content.Headers.ContentType!.MediaType);
        Assert.Equal("attachment", response.Content.Headers.ContentDisposition!.DispositionType);
        Assert.Equal("nosniff", Assert.Single(response.Headers.GetValues("X-Content-Type-Options")));
    }

    [Fact]
    public async Task An_empty_missing_or_unnamed_file_is_refused()
    {
        var unit = await NewUnitAsync();
        Assert.Contains((await UploadAsync(unit, "Image", [], "empty.png")).Status, new[] { 400, 422 });
        Assert.Equal(400, (await api.Admin.PostAsync($"units/{unit}/media", new MultipartFormDataContent { { new StringContent("Image"), "kind" } })).Status);
        Assert.Equal(400, (await UploadAsync(unit, "Castle", Png, "a.png")).Status);
        Assert.Equal(422, (await UploadAsync(unit, "Image", Png, new string('n', 201) + ".png")).Status);
    }

    [Fact]
    public async Task Many_uploads_at_once_cannot_exceed_the_limit_of_files()
    {
        var unit = await NewUnitAsync();
        var results = await Task.WhenAll(Enumerable.Range(0, 34).Select(i => UploadAsync(unit, "FloorPlan", Pdf, $"{i}.pdf")));
        Assert.Equal(30, results.Count(x => x.Status == 201));
        Assert.All(results.Where(x => x.Status != 201), x => Assert.Equal("unit.too_many_files", x.Code));
        Assert.Equal(30, (await api.Admin.GetAsync($"units/{unit}")).Data.GetProperty("media").GetArrayLength());
    }

    [Fact]
    public async Task Reading_units_does_not_allow_uploading_or_deleting()
    {
        var world = await World.CreateAsync(api);
        var (service, _, _) = await api.NewUserAsync("CustomerService", world.Company);
        var path = $"units/{world.Unit}/media";
        using var download = await service.Http.GetAsync($"/api/v1/{path}/{world.Media}");
        Assert.Equal(200, (int)download.StatusCode);
        Assert.Equal(403, (await service.PostAsync(path, World.File("FloorPlan", Pdf, "a.pdf"))).Status);
        Assert.Equal(403, (await service.DeleteAsync($"{path}/{world.Media}")).Status);
    }

    private async Task<Guid> NewUnitAsync() => await api.NewUnitAsync((await api.NewFloorAsync(await api.NewCompanyAsync())).Floor);

    private Task<ApiResult> UploadAsync(Guid unit, string kind, byte[] bytes, string name, string claimedType = "image/png") =>
        api.Admin.PostAsync($"units/{unit}/media", World.File(kind, bytes, name, claimedType));
}
