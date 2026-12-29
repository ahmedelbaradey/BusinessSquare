using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using BusinessSquare.IntegrationTests.Samples;
using Xunit;

namespace BusinessSquare.IntegrationTests.Security;

/// <summary>Bodies, filters and ids that make no sense at all.</summary>
public class HostileShapeTests(ApiFactory api) : HostileRequests(api)
{
    public static TheoryData<string> Operations => new(RequestSamples.Operations);

    [Theory, MemberData(nameof(Operations))]
    public async Task No_shape_of_body_breaks_an_endpoint(string operation)
    {
        var world = await World.CreateAsync(Api);
        var (method, template) = (operation.Split(' ')[0], operation.Split(' ')[1]);
        var broken = new List<string>();
        var deep = string.Concat(Enumerable.Repeat("{\"a\":", 200)) + "1" + new string('}', 200);
        foreach (var body in new[] { "", " ", "null", "[]", "{}", "\"x\"", "1", "{", "{\"a\":1,}", "{'a':1}", "<xml/>", deep, "\ufeff{}", "{\"version\":1,\"version\":2}" })
            await SendAsync(method, world.Path(template), body, Short(body), broken);

        var sample = RequestSamples.Body(operation, world, Api.Unique("H"));
        foreach (var field in sample.Select(x => x.Key).ToList())
        {
            var without = JsonNode.Parse(sample.ToJsonString())!.AsObject();
            without.Remove(field);
            await SendAsync(method, world.Path(template), without.ToJsonString(), $"without {field}", broken);
        }
        Assert.True(broken.Count == 0, $"{operation}\n{string.Join('\n', broken)}");
    }

    [Theory]
    [InlineData("users", "Page PageSize Search")]
    [InlineData("organizations", "Page PageSize Search")]
    [InlineData("tenants", "Page PageSize Search")]
    [InlineData("owners", "Page PageSize Search")]
    [InlineData("properties", "Page PageSize Search OrganizationId IsActive")]
    [InlineData("properties/names", "Page PageSize Search PropertyId")]
    [InlineData("agreements", "Page PageSize Search Type Status")]
    [InlineData("units", "Page PageSize Search PropertyId FloorId Type PhysicalStatus AvailabilityStatus CommercialStatus PublicationStatus")]
    [InlineData("leads", "Page PageSize Search Assigned Delivery EmployeeId")]
    [InlineData("my-leads", "Page PageSize Search")]
    [InlineData("viewings", "To=2027-01-31&From From=2027-01-01&To")]
    [InlineData("my-viewings", "To=2027-01-31&From From=2027-01-01&To")]
    [InlineData("public/units", "Page PageSize Search City Type AreaFrom AreaBelow SimilarTo")]
    public async Task No_filter_breaks_a_list(string list, string filters)
    {
        string[] values =
        [
            "", " ", "0", "-1", "99999999999999999999", "1.5", "NaN", "null", "true", "%00", "a%00b", "%25", "_", "%5C", "%27", "%27%20OR%201=1--", "%C3%28", "%ED%A0%80",
            "%F0%9F%8F%A2", new('x', 101), "00000000-0000-0000-0000-000000000000", "Page=1", "[]", "1&Page=2"
        ];
        var broken = new List<string>();
        foreach (var filter in filters.Split(' '))
        foreach (var value in values)
            await SendAsync("GET", $"{list}?{filter}={value}", null, $"{filter} = {Short(value)}", broken);
        Assert.True(broken.Count == 0, $"{list}\n{string.Join('\n', broken)}");
    }

    [Theory]
    [InlineData("units/not-a-guid")]
    [InlineData("units/00000000-0000-0000-0000-000000000000")]
    [InlineData("units/1")]
    [InlineData("units/..%2F..%2Fetc%2Fpasswd")]
    [InlineData("units/%27%20OR%201=1")]
    [InlineData("properties/{00000000-0000-0000-0000-000000000000}")]
    public async Task An_id_that_cannot_exist_is_simply_not_found(string path)
    {
        var broken = new List<string>();
        Assert.Equal(HttpStatusCode.NotFound, await SendAsync("GET", path, null, path, broken));
        Assert.Empty(broken);
    }

    [Fact]
    public async Task Hidden_characters_are_explained_in_the_callers_language()
    {
        var result = await Api.Admin.PostAsync("roles", new { name = "Night\0shift", permissions = Array.Empty<string>() });
        Assert.Equal((422, "common.invalid_characters"), (result.Status, result.Code));
        Assert.False(string.IsNullOrWhiteSpace(result.Message));
    }
}
