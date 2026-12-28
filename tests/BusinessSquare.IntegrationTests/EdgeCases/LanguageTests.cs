using Xunit;

namespace BusinessSquare.IntegrationTests.EdgeCases;

public class LanguageTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    private const string English = "Unit not found.", Arabic = "الوحدة غير موجودة.";

    [Theory]
    [InlineData(null, false)]
    [InlineData("en-US,en;q=0.9", false)]
    [InlineData("fr-FR", false)]
    [InlineData("ar", true)]
    [InlineData("ar-SA", true)]
    [InlineData("fr,ar;q=0.8,en;q=0.5", true)]
    [InlineData("en;q=0.2,ar;q=0.9", true)]
    [InlineData("*", false)]
    [InlineData("not a language;;;", false)]
    [InlineData("xx-YY-ZZ-0123456789", false)]
    public async Task The_message_follows_the_callers_preference(string? header, bool arabic)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, $"/api/v1/units/{Guid.NewGuid()}");
        if (header is not null) request.Headers.TryAddWithoutValidation("Accept-Language", header);
        var body = await (await api.Admin.Http.SendAsync(request)).Content.ReadAsStringAsync();
        Assert.Equal(arabic ? Arabic : English, System.Text.Json.JsonDocument.Parse(body).RootElement.GetProperty("message").GetString());
    }

    [Theory]
    [InlineData("ar")]
    [InlineData("ar-EG")]
    [InlineData("en")]
    public async Task Numbers_and_dates_are_read_and_written_the_same_way_in_every_language(string language)
    {
        var company = await api.NewCompanyAsync();
        var client = await api.SignInAsync(ApiFactory.AdminEmail);
        client.Http.DefaultRequestHeaders.AcceptLanguage.ParseAdd(language);
        var (_, _, floor) = await api.NewFloorAsync(company);
        var unit = await client.CreateAsync("units", new { floorId = floor, code = "U", details = new { type = "DayOffice", areaSqm = 1234.56 } });
        Assert.Contains("1234.56", (await client.GetAsync($"units/{unit}")).Body.GetRawText());

        var property = await api.NewPropertyAsync(company);
        await client.CreateAsync($"properties/{property}/ownerships", new { ownerId = await api.NewOwnerAsync(company), sharePercentage = 12.5, effectiveFrom = "2026-01-31" });
        Assert.Contains("\"2026-01-31\"", (await client.GetAsync($"properties/{property}/ownerships")).Body.GetRawText());
    }

    [Fact]
    public async Task Text_comes_back_exactly_as_it_was_written()
    {
        var company = await api.NewCompanyAsync();
        foreach (var name in new[] { "شركة «النيل» — ٢٠٢٦", "<script>alert(1)</script>", "O'Brien & Söhne \"GmbH\"", "👩‍👩‍👧‍👦 🏢", "{{7*7}} ${7*7}", "=1+1", "  spaces  ", "line\nbreak\ttab" })
        {
            var id = await api.Admin.CreateAsync("tenants", new { servicingOrganizationId = company, nameAr = name, nameEn = name });
            Assert.Equal(name, (await api.Admin.GetAsync($"tenants/{id}")).Data.GetProperty("nameAr").GetString());
        }
    }
}
