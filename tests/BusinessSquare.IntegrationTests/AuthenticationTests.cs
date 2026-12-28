using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace BusinessSquare.IntegrationTests;

public class AuthenticationTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Every_endpoint_except_sign_in_refresh_and_health_needs_a_token()
    {
        var endpoints = api.Services.GetRequiredService<EndpointDataSource>().Endpoints.OfType<RouteEndpoint>().ToList();
        var open = endpoints.Where(x => x.Metadata.GetMetadata<IAllowAnonymous>() is not null).Select(x => x.RoutePattern.RawText!.TrimStart('/')).Order();
        Assert.Equal(["api/v1/auth/refresh", "api/v1/auth/sign-in", "health/live", "health/ready"], open);

        var http = api.CreateClient();
        var closed = endpoints.Where(x => x.Metadata.GetMetadata<IAllowAnonymous>() is null).ToList();
        Assert.True(closed.Count > 40);
        foreach (var endpoint in closed)
        {
            var path = System.Text.RegularExpressions.Regex.Replace(endpoint.RoutePattern.RawText!, @"\{[^}]+\}", Guid.NewGuid().ToString());
            var method = endpoint.Metadata.GetMetadata<HttpMethodMetadata>()!.HttpMethods[0];
            var response = await http.SendAsync(new HttpRequestMessage(new HttpMethod(method), "/" + path.TrimStart('/')));
            Assert.True(response.StatusCode == HttpStatusCode.Unauthorized, $"{method} {path} answered {response.StatusCode}");
        }
    }

    [Fact]
    public async Task Wrong_password_and_unknown_email_look_the_same()
    {
        var known = await api.Anonymous().PostAsync("auth/sign-in", new { email = ApiFactory.AdminEmail, password = "wrong" });
        var unknown = await api.Anonymous().PostAsync("auth/sign-in", new { email = "nobody@test.local", password = "wrong" });
        Assert.Equal(401, known.Status);
        Assert.Equal(known.Body.GetRawText(), unknown.Body.GetRawText());
    }

    [Fact]
    public async Task Five_failures_lock_the_account_even_for_the_right_password()
    {
        var (_, _, email) = await api.NewUserAsync("Finance");
        for (var i = 0; i < 5; i++) await api.Anonymous().PostAsync("auth/sign-in", new { email, password = "wrong" });
        var result = await api.Anonymous().PostAsync("auth/sign-in", new { email, password = ApiFactory.Password });
        Assert.Equal((401, "auth.invalid_credentials"), (result.Status, result.Code));
    }

    [Fact]
    public async Task Refresh_rotates_the_token_and_late_reuse_ends_the_session()
    {
        var (client, id, _) = await api.NewUserAsync("Finance");
        var rotated = await api.Anonymous().PostAsync("auth/refresh", new { refreshToken = client.RefreshToken });
        Assert.Equal(200, rotated.Status);

        // A second tab racing with the old token is refused, but nobody is signed out.
        Assert.Equal(401, (await api.Anonymous().PostAsync("auth/refresh", new { refreshToken = client.RefreshToken })).Status);
        Assert.Equal(200, (await client.GetAsync("auth/me")).Status);

        // The same token turning up later means it was stolen.
        await api.ExecuteAsync($"UPDATE identity.\"UserRefreshTokens\" SET \"UsedAt\" = \"UsedAt\" - interval '5 minutes' WHERE \"UserId\" = '{id}' AND \"UsedAt\" IS NOT NULL");
        Assert.Equal(401, (await api.Anonymous().PostAsync("auth/refresh", new { refreshToken = client.RefreshToken })).Status);
        Assert.Equal(401, (await client.GetAsync("auth/me")).Status);
        var newest = rotated.Data.GetProperty("refreshToken").GetString();
        Assert.Equal(401, (await api.Anonymous().PostAsync("auth/refresh", new { refreshToken = newest })).Status);
    }

    [Fact]
    public async Task Of_many_simultaneous_refreshes_exactly_one_succeeds()
    {
        var (client, _, _) = await api.NewUserAsync("Finance");
        var results = await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => api.Anonymous().PostAsync("auth/refresh", new { refreshToken = client.RefreshToken })));
        Assert.Single(results, x => x.Status == 200);
    }

    [Fact]
    public async Task Refresh_tokens_are_stored_hashed()
    {
        var (client, id, _) = await api.NewUserAsync("Finance");
        var stored = await api.ScalarAsync<string>($"SELECT \"TokenHash\" FROM identity.\"UserRefreshTokens\" WHERE \"UserId\" = '{id}'");
        Assert.NotEqual(client.RefreshToken, stored);
        Assert.Equal(64, stored.Length);
    }

    [Fact]
    public async Task Signing_out_ends_only_this_session_at_once()
    {
        var (first, _, email) = await api.NewUserAsync("Finance");
        var second = await api.SignInAsync(email);
        Assert.Equal(200, (await first.PostAsync("auth/sign-out")).Status);
        Assert.Equal(401, (await first.GetAsync("auth/me")).Status);
        Assert.Equal(401, (await api.Anonymous().PostAsync("auth/refresh", new { refreshToken = first.RefreshToken })).Status);
        Assert.Equal(200, (await second.GetAsync("auth/me")).Status);
    }

    [Fact]
    public async Task Suspending_a_user_cuts_off_the_token_they_already_hold()
    {
        var (client, id, email) = await api.NewUserAsync("Finance");
        Assert.Equal(200, (await api.Admin.PutAsync($"users/{id}/status", new { status = "Suspended", reason = "Left the company" })).Status);
        Assert.Equal(401, (await client.GetAsync("auth/me")).Status);
        Assert.Equal(401, (await api.Anonymous().PostAsync("auth/sign-in", new { email, password = ApiFactory.Password })).Status);
    }

    [Fact]
    public async Task Changing_the_password_signs_out_other_devices()
    {
        var (here, _, email) = await api.NewUserAsync("Finance");
        var elsewhere = await api.SignInAsync(email);
        Assert.Equal("auth.wrong_password", (await here.PostAsync("auth/change-password", new { currentPassword = "nope", newPassword = "Another-Passw0rd!" })).Code);
        Assert.Equal(200, (await here.PostAsync("auth/change-password", new { currentPassword = ApiFactory.Password, newPassword = "Another-Passw0rd!" })).Status);
        Assert.Equal(200, (await here.GetAsync("auth/me")).Status);
        Assert.Equal(401, (await elsewhere.GetAsync("auth/me")).Status);
    }

    [Fact]
    public async Task The_last_super_admin_cannot_be_demoted()
    {
        var me = (await api.Admin.GetAsync("auth/me")).Data.GetProperty("id").GetGuid();
        Assert.Equal("user.last_super_admin", (await api.Admin.PutAsync($"users/{me}/roles", new { roles = new[] { "Finance" } })).Code);
    }

    [Fact]
    public async Task Messages_follow_the_request_language()
    {
        var client = api.Anonymous();
        client.Http.DefaultRequestHeaders.AcceptLanguage.ParseAdd("ar");
        var result = await client.PostAsync("auth/sign-in", new { email = "nobody@test.local", password = "wrong" });
        Assert.Contains("كلمة المرور", result.Message);
    }
}

public class ThrottledApiFactory : ApiFactory
{
    protected override int AuthRequestsPerMinute => 3;
}

public class RateLimitTests(ThrottledApiFactory api) : IClassFixture<ThrottledApiFactory>
{
    [Fact]
    public async Task Repeated_sign_in_attempts_are_throttled()
    {
        var results = new List<int>();
        for (var i = 0; i < 6; i++) results.Add((await api.Anonymous().PostAsync("auth/sign-in", new { email = "x@test.local", password = "x" })).Status);
        Assert.Contains(429, results);
    }
}
