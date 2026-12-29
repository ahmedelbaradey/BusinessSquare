using Xunit;

namespace BusinessSquare.IntegrationTests.Endpoints;

[Collection(EndpointCollection.Name)]
public class AuthEndpointTests(ApiFactory api)
{
    [Fact, Covers("POST auth/sign-in")]
    public async Task Sign_in_returns_tokens_that_work()
    {
        var (_, _, email) = await api.NewUserAsync("Finance");
        var client = await api.SignInAsync(email);
        Assert.Equal(200, (await client.GetAsync("auth/me")).Status);
    }

    [Fact, Covers("POST auth/refresh")]
    public async Task Refresh_returns_a_new_pair_of_tokens()
    {
        var (client, _, _) = await api.NewUserAsync("Finance");
        var renewed = await api.Anonymous().PostAsync("auth/refresh", new { refreshToken = client.RefreshToken });
        Assert.NotEqual(client.RefreshToken, renewed.Data.GetProperty("refreshToken").GetString());
        client.UseToken(renewed.Data.GetProperty("accessToken").GetString()!);
        Assert.Equal(200, (await client.GetAsync("auth/me")).Status);
        Assert.Equal((401, "auth.invalid_refresh_token"), await RefreshWith("made-up"));
    }

    [Fact, Covers("GET auth/me")]
    public async Task Me_describes_the_signed_in_user()
    {
        var company = await api.NewCompanyAsync();
        var (client, id, email) = await api.NewUserAsync("Finance", company);
        var me = (await client.GetAsync("auth/me")).Data;
        Assert.Equal((id, email, false), (me.GetProperty("id").GetGuid(), me.GetProperty("email").GetString(), me.GetProperty("isSuperAdmin").GetBoolean()));
        Assert.Equal(company, Assert.Single(me.GetProperty("organizationPermissions").EnumerateArray()).GetProperty("organizationId").GetGuid());
        Assert.Contains("Agreements.View", me.GetProperty("permissions").EnumerateArray().Select(x => x.GetString()));
    }

    [Fact, Covers("POST auth/change-password")]
    public async Task Change_password_replaces_the_old_one()
    {
        var (client, _, email) = await api.NewUserAsync("Finance");
        var body = new { currentPassword = ApiFactory.Password, newPassword = "Another-Passw0rd!" };
        Assert.Equal(200, (await client.PostAsync("auth/change-password", body)).Status);
        Assert.Equal(401, (await api.Anonymous().PostAsync("auth/sign-in", new { email, password = ApiFactory.Password })).Status);
        Assert.Equal(200, (await api.Anonymous().PostAsync("auth/sign-in", new { email, password = body.newPassword })).Status);
    }

    [Fact, Covers("GET auth/sessions")]
    public async Task Sessions_lists_each_sign_in()
    {
        var (client, _, email) = await api.NewUserAsync("Finance");
        await api.SignInAsync(email);
        Assert.Equal(2, (await client.GetAsync("auth/sessions")).Data.GetArrayLength());
    }

    [Fact, Covers("POST auth/sessions/sign-out-others")]
    public async Task Signing_out_others_keeps_only_this_session()
    {
        var (here, _, email) = await api.NewUserAsync("Finance");
        var elsewhere = await api.SignInAsync(email);
        Assert.Equal(200, (await here.PostAsync("auth/sessions/sign-out-others")).Status);
        Assert.Equal(401, (await elsewhere.GetAsync("auth/me")).Status);
        Assert.Equal(1, (await here.GetAsync("auth/sessions")).Data.GetArrayLength());
    }

    [Fact, Covers("POST auth/sign-out")]
    public async Task Sign_out_ends_the_session()
    {
        var (client, _, _) = await api.NewUserAsync("Finance");
        Assert.Equal(200, (await client.PostAsync("auth/sign-out")).Status);
        Assert.Equal(401, (await client.GetAsync("auth/me")).Status);
    }

    private async Task<(int, string?)> RefreshWith(string refreshToken)
    {
        var result = await api.Anonymous().PostAsync("auth/refresh", new { refreshToken });
        return (result.Status, result.Code);
    }
}
