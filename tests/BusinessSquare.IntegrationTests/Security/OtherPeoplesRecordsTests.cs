using BusinessSquare.IntegrationTests.Samples;
using Xunit;

namespace BusinessSquare.IntegrationTests.Security;

/// <summary>Every endpoint that names a record, tried by someone from another company, and with records mixed up.</summary>
public class OtherPeoplesRecordsTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    private static readonly string[] PerRecord =
        [.. ApiDescription.Saved.Operations.Where(x => x.Contains('{') && !x.Contains(" users/") && !x.Contains(" roles/"))];

    [Fact]
    public async Task A_record_of_another_company_answers_exactly_like_one_that_does_not_exist()
    {
        var (theirs, missing) = (await World.CreateAsync(api), World.Missing());
        var (stranger, _, _) = await api.NewUserAsync(ApiFactory.Everything, await api.NewCompanyAsync());
        var before = await SnapshotAsync(theirs);

        Assert.True(PerRecord.Length > 30);
        foreach (var operation in PerRecord)
        {
            var (real, absent) = (await SendAsync(stranger, operation, theirs), await SendAsync(stranger, operation, missing));
            Assert.True(real.Status == 404, $"{operation} answered {real.Status}");
            Assert.True(real.Body.GetRawText() == absent.Body.GetRawText(), $"{operation} reveals that the record exists");
        }
        Assert.Equal(before, await SnapshotAsync(theirs));
    }

    [Theory]
    [InlineData("PUT properties/{id}/buildings/{buildingId}")]
    [InlineData("DELETE properties/{id}/buildings/{buildingId}")]
    [InlineData("POST properties/{id}/buildings/{buildingId}/floors")]
    [InlineData("PUT properties/{id}/floors/{floorId}")]
    [InlineData("DELETE properties/{id}/floors/{floorId}")]
    [InlineData("POST properties/{propertyId}/ownerships/{ownershipId}/end")]
    [InlineData("PUT properties/{propertyId}/agreements/{agreementId}/status")]
    [InlineData("GET units/{id}/media/{mediaId}")]
    [InlineData("DELETE units/{id}/media/{mediaId}")]
    [InlineData("DELETE tenants/{id}/members/{userId}")]
    public async Task A_record_is_not_reachable_through_the_wrong_parent(string operation)
    {
        var (first, second) = (await World.CreateAsync(api), await World.CreateAsync(api));
        var mixed = second with { Property = first.Property, Unit = first.Unit, Tenant = first.Tenant };
        var before = await SnapshotAsync(second);
        Assert.Equal(404, (await SendAsync(api.Admin, operation, mixed)).Status);
        Assert.Equal(before, await SnapshotAsync(second));
    }

    [Fact]
    public async Task A_unit_cannot_be_moved_to_another_companys_floor()
    {
        var (mine, theirs) = (await World.CreateAsync(api), await World.CreateAsync(api));
        var (manager, _, _) = await api.NewUserAsync(ApiFactory.Everything, mine.Company);
        var version = (await manager.GetAsync($"units/{mine.Unit}")).Version;
        var body = new { floorId = theirs.Floor, details = ApiFactory.UnitDetails(), version };
        Assert.Equal((404, "floor.not_found"), (await manager.PutAsync($"units/{mine.Unit}", body)) is var r ? (r.Status, r.Code) : default);
    }

    private static Task<ApiResult> SendAsync(ApiClient client, string operation, World world)
    {
        var (method, template) = (operation.Split(' ')[0], operation.Split(' ')[1]);
        object? body = template.EndsWith("/media") ? World.File("FloorPlan", "%PDF-1.7"u8.ToArray(), "plan.pdf")
            : RequestSamples.Operations.Contains(operation) ? RequestSamples.Body(operation, world, "X-1") : null;
        return client.SendAsync(new HttpMethod(method), world.Path(template), body);
    }

    private async Task<string> SnapshotAsync(World w)
    {
        string[] paths =
        [
            $"organizations/{w.Company}", $"properties/{w.Property}", $"properties/{w.Property}/ownerships", $"properties/{w.Property}/agreements",
            $"units/{w.Unit}", $"owners/{w.Owner}", $"tenants/{w.Tenant}", $"leads/{w.Lead}", $"leads/{w.Lead}/viewings", $"viewings/{w.Viewing}"
        ];
        return string.Join('\n', await Task.WhenAll(paths.Select(async x => (await api.Admin.GetAsync(x)).Body.GetRawText())));
    }
}
