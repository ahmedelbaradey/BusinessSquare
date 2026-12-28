using System.Net;
using Xunit;

namespace BusinessSquare.IntegrationTests.Security;

/// <summary>What the API must never say.</summary>
public class DisclosureTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    [Theory]
    [InlineData("/openapi/v1.json")]
    [InlineData("/swagger")]
    [InlineData("/swagger/index.html")]
    [InlineData("/appsettings.json")]
    [InlineData("/.env")]
    [InlineData("/.git/config")]
    [InlineData("/storage/")]
    public async Task Internals_are_not_served_outside_development(string path)
    {
        Assert.NotEqual(HttpStatusCode.OK, (await api.CreateClient().GetAsync(path)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await api.Admin.Http.GetAsync(path)).StatusCode);
    }

    [Fact]
    public async Task Users_are_described_without_their_secrets()
    {
        var (_, id, _) = await api.NewUserAsync("Finance");
        foreach (var path in new[] { $"users/{id}", "users", "auth/me", "auth/sessions" })
        {
            var text = (await api.Admin.GetAsync(path)).Body.GetRawText();
            foreach (var secret in new[] { "hash", "stamp", "password", "refreshToken", "lockout", "accessFailed" })
                Assert.DoesNotContain(secret, text, StringComparison.OrdinalIgnoreCase);
        }
    }

    [Fact]
    public async Task An_unexpected_failure_says_nothing_about_its_cause()
    {
        await using var broken = new ApiFactory();
        await broken.InitializeAsync();
        await broken.NewOwnerAsync(await broken.NewCompanyAsync());
        await broken.ExecuteAsync("ALTER TABLE ownership.\"Owners\" RENAME COLUMN \"Phone\" TO \"Mobile\"");
        var result = await broken.Admin.GetAsync("owners");
        Assert.Equal((500, "common.server_error"), (result.Status, result.Code));
        foreach (var detail in new[] { "Phone", "Npgsql", "SELECT", " at ", "Exception", "42703" })
            Assert.DoesNotContain(detail, result.Body.GetRawText());
    }

    [Theory]
    [InlineData("TRACE")]
    [InlineData("CONNECT")]
    [InlineData("PROPFIND")]
    public async Task Unusual_methods_are_refused(string method)
    {
        using var response = await api.Admin.Http.SendAsync(new HttpRequestMessage(new HttpMethod(method), "/api/v1/units"));
        Assert.Contains((int)response.StatusCode, new[] { 400, 404, 405 });
    }

    [Fact]
    public async Task Another_website_is_not_invited_to_read_answers()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/units");
        request.Headers.Add("Origin", "https://evil.example");
        using var response = await api.Admin.Http.SendAsync(request);
        Assert.False(response.Headers.Contains("Access-Control-Allow-Origin"));
    }
}
