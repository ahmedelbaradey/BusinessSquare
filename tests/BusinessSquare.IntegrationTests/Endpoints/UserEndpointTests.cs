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

    [Fact]
    public async Task Get_names_the_organizations_the_user_works_for()
    {
        var company = await api.NewCompanyAsync();
        var (_, id, _) = await api.NewUserAsync("Finance", company);
        var organization = Assert.Single((await api.Admin.GetAsync($"users/{id}")).Data.GetProperty("organizationRoles").EnumerateArray());
        Assert.Equal((company, "Company"), (organization.GetProperty("organizationId").GetGuid(), organization.GetProperty("organizationName").GetProperty("en").GetString()));
    }

    [Fact, Covers("PUT users/{id}")]
    public async Task Update_changes_the_profile_and_nothing_else()
    {
        var (user, id, email) = await api.NewUserAsync("Finance");
        Assert.Equal(200, (await api.Admin.PutAsync($"users/{id}", new { fullName = " Sara Adel ", phoneNumber = "0100", preferredLanguage = "ar", email = "other@test.local" })).Status);
        var after = (await api.Admin.GetAsync($"users/{id}")).Data;
        Assert.Equal(("Sara Adel", "0100", "ar", email), (after.GetProperty("fullName").GetString(), after.GetProperty("phoneNumber").GetString(),
            after.GetProperty("preferredLanguage").GetString(), after.GetProperty("email").GetString()));
        Assert.Equal(200, (await user.GetAsync("auth/me")).Status);
    }

    [Fact, Covers("POST users")]
    public async Task Create_refuses_an_email_already_in_use()
    {
        var (_, _, email) = await api.NewUserAsync("Finance");
        var again = await api.Admin.PostAsync("users", new
        {
            fullName = "Copy", email, preferredLanguage = "en", password = ApiFactory.Password, roles = Array.Empty<string>(),
            organizationRoles = RoleChoice.In("Finance", await api.NewCompanyAsync())
        });
        Assert.InRange(again.Status, 409, 422);
    }

    [Fact, Covers("PUT users/{id}/roles")]
    public async Task Set_roles_replaces_the_old_ones()
    {
        var (first, second) = (await api.NewCompanyAsync(), await api.NewCompanyAsync());
        var (user, id, email) = await api.NewUserAsync("Finance", first);
        Assert.Equal(200, (await api.Admin.PutAsync($"users/{id}/roles", RoleChoice.Only("OperationsManager", second))).Status);
        var place = Assert.Single((await api.Admin.GetAsync($"users/{id}")).Data.GetProperty("organizationRoles").EnumerateArray());
        Assert.Equal(second, place.GetProperty("organizationId").GetGuid());
        Assert.Equal("OperationsManager", Assert.Single(place.GetProperty("roles").EnumerateArray()).GetString());

        Assert.Equal(401, (await user.GetAsync("organizations")).Status);
        user = await api.SignInAsync(email);
        Assert.Equal((200, 404), ((await user.GetAsync($"organizations/{second}")).Status, (await user.GetAsync($"organizations/{first}")).Status));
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
