using System.Collections.Concurrent;

namespace BusinessSquare.IntegrationTests;

/// <summary>What the running test has asked of the API.</summary>
internal static class CallLog
{
    private static readonly AsyncLocal<ConcurrentQueue<(string Method, string Path, int Status)>?> Current = new();

    public static void Start() => Current.Value = new();

    public static void Record(string method, string path, int status) => Current.Value?.Enqueue((method, path, status));

    public static IReadOnlyCollection<(string Method, string Path, int Status)> Calls => Current.Value ?? [];
}
