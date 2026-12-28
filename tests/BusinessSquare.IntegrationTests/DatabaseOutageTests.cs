using Xunit;

namespace BusinessSquare.IntegrationTests;

/// <summary>Has a database of its own, because the test takes it away.</summary>
public class DatabaseOutageTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Losing_the_database_is_reported_as_temporary()
    {
        await api.DropDatabaseAsync();
        for (var attempt = 0; attempt < 3; attempt++)
        {
            var result = await api.Admin.GetAsync("units");
            Assert.Equal((503, "common.service_unavailable"), (result.Status, result.Code));
            Assert.DoesNotContain("postgres", result.Message, StringComparison.OrdinalIgnoreCase);
        }
    }
}
