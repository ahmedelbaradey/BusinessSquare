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
    public async Task So_are_floods_of_viewing_requests()
    {
        var results = new List<int>();
        for (var i = 0; i < 6; i++) results.Add((await api.Anonymous().PostAsync("public/viewing-requests", ApiFactory.ViewingRequest(Guid.NewGuid(), "01012345678"))).Status);
        Assert.Equal((3, 3), (results.Count(x => x == 422), results.Count(x => x == 429)));
    }
}
