using System.Text.Json;
using System.Text.RegularExpressions;
using Xunit;

namespace BusinessSquare.IntegrationTests;

public class PostmanCollectionTests
{
    [Fact]
    public void The_collection_calls_every_endpoint()
    {
        var file = Path.Combine(Path.GetDirectoryName(ApiDescription.FilePath)!, "../../../tests/postman/BusinessSquare.postman_collection.json");
        using var collection = JsonDocument.Parse(File.ReadAllText(file));
        var called = Requests(collection.RootElement).Select(x => ApiDescription.Saved.OperationOf(x.Method, x.Path)).ToList();
        Assert.DoesNotContain(null, called);
        Assert.Empty(ApiDescription.Saved.Operations.Except(called));
    }

    private static IEnumerable<(string Method, string Path)> Requests(JsonElement node)
    {
        if (node.TryGetProperty("request", out var request))
        {
            var url = request.GetProperty("url").GetProperty("raw").GetString()!.Replace("{{baseUrl}}/api/v1/", "");
            yield return (request.GetProperty("method").GetString()!, Regex.Replace(url, @"\{\{\w+\}\}", "x"));
        }
        if (!node.TryGetProperty("item", out var items)) yield break;
        foreach (var found in items.EnumerateArray().SelectMany(Requests)) yield return found;
    }
}
