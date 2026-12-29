using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using BusinessSquare.IntegrationTests;

namespace BusinessSquare.EndToEndTests;

/// <summary>The built API, running as a program of its own the way it does on a server.</summary>
internal sealed class ApiProcess(string connectionString) : IAsyncDisposable
{
#if DEBUG
    private const string Configuration = "Debug";
#else
    private const string Configuration = "Release";
#endif
    private readonly string _storage = Path.Combine(Path.GetTempPath(), "bs-e2e", Guid.NewGuid().ToString("N"));
    private readonly string _secret = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
    private readonly Queue<string> _output = new();
    private Process? _process;

    public Uri Address { get; } = new($"http://127.0.0.1:{FreePort()}");
    public string AdminEmail => "admin@e2e.local";
    public string AdminPassword { get; } = "Aa1!" + Convert.ToHexString(RandomNumberGenerator.GetBytes(16));

    public async Task StartAsync()
    {
        var dll = Path.Combine(Path.GetDirectoryName(ApiDescription.FilePath)!, "../../../src/Hosts/BusinessSquare.Api/bin", Configuration, "net10.0/BusinessSquare.Api.dll");
        var start = new ProcessStartInfo("dotnet", [Path.GetFullPath(dll)]) { RedirectStandardOutput = true, RedirectStandardError = true };
        foreach (var (name, value) in new Dictionary<string, string>
        {
            ["ASPNETCORE_ENVIRONMENT"] = "EndToEnd", ["ASPNETCORE_URLS"] = Address.ToString(), ["ConnectionStrings__Default"] = connectionString,
            ["Database__MigrateOnStartup"] = "true", ["Jwt__Secret"] = _secret, ["AdminSeed__Email"] = AdminEmail, ["AdminSeed__Password"] = AdminPassword,
            ["RateLimits__AuthPerMinute"] = "1000", ["RateLimits__VisitorRequestsPerMinute"] = "1000", ["Crm__Provider"] = "StandIn", ["Crm__CheckEverySeconds"] = "1", ["Storage__LocalPath"] = _storage
        })
            start.Environment[name] = value;

        _process = Process.Start(start)!;
        _process.OutputDataReceived += (_, line) => Remember(line.Data);
        _process.ErrorDataReceived += (_, line) => Remember(line.Data);
        _process.BeginOutputReadLine();
        _process.BeginErrorReadLine();
        await WaitUntilReadyAsync();
    }

    public async Task StopAsync()
    {
        if (_process is null) return;
        if (!_process.HasExited) _process.Kill(entireProcessTree: true);
        await _process.WaitForExitAsync();
        _process.Dispose();
        _process = null;
    }

    public async ValueTask DisposeAsync()
    {
        await StopAsync();
        if (Directory.Exists(_storage)) Directory.Delete(_storage, recursive: true);
    }

    private async Task WaitUntilReadyAsync()
    {
        using var http = new HttpClient { BaseAddress = Address, Timeout = TimeSpan.FromSeconds(5) };
        for (var waited = Stopwatch.StartNew(); waited.Elapsed < TimeSpan.FromMinutes(1) && !_process!.HasExited; await Task.Delay(200))
        {
            try
            {
                if ((await http.GetAsync("/health/ready")).IsSuccessStatusCode) return;
            }
            catch (Exception notYet) when (notYet is HttpRequestException or TaskCanceledException) { }
        }
        lock (_output) throw new InvalidOperationException("The API did not start.\n" + string.Join('\n', _output));
    }

    private void Remember(string? line)
    {
        lock (_output)
        {
            if (line is not null) _output.Enqueue(line);
            if (_output.Count > 40) _output.Dequeue();
        }
    }

    private static int FreePort()
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        return ((IPEndPoint)listener.LocalEndpoint).Port;
    }
}
