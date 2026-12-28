using System.Text.Json;
using Xunit;

namespace BusinessSquare.IntegrationTests.Endpoints;

[Collection(EndpointCollection.Name)]
public class RoleEndpointTests(ApiFactory api)
{
    [Fact, Covers("GET roles")]
    public async Task List_includes_the_system_roles()
    {
        var admin = await FindAsync("SuperAdmin");
        Assert.True(admin!.Value.GetProperty("isSystem").GetBoolean());
    }

    [Fact, Covers("POST roles")]
    public async Task Create_adds_a_role_people_can_hold()
    {
        var name = await NewRoleAsync("Units.View");
        var (user, _, _) = await api.NewUserAsync(name);
        Assert.Equal(200, (await user.GetAsync("units")).Status);
        Assert.Equal(403, (await user.GetAsync("owners")).Status);
        Assert.Equal(422, (await api.Admin.PostAsync("roles", new { name = "x", permissions = new[] { "Units.Teleport" } })).Status);
    }

    [Fact, Covers("PUT roles/{id}/permissions")]
    public async Task Set_permissions_replaces_the_old_ones()
    {
        var name = await NewRoleAsync("Units.View");
        var id = (await FindAsync(name))!.Value.GetProperty("id").GetGuid();
        Assert.Equal(200, (await api.Admin.PutAsync($"roles/{id}/permissions", new { permissions = new[] { "Owners.View" } })).Status);
        Assert.Equal("Owners.View", Assert.Single((await FindAsync(name))!.Value.GetProperty("permissions").EnumerateArray()).GetString());
    }

    [Fact, Covers("DELETE roles/{id}")]
    public async Task Delete_removes_a_role()
    {
        var name = await NewRoleAsync("Units.View");
        var id = (await FindAsync(name))!.Value.GetProperty("id").GetGuid();
        Assert.Equal(200, (await api.Admin.DeleteAsync($"roles/{id}")).Status);
        Assert.Null(await FindAsync(name));
    }

    private async Task<string> NewRoleAsync(params string[] permissions)
    {
        var name = api.Unique("Role");
        await api.Admin.CreateAsync("roles", new { name, permissions });
        return name;
    }

    private async Task<JsonElement?> FindAsync(string name)
    {
        var found = (await api.Admin.GetAsync("roles")).Data.EnumerateArray().Where(x => x.GetProperty("name").GetString() == name).ToList();
        return found.Count == 0 ? null : found[0];
    }
}
