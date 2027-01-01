using BusinessSquare.IntegrationTests.Samples;
using Xunit;

namespace BusinessSquare.IntegrationTests.EdgeCases;

/// <summary>The longest text a validator accepts must fit in the database, and one character more must be refused by name.</summary>
public class LimitTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    [Theory]
    [InlineData("POST organizations", "code:30 nameAr:200 nameEn:200 commercialRegistrationNumber:50 taxNumber:50")]
    [InlineData("POST tenants", "nameAr:200 nameEn:200 commercialRegistrationNumber:50 taxNumber:50 contactPhone:30 contactEmail:256")]
    [InlineData("POST owners", "details.nameAr:200 details.nameEn:200 details.identificationNumber:50 details.phone:30 details.email:256")]
    [InlineData("POST properties", "code:30 details.nameAr:200 details.nameEn:200 details.descriptionAr:4000 details.descriptionEn:4000 details.governorate:100 details.city:100 details.addressAr:500 details.addressEn:500")]
    [InlineData("POST properties/{id}/buildings", "code:30 nameAr:200 nameEn:200")]
    [InlineData("POST units", "code:30 details.nameAr:200 details.nameEn:200 details.descriptionAr:4000 details.descriptionEn:4000")]
    [InlineData("POST properties/{propertyId}/agreements", "referenceNumber:50")]
    [InlineData("POST public/viewing-requests", "name:200 email:256 company:200 notes:2000 page:500 utmSource:200 utmMedium:200 utmCampaign:200")]
    [InlineData("POST public/space-requests", "city:100 name:200 company:200 page:500 utmSource:200 utmMedium:200 utmCampaign:200")]
    [InlineData("POST roles", "name:100")]
    [InlineData("POST users", "fullName:200 phoneNumber:30 email:256")]
    [InlineData("PUT users/{id}/status", "reason:500")]
    public async Task Text_may_be_exactly_as_long_as_allowed(string operation, string limits)
    {
        var world = await World.CreateAsync(api);
        var (method, path) = (new HttpMethod(operation.Split(' ')[0]), world.Path(operation.Split(' ')[1]));
        foreach (var (field, max) in limits.Split(' ').Select(x => (x.Split(':')[0], int.Parse(x.Split(':')[1]))))
        {
            var longest = await api.Admin.SendAsync(method, path, RequestSamples.Body(operation, world, api.Unique("L")).With(field, Text(field, max)));
            Assert.True(longest.Status is 200 or 201, $"{field} with {max}: {longest.Status} {longest.Body}");

            var tooLong = await api.Admin.SendAsync(method, path, RequestSamples.Body(operation, world, api.Unique("L")).With(field, Text(field, max + 1)));
            Assert.Equal(422, tooLong.Status);
            Assert.Contains(tooLong.Body.GetProperty("errors").EnumerateArray(),
                x => x.GetProperty("field").GetString() == field && x.GetProperty("code").GetString() == "validation.too_long");
        }
    }

    [Theory]
    [InlineData("0.01", 201)]
    [InlineData("999999.99", 201)]
    [InlineData("50.5", 201)]
    [InlineData("50.500", 201)]
    [InlineData("0", 422)]
    [InlineData("-0.01", 422)]
    [InlineData("0.001", 422)]
    [InlineData("1000000", 422)]
    [InlineData("\"50\"", 400)]
    public async Task A_units_area(string area, int status)
    {
        var (_, _, floor) = await api.NewFloorAsync(await api.NewCompanyAsync());
        var json = $$$"""{"floorId":"{{{floor}}}","code":"A","details":{"type":"DayOffice","areaSqm":{{{area}}}}}""";
        Assert.Equal(status, (await api.Admin.PostAsync("units", new StringContent(json, System.Text.Encoding.UTF8, "application/json"))).Status);
    }

    [Theory]
    [InlineData(-10, 201)]
    [InlineData(0, 201)]
    [InlineData(200, 201)]
    [InlineData(-11, 422)]
    [InlineData(201, 422)]
    public async Task A_floors_number(int number, int status)
    {
        var property = await api.NewPropertyAsync(await api.NewCompanyAsync());
        var building = await api.Admin.CreateAsync($"properties/{property}/buildings", new { code = "B1", nameAr = "مبنى", nameEn = "Building" });
        Assert.Equal(status, (await api.Admin.PostAsync($"properties/{property}/buildings/{building}/floors", new { number })).Status);
    }

    [Theory]
    [InlineData(90.0, 180.0, 201)]
    [InlineData(-90.0, -180.0, 201)]
    [InlineData(0.0, 0.0, 201)]
    [InlineData(90.1, 0.0, 422)]
    [InlineData(0.0, -180.1, 422)]
    [InlineData(30.0, null, 422)]
    [InlineData(null, 31.0, 422)]
    [InlineData(null, null, 201)]
    public async Task A_propertys_position(double? latitude, double? longitude, int status)
    {
        var world = World.Missing() with { Company = await api.NewCompanyAsync() };
        var body = RequestSamples.Body("POST properties", world, "P").With("details.latitude", latitude).With("details.longitude", longitude);
        Assert.Equal(status, (await api.Admin.PostAsync("properties", body)).Status);
    }

    [Theory]
    [InlineData("مبنى")]
    [InlineData("A 1")]
    [InlineData("A/1")]
    [InlineData("A_1")]
    [InlineData("A.1")]
    [InlineData("A-1\n")]
    [InlineData("<b>")]
    public async Task A_code_has_only_latin_letters_digits_and_dashes(string code) =>
        Assert.Equal(422, (await api.Admin.PostAsync("organizations", new { code, nameAr = "x", nameEn = "x" })).Status);

    private static string Text(string field, int length) =>
        field.EndsWith("mail") ? Unique("m", length - "@test.local".Length) + "@test.local" : Unique(field is "code" or "name" ? "C" : "ن", length);

    /// <summary>Text of an exact length that no other test has used.</summary>
    private static string Unique(string filler, int length) => Guid.NewGuid().ToString("N")[..12] + string.Concat(Enumerable.Repeat(filler, length - 12));
}
