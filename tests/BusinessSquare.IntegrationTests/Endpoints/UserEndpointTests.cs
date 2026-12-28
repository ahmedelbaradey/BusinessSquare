using Xunit;

namespace BusinessSquare.IntegrationTests.Endpoints;

[Collection(EndpointCollection.Name)]
public class UserEndpointTests(ApiFactory api)
{
    [Fact, Covers("GET users")]
    public async Task List_finds_a_user_by_email()
    {
        var (_, id, email) = await api.NewUserAsync("Finance");
        var found = await api.Admin.GetAsync($"users?search={email}");
        Assert.Equal(1, found.Total);
        Assert.Equal(id, found.Data.GetProperty("items")[0].GetProperty("id").GetGuid());
    }

    [Fact, Covers("GET users/{id}")]
    public async Task Get_returns_the_user()
    {
        var (_, id, email) = await api.NewUserAsync("Finance");
        Assert.Equal(email, (await api.Admin.GetAsync($"users/{id}")).Data.GetProperty("email").GetString());
    }

    [Fact, Covers("POST users")]
    public async Task Create_refuses_an_email_already_in_use()
    {
        var (_, _, email) = await api.NewUserAsync("Finance");
        var again = await api.Admin.PostAsync("users", new
        {
            fullName = "Copy", email, preferredLanguage = "en", password = ApiFactory.Password, roles = new[] { "Finance" }, organizationIds = Array.Empty<Guid>()
        });
        Assert.InRange(again.Status, 409, 422);
    }

    [Fact, Covers("PUT users/{id}/roles")]
    public async Task Set_roles_replaces_the_old_ones()
    {
        var (_, id, _) = await api.NewUserAsync("Finance");
        Assert.Equal(200, (await api.Admin.PutAsync($"users/{id}/roles", new { roles = new[] { "Operations" } })).Status);
        Assert.Equal("Operations", Assert.Single((await api.Admin.GetAsync($"users/{id}")).Data.GetProperty("roles").EnumerateArray()).GetString());
    }

    [Fact, Covers("PUT users/{id}/memberships")]
    public async Task Set_memberships_decides_what_the_user_sees()
    {
        var company = await api.NewCompanyAsync();
        var (user, id, _) = await api.NewUserAsync("Finance");
        Assert.Equal(0, (await user.GetAsync("organizations")).Total);
        Assert.Equal(200, (await api.Admin.PutAsync($"users/{id}/memberships", new { organizationIds = new[] { company } })).Status);
        Assert.Equal(1, (await user.GetAsync("organizations")).Total);
    }

    [Fact, Covers("PUT users/{id}/status")]
    public async Task Set_status_suspends_and_reactivates()
    {
        var (_, id, email) = await api.NewUserAsync("Finance");
        Assert.Equal(422, (await api.Admin.PutAsync($"users/{id}/status", new { status = "Suspended" })).Status);
        Assert.Equal(200, (await api.Admin.PutAsync($"users/{id}/status", new { status = "Suspended", reason = "On leave" })).Status);
        Assert.Equal(401, (await api.Anonymous().PostAsync("auth/sign-in", new { email, password = ApiFactory.Password })).Status);
        Assert.Equal(200, (await api.Admin.PutAsync($"users/{id}/status", new { status = "Active" })).Status);
        await api.SignInAsync(email);
    }
}
