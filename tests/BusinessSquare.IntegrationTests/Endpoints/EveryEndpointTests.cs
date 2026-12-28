using System.Reflection;
using System.Text.RegularExpressions;
using BusinessSquare.Shared.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi;
using Xunit;

namespace BusinessSquare.IntegrationTests.Endpoints;

/// <summary>What holds for all endpoints, including the ones added later.</summary>
[Collection(EndpointCollection.Name)]
public class EveryEndpointTests(ApiFactory api)
{
    [Fact]
    public void Has_a_test_of_its_own()
    {
        var covered = GetType().Assembly.GetTypes().SelectMany(x => x.GetMethods())
            .Select(x => x.GetCustomAttribute<CoversAttribute>()?.Operation).OfType<string>().ToHashSet();
        Assert.Empty(ApiDescription.Saved.Operations.Except(covered));
        Assert.Empty(covered.Except(ApiDescription.Saved.Operations));
    }

    /// <summary>To update the file after changing an endpoint, run this test with UPDATE_API_DESCRIPTION=true.</summary>
    [Fact]
    public async Task Is_in_the_saved_description()
    {
        var provider = api.Services.GetRequiredKeyedService<IOpenApiDocumentProvider>("v1");
        var document = await provider.GetOpenApiDocumentAsync();
        var current = (await document.SerializeAsJsonAsync(OpenApiSpecVersion.OpenApi3_1)).ReplaceLineEndings("\n") + "\n";
        if (Environment.GetEnvironmentVariable("UPDATE_API_DESCRIPTION") == "true") await File.WriteAllTextAsync(ApiDescription.FilePath, current);

        var saved = (await File.ReadAllTextAsync(ApiDescription.FilePath)).ReplaceLineEndings("\n");
        Assert.True(saved == current, "openapi.json is out of date. Run this test with UPDATE_API_DESCRIPTION=true, then: pnpm generate:api");
    }

    [Fact]
    public async Task Refuses_a_user_whose_roles_do_not_allow_it()
    {
        var (visitor, _, _) = await api.NewUserAsync("Owner");
        var restricted = Endpoints().Where(x => x.Metadata.GetOrderedMetadata<IAuthorizeData>().Any(a => a.Policy is not null)).ToList();
        Assert.True(restricted.Count > 50);
        foreach (var endpoint in restricted)
        {
            var (method, path) = Target(endpoint);
            var result = await visitor.SendAsync(method, path, null);
            Assert.True(result is { Status: 403, Code: "common.forbidden" }, $"{method} {path} answered {result.Status}");
        }
    }

    [Fact]
    public async Task Answers_not_found_for_a_record_that_does_not_exist()
    {
        var checkedCount = 0;
        foreach (var endpoint in Endpoints())
        {
            var (method, path) = Target(endpoint);
            if (!endpoint.RoutePattern.RawText!.Contains('{') || (method != HttpMethod.Get && method != HttpMethod.Delete)) continue;
            Assert.True((await api.Admin.SendAsync(method, path, null)).Status == 404, $"{method} {path}");
            checkedCount++;
        }
        Assert.True(checkedCount > 10);
    }

    private IEnumerable<RouteEndpoint> Endpoints() => api.Services.GetRequiredService<EndpointDataSource>().Endpoints
        .OfType<RouteEndpoint>().Where(x => x.RoutePattern.RawText!.TrimStart('/').StartsWith("api/v1/"));

    private static (HttpMethod Method, string Path) Target(RouteEndpoint endpoint) => (
        new HttpMethod(endpoint.Metadata.GetMetadata<HttpMethodMetadata>()!.HttpMethods[0]),
        Regex.Replace(endpoint.RoutePattern.RawText!.TrimStart('/')["api/v1/".Length..], @"\{[^}]+\}", _ => Guid.NewGuid().ToString()));
}
