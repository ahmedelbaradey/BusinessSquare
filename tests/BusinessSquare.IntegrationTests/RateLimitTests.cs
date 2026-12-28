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
}
