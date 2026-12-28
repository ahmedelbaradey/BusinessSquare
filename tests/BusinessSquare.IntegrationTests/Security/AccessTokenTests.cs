using System.Net.Http.Headers;
using System.Text;
using System.Text.Json.Nodes;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Xunit;

namespace BusinessSquare.IntegrationTests.Security;

/// <summary>Only a token this API signed, unchanged, unexpired and with a live session gets in.</summary>
public class AccessTokenTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    public static TheoryData<string, string, string, int, string?, string> Forged => new()
    {
        // what is wrong, issuer, audience, minutes left, session ("" keeps the real one), signing key
        { "another key", "BusinessSquare", "BusinessSquare", 5, "", "attackers-own-signing-key-0123456789-abcdef" },
        { "another issuer", "Evil", "BusinessSquare", 5, "", ApiFactory.JwtSecret },
        { "another audience", "BusinessSquare", "Evil", 5, "", ApiFactory.JwtSecret },
        { "expired", "BusinessSquare", "BusinessSquare", -5, "", ApiFactory.JwtSecret },
        { "an unknown session", "BusinessSquare", "BusinessSquare", 5, "5b0f3f0e-7f5f-4a8e-9c55-0d1d5d5f0001", ApiFactory.JwtSecret },
        { "a malformed session", "BusinessSquare", "BusinessSquare", 5, "' OR 1=1 --", ApiFactory.JwtSecret },
        { "no session", "BusinessSquare", "BusinessSquare", 5, null, ApiFactory.JwtSecret }
    };

    [Fact]
    public async Task A_token_rebuilt_without_changes_is_accepted() =>
        Assert.Equal(200, await StatusAsync(Rebuild("BusinessSquare", "BusinessSquare", 5, "", ApiFactory.JwtSecret)));

    [Theory, MemberData(nameof(Forged))]
    public async Task A_forged_token_is_refused(string wrong, string issuer, string audience, int minutes, string? session, string key) =>
        Assert.True(await StatusAsync(Rebuild(issuer, audience, minutes, session, key)) == 401, $"a token with {wrong} was accepted");

    [Fact]
    public async Task A_token_signed_with_another_algorithm_is_refused() =>
        Assert.Equal(401, await StatusAsync(Rebuild("BusinessSquare", "BusinessSquare", 5, "",
            ApiFactory.JwtSecret + ApiFactory.JwtSecret, SecurityAlgorithms.HmacSha512)));

    [Fact]
    public async Task An_unsigned_token_is_refused()
    {
        var payload = Real().Split('.')[1];
        foreach (var algorithm in new[] { "none", "None", "NONE", "" })
        {
            var header = Base64UrlEncoder.Encode($$"""{"alg":"{{algorithm}}","typ":"JWT"}""");
            Assert.Equal(401, await StatusAsync($"{header}.{payload}."));
            Assert.Equal(401, await StatusAsync($"{header}.{payload}.{Real().Split('.')[2]}"));
        }
    }

    [Fact]
    public async Task Editing_the_contents_breaks_the_signature()
    {
        var (client, _, _) = await api.NewUserAsync("TenantEmployee");
        var parts = client.Http.DefaultRequestHeaders.Authorization!.Parameter!.Split('.');
        var payload = JsonNode.Parse(Base64UrlEncoder.Decode(parts[1]))!.AsObject();
        payload["role"] = "SuperAdmin";
        payload["permission"] = new JsonArray("Units.View");
        Assert.Equal(401, await StatusAsync($"{parts[0]}.{Base64UrlEncoder.Encode(payload.ToJsonString())}.{parts[2]}"));
    }

    [Theory]
    [InlineData("Bearer", "")]
    [InlineData("Bearer", "x")]
    [InlineData("Bearer", "a.b.c")]
    [InlineData("Bearer", "....")]
    [InlineData("Basic", "YWRtaW46YWRtaW4=")]
    [InlineData("Negotiate", "x")]
    public async Task Anything_that_is_not_a_token_is_refused(string scheme, string value) => Assert.Equal(401, await StatusAsync(value, scheme));

    [Fact]
    public async Task A_very_long_token_is_refused() => Assert.Equal(401, await StatusAsync(new string('a', 100_000)));

    [Fact]
    public async Task A_token_in_the_address_or_a_cookie_does_not_count()
    {
        var http = api.CreateClient();
        Assert.Equal(401, (int)(await http.GetAsync($"/api/v1/auth/me?access_token={Real()}")).StatusCode);
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/auth/me");
        request.Headers.Add("Cookie", $"access_token={Real()}; Authorization=Bearer {Real()}");
        Assert.Equal(401, (int)(await http.SendAsync(request)).StatusCode);
    }

    [Fact]
    public async Task A_refresh_token_is_not_an_access_token_nor_the_other_way_round()
    {
        Assert.Equal(401, await StatusAsync(api.Admin.RefreshToken));
        Assert.Equal(422, (await api.Anonymous().PostAsync("auth/refresh", new { refreshToken = Real() })).Status);
    }

    private string Real() => api.Admin.Http.DefaultRequestHeaders.Authorization!.Parameter!;

    private string Rebuild(string issuer, string audience, int minutes, string? session, string key, string algorithm = SecurityAlgorithms.HmacSha256)
    {
        string[] replaced = ["iss", "aud", "exp", "nbf", "iat", "sid"];
        var real = new JsonWebToken(Real());
        var claims = real.Claims.Where(x => !replaced.Contains(x.Type)).GroupBy(x => x.Type)
            .ToDictionary(x => x.Key, x => x.Count() == 1 ? (object)x.First().Value : x.Select(c => c.Value).ToArray());
        if (session is not null) claims["sid"] = session == "" ? real.GetClaim("sid").Value : session;
        var expires = DateTime.UtcNow.AddMinutes(minutes);
        return new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = issuer, Audience = audience, Claims = claims, NotBefore = expires.AddMinutes(-15), IssuedAt = expires.AddMinutes(-15), Expires = expires,
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)), algorithm)
        });
    }

    private async Task<int> StatusAsync(string token, string scheme = "Bearer")
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/auth/me");
        request.Headers.Authorization = new AuthenticationHeaderValue(scheme, token);
        return (int)(await api.CreateClient().SendAsync(request)).StatusCode;
    }
}
