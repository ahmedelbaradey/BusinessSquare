using System.Net.Http.Headers;
using Xunit;

namespace BusinessSquare.IntegrationTests;

public class PropertyAndInventoryTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    private static uint Version(ApiResult result) => result.Data.GetProperty("version").GetUInt32();

    [Fact]
    public async Task A_property_round_trips_with_its_structure_and_operator()
    {
        var company = await api.NewCompanyAsync();
        var (property, building, floor) = await api.NewFloorAsync(company);
        var data = (await api.Admin.GetAsync($"properties/{property}")).Data;
        Assert.Equal("برج", data.GetProperty("nameAr").GetString());
        Assert.Equal("Company", data.GetProperty("operatorName").GetProperty("en").GetString());
        var only = Assert.Single(data.GetProperty("buildings").EnumerateArray());
        Assert.Equal(building, only.GetProperty("id").GetGuid());
        Assert.Equal(floor, Assert.Single(only.GetProperty("floors").EnumerateArray()).GetProperty("id").GetGuid());
    }

    [Fact]
    public async Task Editing_a_stale_copy_is_refused()
    {
        var property = await api.NewPropertyAsync(await api.NewCompanyAsync());
        var version = Version(await api.Admin.GetAsync($"properties/{property}"));
        Task<ApiResult> Save(string name) => api.Admin.PutAsync($"properties/{property}", new { details = ApiFactory.PropertyDetails(name), isActive = true, version });

        Assert.Equal(200, (await Save("First")).Status);
        var second = await Save("Second");
        Assert.Equal((409, "common.concurrency_conflict"), (second.Status, second.Code));
        Assert.Equal("First", (await api.Admin.GetAsync($"properties/{property}")).Data.GetProperty("nameEn").GetString());
    }

    [Fact]
    public async Task Codes_are_unique_per_operator_and_free_again_after_deletion()
    {
        var (a, b) = (await api.NewCompanyAsync(), await api.NewCompanyAsync());
        Task<ApiResult> Create(Guid organization) => api.Admin.PostAsync("properties",
            new { operatorOrganizationId = organization, code = "SAME", operatingModel = "CompanyOwned", details = ApiFactory.PropertyDetails() });

        var first = await Create(a);
        Assert.Equal(201, first.Status);
        Assert.Equal((409, "common.duplicate"), ((await Create(a)) is var r ? (r.Status, r.Code) : default));
        Assert.Equal(201, (await Create(b)).Status);
        Assert.Equal(200, (await api.Admin.DeleteAsync($"properties/{first.Data.GetGuid()}")).Status);
        Assert.Equal(201, (await Create(a)).Status);
    }

    [Fact]
    public async Task Invalid_input_names_the_fields()
    {
        var result = await api.Admin.PostAsync("units", new { floorId = Guid.NewGuid(), code = "bad code!", details = new { type = "PrivateOffice", areaSqm = -1 } });
        Assert.Equal(422, result.Status);
        Assert.Equal(["code", "details.areaSqm"], result.Body.GetProperty("errors").EnumerateArray().Select(x => x.GetProperty("field").GetString()!).Order());
        Assert.Equal(422, (await api.Admin.GetAsync("units?pageSize=100000")).Status);
        Assert.Equal(400, (await api.Admin.PostAsync("units", new { details = new { type = "Castle" } })).Status);
    }

    [Fact]
    public async Task Structure_holding_units_cannot_be_deleted()
    {
        var (property, building, floor) = await api.NewFloorAsync(await api.NewCompanyAsync());
        var unit = await api.NewUnitAsync(floor);
        Assert.Equal("property.not_empty", (await api.Admin.DeleteAsync($"properties/{property}")).Code);
        Assert.Equal("building.not_empty", (await api.Admin.DeleteAsync($"properties/{property}/buildings/{building}")).Code);
        Assert.Equal("floor.not_empty", (await api.Admin.DeleteAsync($"properties/{property}/floors/{floor}")).Code);

        Assert.Equal(200, (await api.Admin.DeleteAsync($"units/{unit}")).Status);
        Assert.Equal(200, (await api.Admin.DeleteAsync($"properties/{property}/floors/{floor}")).Status);
        Assert.Equal(200, (await api.Admin.DeleteAsync($"properties/{property}/buildings/{building}")).Status);
        Assert.Equal(200, (await api.Admin.DeleteAsync($"properties/{property}")).Status);
        Assert.Equal(404, (await api.Admin.GetAsync($"properties/{property}")).Status);
    }

    /// <summary>No foreign key crosses modules, so the shared lock is what prevents orphans.</summary>
    [Fact]
    public async Task Creating_a_unit_while_its_floor_is_deleted_never_leaves_an_orphan()
    {
        var company = await api.NewCompanyAsync();
        for (var i = 0; i < 10; i++)
        {
            var (property, _, floor) = await api.NewFloorAsync(company);
            var create = api.Admin.PostAsync("units", new { floorId = floor, code = $"RACE-{i}", details = ApiFactory.UnitDetails() });
            var delete = api.Admin.DeleteAsync($"properties/{property}/floors/{floor}");
            var (created, deleted) = ((await create).Status, (await delete).Status);
            Assert.True((created, deleted) is (201, 422) or (404, 200), $"create {created}, delete {deleted}");
        }
    }

    [Fact]
    public async Task A_unit_moves_only_within_its_property()
    {
        var company = await api.NewCompanyAsync();
        var (property, building, floor) = await api.NewFloorAsync(company);
        var second = await api.Admin.CreateAsync($"properties/{property}/buildings/{building}/floors", new { number = 2 });
        var (_, _, elsewhere) = await api.NewFloorAsync(company);
        var unit = await api.NewUnitAsync(floor);
        Task<ApiResult> Move(Guid to, uint version) => api.Admin.PutAsync($"units/{unit}", new { floorId = to, details = ApiFactory.UnitDetails(80), version });

        var version = Version(await api.Admin.GetAsync($"units/{unit}"));
        Assert.Equal("unit.cannot_change_property", (await Move(elsewhere, version)).Code);
        Assert.Equal(200, (await Move(second, version)).Status);
        Assert.Equal(2, (await api.Admin.GetAsync($"units/{unit}")).Data.GetProperty("location").GetProperty("floorNumber").GetInt32());
    }

    [Fact]
    public async Task Dashboard_numbers_come_from_the_records()
    {
        var company = await api.NewCompanyAsync();
        var (_, _, floor) = await api.NewFloorAsync(company);
        await api.NewPropertyAsync(company);
        var units = new[] { await api.NewUnitAsync(floor), await api.NewUnitAsync(floor), await api.NewUnitAsync(floor) };
        await api.MoveUnitAsync(units[0], [.. ApiFactory.MakeAvailable, .. ApiFactory.Occupy]);
        await api.MoveUnitAsync(units[1], ApiFactory.MakeAvailable);

        var (user, _, _) = await api.NewUserAsync(ApiFactory.Everything, company);
        var data = (await user.GetAsync("dashboard/summary")).Data;
        int Read(string name) => data.GetProperty(name).GetInt32();
        Assert.Equal((2, 1, 3, 1, 1), (Read("totalProperties"), Read("totalBuildings"), Read("totalUnits"), Read("availableUnits"), Read("occupiedUnits")));
        Assert.Equal(33.3m, data.GetProperty("occupancyRate").GetDecimal());

        Assert.Equal(1, (await user.GetAsync("units?commercialStatus=Occupied")).Total);
        Assert.Equal(3, (await user.GetAsync("units?pageSize=2")).Total);
        Assert.Equal(1, (await user.GetAsync("units?pageSize=2&page=2")).Data.GetProperty("items").GetArrayLength());
    }

    [Fact]
    public async Task Publishing_follows_the_rules_and_ends_when_the_unit_is_taken()
    {
        var (_, _, floor) = await api.NewFloorAsync(await api.NewCompanyAsync());
        var unit = await api.NewUnitAsync(floor);
        var version = Version(await api.Admin.GetAsync($"units/{unit}"));
        Assert.Equal("unit.not_marketable", (await api.Admin.PostAsync($"units/{unit}/publish", new { version })).Code);
        await api.MoveUnitAsync(unit, ApiFactory.MakeAvailable);
        version = Version(await api.Admin.GetAsync($"units/{unit}"));
        Assert.Equal("unit.photo_required", (await api.Admin.PostAsync($"units/{unit}/publish", new { version })).Code);

        await api.MoveUnitAsync(unit, "photo", "publish");
        Assert.Equal("Published", (await api.Admin.GetAsync($"units/{unit}")).Data.GetProperty("publicationStatus").GetString());
        await api.MoveUnitAsync(unit, "commercial-status:Reserved");
        Assert.Equal("Hidden", (await api.Admin.GetAsync($"units/{unit}")).Data.GetProperty("publicationStatus").GetString());
    }

    [Fact]
    public async Task The_database_itself_refuses_contradictory_statuses()
    {
        var (_, _, floor) = await api.NewFloorAsync(await api.NewCompanyAsync());
        var unit = await api.NewUnitAsync(floor);
        foreach (var change in new[] { "\"CommercialStatus\" = 'Reserved'", "\"AvailabilityStatus\" = 'Blocked'", "\"BlockReason\" = 'x'", "\"PublicationStatus\" = 'Published'" })
            await Assert.ThrowsAsync<Npgsql.PostgresException>(() => api.ExecuteAsync($"UPDATE inventory.\"Units\" SET {change} WHERE \"Id\" = '{unit}'"));
    }

    [Fact]
    public async Task Files_are_judged_by_content_and_served_only_within_scope()
    {
        var company = await api.NewCompanyAsync();
        var (_, _, floor) = await api.NewFloorAsync(company);
        var unit = await api.NewUnitAsync(floor);
        byte[] png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 1, 2, 3, 4, 5], pdf = "%PDF-1.7 test plan"u8.ToArray(), html = "<script>alert(1)</script>"u8.ToArray();
        Task<ApiResult> Upload(string kind, byte[] bytes)
        {
            var file = new ByteArrayContent(bytes);
            file.Headers.ContentType = new MediaTypeHeaderValue("image/png");
            return api.Admin.PostAsync($"units/{unit}/media", new MultipartFormDataContent { { new StringContent(kind), "kind" }, { file, "file", "../../photo.png" } });
        }

        Assert.Equal("unit.unsupported_file", (await Upload("Image", html)).Code);
        Assert.Equal("unit.unsupported_file", (await Upload("Image", pdf)).Code);
        Assert.Equal(201, (await Upload("FloorPlan", pdf)).Status);
        var image = await Upload("Image", png);
        Assert.Equal(201, image.Status);

        var path = $"units/{unit}/media/{image.Data.GetGuid()}";
        var download = await api.Admin.Http.GetAsync($"/api/v1/{path}");
        Assert.Equal(png, await download.Content.ReadAsByteArrayAsync());
        Assert.Equal("image/png", download.Content.Headers.ContentType!.MediaType);
        var (stranger, _, _) = await api.NewUserAsync(ApiFactory.Everything, await api.NewCompanyAsync());
        Assert.Equal(404, (await stranger.GetAsync(path)).Status);

        Assert.Equal(200, (await api.Admin.DeleteAsync(path)).Status);
        Assert.Single((await api.Admin.GetAsync($"units/{unit}")).Data.GetProperty("media").EnumerateArray());
    }

    [Fact]
    public async Task Simultaneous_assignments_cannot_exceed_100_percent()
    {
        var company = await api.NewCompanyAsync();
        var property = await api.NewPropertyAsync(company);
        var owners = await Task.WhenAll(Enumerable.Range(0, 6).Select(_ => api.NewOwnerAsync(company)));
        var results = await Task.WhenAll(owners.Select(owner =>
            api.Admin.PostAsync($"properties/{property}/ownerships", new { ownerId = owner, sharePercentage = 40, effectiveFrom = "2026-01-01" })));
        Assert.Equal(2, results.Count(x => x.Status == 201));
        Assert.All(results.Where(x => x.Status != 201), x => Assert.Equal("ownership.exceeds_100", x.Code));
        Assert.Contains("20%", results.First(x => x.Status != 201).Message);
    }

    [Fact]
    public async Task An_agreement_is_drafted_with_an_owner_and_activated()
    {
        var company = await api.NewCompanyAsync();
        var property = await api.NewPropertyAsync(company, "RevenueShare");
        var owner = await api.NewOwnerAsync(company);
        var body = new { ownerId = owner, type = "RevenueShare", referenceNumber = "AG-1", startDate = "2026-02-01", endDate = "2028-01-31" };
        Assert.Equal("agreement.party_is_not_owner", (await api.Admin.PostAsync($"properties/{property}/agreements", body)).Code);

        await api.Admin.CreateAsync($"properties/{property}/ownerships", new { ownerId = owner, sharePercentage = 100, effectiveFrom = "2026-01-01" });
        var id = await api.Admin.CreateAsync($"properties/{property}/agreements", body);
        var version = (await api.Admin.GetAsync($"properties/{property}/agreements")).Data[0].GetProperty("version").GetUInt32();
        Assert.Equal(200, (await api.Admin.PutAsync($"properties/{property}/agreements/{id}/status", new { status = "Active", version })).Status);
    }

    [Fact]
    public async Task Changes_are_audited_with_who_and_what()
    {
        var company = await api.NewCompanyAsync();
        var (_, _, floor) = await api.NewFloorAsync(company);
        var (user, userId, _) = await api.NewUserAsync(ApiFactory.Everything, company);
        var unit = await user.CreateAsync("units", new { floorId = floor, code = "AUD-1", details = ApiFactory.UnitDetails() });
        var version = Version(await user.GetAsync($"units/{unit}"));
        await user.PutAsync($"units/{unit}/physical-status", new { status = "Ready", version });

        var from = $"FROM inventory.\"AuditLog\" WHERE \"EntityId\" = '{unit}' AND \"UserId\" = '{userId}'";
        Assert.Equal(2, await api.ScalarAsync<long>($"SELECT count(*) {from}"));
        Assert.Equal("Ready", await api.ScalarAsync<string>($"SELECT \"Changes\"->'PhysicalStatus'->>'new' {from} AND \"Action\" = 'Updated'"));
    }

    [Fact]
    public async Task Tenant_members_are_added_once_and_can_be_removed()
    {
        var tenant = await api.Admin.CreateAsync("tenants", new { servicingOrganizationId = await api.NewCompanyAsync(), nameAr = "مستأجر", nameEn = "Tenant" });
        var (_, userId, email) = await api.NewUserAsync("TenantAdministrator");
        var body = new { email, role = "Administrator" };
        Assert.Equal(200, (await api.Admin.PostAsync($"tenants/{tenant}/members", body)).Status);
        Assert.Equal("tenant.already_member", (await api.Admin.PostAsync($"tenants/{tenant}/members", body)).Code);
        Assert.Equal(200, (await api.Admin.DeleteAsync($"tenants/{tenant}/members/{userId}")).Status);
        Assert.Equal(0, (await api.Admin.GetAsync($"tenants/{tenant}/members")).Data.GetArrayLength());
        Assert.Equal(200, (await api.Admin.PostAsync($"tenants/{tenant}/members", body)).Status);
    }
}
