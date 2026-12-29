using BusinessSquare.Modules.Ownership.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace BusinessSquare.IntegrationTests;

public class AgreementCoverageMigrationTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    [Theory]
    [InlineData("ThirdPartyManagement", "Management")]
    [InlineData("MasterLease", "Lease")]
    [InlineData("RevenueShare", "RevenueSharing")]
    public async Task Existing_agreements_cover_the_whole_property_under_the_new_names(string before, string after)
    {
        var company = await api.NewCompanyAsync();
        var (property, building, _) = await api.NewFloorAsync(company);
        var agreement = await api.NewAgreementAsync(company, property, after, "Building", building);
        await using var scope = api.Services.CreateAsyncScope();
        var database = scope.ServiceProvider.GetRequiredService<OwnershipDbContext>().Database;

        await database.GetService<IMigrator>().MigrateAsync("Initial");
        Assert.Equal(before, await api.ScalarAsync<string>($"""SELECT "Type" FROM ownership."Agreements" WHERE "Id" = '{agreement}'"""));
        await database.MigrateAsync();
        Assert.Equal($"{after} Property {property}", await api.ScalarAsync<string>($"""
            SELECT concat_ws(' ', "Type", "Coverage", "PlaceId") FROM ownership."Agreements" WHERE "Id" = '{agreement}'
            """));
    }
}
