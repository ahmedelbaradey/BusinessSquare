using Xunit;

namespace BusinessSquare.IntegrationTests.Security;

/// <summary>A refresh token is as good as a password for a week, so every way of ending a session must end it too.</summary>
public class SessionTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    private Task<ApiResult> RefreshAsync(ApiClient client) => api.Anonymous().PostAsync("auth/refresh", new { refreshToken = client.RefreshToken });

    [Fact]
    public async Task Signing_out_also_ends_the_refresh_token()
    {
        var (user, _, _) = await api.NewUserAsync("Finance");
        await user.PostAsync("auth/sign-out");
        Assert.Equal((401, "auth.invalid_refresh_token"), (await RefreshAsync(user)) is var r ? (r.Status, r.Code) : default);
        Assert.Equal(401, (await user.PostAsync("auth/sign-out")).Status);
    }

    [Fact]
    public async Task Changing_the_password_ends_refresh_tokens_elsewhere_and_the_old_password()
    {
        var (here, _, email) = await api.NewUserAsync("Finance");
        var elsewhere = await api.SignInAsync(email);
        const string changed = "Another-Passw0rd!";
        Assert.Equal(200, (await here.PostAsync("auth/change-password", new { currentPassword = ApiFactory.Password, newPassword = changed })).Status);
        Assert.Equal((401, 200), ((await RefreshAsync(elsewhere)).Status, (await RefreshAsync(here)).Status));
        Assert.Equal(401, (await api.Anonymous().PostAsync("auth/sign-in", new { email, password = ApiFactory.Password })).Status);
        Assert.Equal(200, (await api.Anonymous().PostAsync("auth/sign-in", new { email, password = changed })).Status);
    }

    [Fact]
    public async Task A_suspended_user_cannot_refresh_or_sign_in_until_reactivated_and_old_sessions_stay_ended()
    {
        var (user, id, email) = await api.NewUserAsync("Finance");
        await api.Admin.PutAsync($"users/{id}/status", new { status = "Suspended", reason = "Left" });
        Assert.Equal(401, (await RefreshAsync(user)).Status);
        var refused = await api.Anonymous().PostAsync("auth/sign-in", new { email, password = ApiFactory.Password });
        Assert.Equal((401, "auth.invalid_credentials"), (refused.Status, refused.Code));

        await api.Admin.PutAsync($"users/{id}/status", new { status = "Active" });
        Assert.Equal(401, (await user.GetAsync("auth/me")).Status);
        Assert.Equal(200, (await (await api.SignInAsync(email)).GetAsync("auth/me")).Status);
    }

    [Fact]
    public async Task An_expired_session_ends_both_tokens()
    {
        var (user, id, _) = await api.NewUserAsync("Finance");
        await api.ExecuteAsync($"UPDATE identity.\"UserSessions\" SET \"ExpiresAt\" = now() - interval '1 second' WHERE \"UserId\" = '{id}'");
        Assert.Equal((401, 401), ((await user.GetAsync("auth/me")).Status, (await RefreshAsync(user)).Status));
    }

    [Fact]
    public async Task Sessions_are_listed_for_their_owner_only_and_signing_out_others_keeps_this_one()
    {
        var (first, _, email) = await api.NewUserAsync("Finance");
        var second = await api.SignInAsync(email);
        Assert.Equal(2, (await first.GetAsync("auth/sessions")).Data.GetArrayLength());
        Assert.Equal(200, (await first.PostAsync("auth/sessions/sign-out-others")).Status);
        Assert.Equal((200, 401), ((await first.GetAsync("auth/me")).Status, (await second.GetAsync("auth/me")).Status));
        Assert.Equal(1, (await first.GetAsync("auth/sessions")).Data.GetArrayLength());
    }

    [Theory]
    [InlineData("short1!A")]
    [InlineData("alllowercase1!")]
    [InlineData("ALLUPPERCASE1!")]
    [InlineData("NoDigitsHere!")]
    [InlineData("NoSymbols123")]
    [InlineData("كلمةسرطويلةجدا")]
    public async Task A_weak_password_is_refused_with_a_reason(string password)
    {
        var (user, _, _) = await api.NewUserAsync("Finance");
        Assert.Equal("auth.weak_password", (await user.PostAsync("auth/change-password", new { currentPassword = ApiFactory.Password, newPassword = password })).Code);
        var created = await api.Admin.PostAsync("users", new { fullName = "x", email = $"{api.Unique("weak")}@test.local", preferredLanguage = "en", password,
            roles = Array.Empty<string>(), organizationRoles = RoleChoice.In("Finance", await api.NewCompanyAsync()) });
        Assert.Equal("auth.weak_password", created.Code);
    }

    [Fact]
    public async Task An_email_is_the_same_account_whatever_its_case()
    {
        var (_, _, email) = await api.NewUserAsync("Finance");
        Assert.Equal(200, (await api.Anonymous().PostAsync("auth/sign-in", new { email = email.ToUpperInvariant(), password = ApiFactory.Password })).Status);
        var again = await api.Admin.PostAsync("users", new { fullName = "x", email = email.ToUpperInvariant(), preferredLanguage = "en", password = ApiFactory.Password,
            roles = Array.Empty<string>(), organizationRoles = RoleChoice.In("Finance", await api.NewCompanyAsync()) });
        Assert.Equal((409, "user.duplicate_email"), (again.Status, again.Code));
    }

    [Fact]
    public async Task Four_wrong_passwords_and_a_right_one_start_the_count_again()
    {
        var (_, _, email) = await api.NewUserAsync("Finance");
        for (var round = 0; round < 2; round++)
        {
            for (var i = 0; i < 4; i++) await api.Anonymous().PostAsync("auth/sign-in", new { email, password = "wrong" });
            await api.SignInAsync(email);
        }
    }
}
