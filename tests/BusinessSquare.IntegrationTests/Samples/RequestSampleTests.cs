using Xunit;

namespace BusinessSquare.IntegrationTests.Samples;

/// <summary>Tests that spoil a sample prove nothing unless there is one for every endpoint, and it was good to begin with.</summary>
public class RequestSampleTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    [Fact]
    public void Every_endpoint_that_takes_json_has_a_sample()
    {
        string[] withoutBody = ["POST auth/sign-out", "POST auth/sessions/sign-out-others", "POST units/{id}/media", "POST leads/{id}/send-now"];
        var expected = ApiDescription.Saved.Operations.Where(x => x.StartsWith("POST") || x.StartsWith("PUT")).Except(withoutBody);
        Assert.Equal(expected.Order(), RequestSamples.Operations.Order());
    }

    [Fact]
    public Task Every_sample_is_valid_input() => Parallel.ForEachAsync(RequestSamples.Operations, new ParallelOptions { MaxDegreeOfParallelism = 4 }, async (operation, _) =>
    {
        var world = await World.CreateAsync(api);
        var (method, template) = (operation.Split(' ')[0], operation.Split(' ')[1]);
        var result = await api.Admin.SendAsync(new HttpMethod(method), world.Path(template), RequestSamples.Body(operation, world, api.Unique("S")));
        // Refusals that come later, such as a stale version or a wrong password, show that the input itself was fine.
        Assert.True(result.Status != 404 && result.Code is not ("common.validation_failed" or "common.invalid_request"), $"{operation}: {result.Status} {result.Body}");
    });
}
