using BusinessSquare.IntegrationTests;
using Testcontainers.PostgreSql;
using Xunit;

namespace BusinessSquare.EndToEndTests;

/// <summary>
/// What the journeys run against: a server already running at E2E_BASE_URL, or else one started here with an empty database.
/// </summary>
public sealed class TestedSystem : IAsyncLifetime
{
    private PostgreSqlContainer? _database;
    private ApiProcess? _process;
    private Uri _address = null!;
    private string _adminEmail = "", _adminPassword = "";

    public ApiClient Admin { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        if (Environment.GetEnvironmentVariable("E2E_BASE_URL") is { Length: > 0 } address)
        {
            (_address, _adminEmail, _adminPassword) = (new Uri(address), Required("E2E_ADMIN_EMAIL"), Required("E2E_ADMIN_PASSWORD"));
        }
        else
        {
            _database = new PostgreSqlBuilder("postgres:17-alpine").Build();
            await _database.StartAsync();
            _process = new ApiProcess(_database.GetConnectionString());
            await _process.StartAsync();
            (_address, _adminEmail, _adminPassword) = (_process.Address, _process.AdminEmail, _process.AdminPassword);
        }
        Admin = await SignInAsync(_adminEmail, _adminPassword);
    }

    public async Task DisposeAsync()
    {
        if (_process is not null) await _process.DisposeAsync();
        if (_database is not null) await _database.DisposeAsync();
    }

    public async Task RestartAsync()
    {
        if (_process is null) throw new InvalidOperationException("Only a server started by the tests can be restarted.");
        await _process.StopAsync();
        await _process.StartAsync();
    }

    public ApiClient Anonymous() => new(new HttpClient { BaseAddress = _address });

    public async Task<ApiResult> TrySignInAsync(ApiClient client, string email, string password)
    {
        while (true)
        {
            var result = await client.PostAsync("auth/sign-in", new { email, password });
            if (result.Status != 429) return result;
            await Task.Delay(TimeSpan.FromSeconds(20)); // A real server limits sign-ins per minute.
        }
    }

    public async Task<ApiClient> SignInAsync(string email, string password)
    {
        var client = Anonymous();
        var tokens = await TrySignInAsync(client, email, password);
        Assert.True(tokens.Status == 200, $"{email} could not sign in: {tokens.Body}");
        client.UseToken(tokens.Data.GetProperty("accessToken").GetString()!);
        client.RefreshToken = tokens.Data.GetProperty("refreshToken").GetString()!;
        return client;
    }

    private static string Required(string name) => Environment.GetEnvironmentVariable(name) is { Length: > 0 } value
        ? value
        : throw new InvalidOperationException($"{name} is needed together with E2E_BASE_URL.");
}
