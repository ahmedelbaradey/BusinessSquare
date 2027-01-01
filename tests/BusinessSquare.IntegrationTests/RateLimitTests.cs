using Xunit;

namespace BusinessSquare.IntegrationTests;

public class RateLimitTests(ThrottledApiFactory api) : IClassFixture<ThrottledApiFactory>
{
    [Fact]
    public async Task Repeated_sign_in_attempts_are_throttled()
    {
        var results = new List<int>();
        for (var i = 0; i < 6; i++) results.Add((await api.Anonymous().PostAsync("auth/sign-in", new { email = "x@test.local", password = "x" })).Status);
        Assert.Contains(429, results);
    }

    [Fact]
    public async Task So_are_floods_of_requests_and_both_forms_count_together()
    {
        var results = new List<int>();
        for (var i = 0; i < 3; i++)
        {
            results.Add((await api.Anonymous().PostAsync("public/viewing-requests", ApiFactory.ViewingRequest(Guid.NewGuid(), "01012345678"))).Status);
            results.Add((await api.Anonymous().PostAsync("public/space-requests", ApiFactory.SpaceRequest("12"))).Status);
        }

        Assert.Equal([422, 422, 422, 429, 429, 429], results);
    }
}
