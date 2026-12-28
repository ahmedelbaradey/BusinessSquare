using System.Text.Json;
using System.Text.RegularExpressions;

namespace BusinessSquare.IntegrationTests;

/// <summary>The OpenAPI document saved in the repository, from which the dashboard's client is generated.</summary>
public sealed class ApiDescription
{
    private const string Prefix = "/api/v1/";
    private readonly List<(string Method, string Template, Regex Pattern, HashSet<string> Statuses)> _operations = [];

    private ApiDescription(string json)
    {
        using var document = JsonDocument.Parse(json);
        foreach (var path in document.RootElement.GetProperty("paths").EnumerateObject())
        foreach (var operation in path.Value.EnumerateObject())
        {
            var template = path.Name[Prefix.Length..];
            var pattern = new Regex($"^{Regex.Replace(template, @"\{[^}]+\}", "[^/]+")}$");
            var statuses = operation.Value.GetProperty("responses").EnumerateObject().Select(x => x.Name).ToHashSet();
            _operations.Add((operation.Name.ToUpperInvariant(), template, pattern, statuses));
        }
    }

    public static string FilePath { get; } = Path.Combine(RepositoryRoot(), "frontend", "packages", "api-client", "openapi.json");

    public static ApiDescription Saved { get; } = new(File.ReadAllText(FilePath));

    /// <summary>Every operation as "METHOD template", for example "GET units/{id}".</summary>
    public IEnumerable<string> Operations => _operations.Select(x => $"{x.Method} {x.Template}");

    public string? OperationOf(string method, string path)
    {
        var plain = path.Split('?')[0];
        return _operations.Where(x => x.Method == method && x.Pattern.IsMatch(plain))
            .OrderBy(x => x.Template.Count(c => c == '{')).Select(x => $"{x.Method} {x.Template}").FirstOrDefault();
    }

    public bool Documents(string method, string path, int status)
    {
        var operation = OperationOf(method, path);
        return _operations.Any(x => $"{x.Method} {x.Template}" == operation && x.Statuses.Contains(status.ToString()));
    }

    private static string RepositoryRoot()
    {
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (folder is not null && !File.Exists(Path.Combine(folder.FullName, "BusinessSquare.sln"))) folder = folder.Parent;
        return folder?.FullName ?? throw new InvalidOperationException("The tests must run from inside the repository.");
    }
}
