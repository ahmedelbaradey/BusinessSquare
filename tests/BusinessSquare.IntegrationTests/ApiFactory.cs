using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Npgsql;
using Testcontainers.PostgreSql;
using Xunit;

namespace BusinessSquare.IntegrationTests;

/// <summary>The real API on a real PostgreSQL. One container for the run, one migrated database per test class.</summary>
public class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    public const string AdminEmail = "admin@test.local", Password = "Test-Passw0rd!";

    private static readonly Lazy<Task<PostgreSqlContainer>> Container = new(async () =>
    {
        var container = new PostgreSqlBuilder("postgres:17-alpine").WithCommand("-c", "fsync=off", "-c", "max_connections=300").Build();
        await container.StartAsync();
        return container;
    });

    private readonly string _storage = Path.Combine(Path.GetTempPath(), "bs-tests", Guid.NewGuid().ToString("N"));
    private int _sequence;
    protected virtual int AuthRequestsPerMinute => 100_000;
    public string ConnectionString { get; private set; } = "";
    public ApiClient Admin { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        var server = (await Container.Value).GetConnectionString();
        var database = $"test_{Guid.NewGuid():N}";
        await using (var connection = new NpgsqlConnection(server))
        {
            await connection.OpenAsync();
            await new NpgsqlCommand($"CREATE DATABASE {database}", connection).ExecuteNonQueryAsync();
        }
        ConnectionString = new NpgsqlConnectionStringBuilder(server) { Database = database, MaxPoolSize = 20 }.ConnectionString;
        Admin = await SignInAsync(AdminEmail);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:Default", ConnectionString);
        builder.UseSetting("Database:MigrateOnStartup", "true");
        builder.UseSetting("Jwt:Secret", "integration-tests-signing-key-0123456789-abcdef");
        builder.UseSetting("AdminSeed:Email", AdminEmail);
        builder.UseSetting("AdminSeed:Password", Password);
        builder.UseSetting("RateLimits:AuthPerMinute", AuthRequestsPerMinute.ToString());
        builder.UseSetting("Storage:LocalPath", _storage);
        builder.UseSetting("Logging:LogLevel:Default", "Warning");
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await base.DisposeAsync();
        if (Directory.Exists(_storage)) Directory.Delete(_storage, recursive: true);
    }

    public ApiClient Anonymous() => new(CreateClient());

    public async Task<ApiClient> SignInAsync(string email)
    {
        var client = Anonymous();
        var tokens = await client.PostAsync("auth/sign-in", new { email, password = Password });
        client.UseToken(tokens.Data.GetProperty("accessToken").GetString()!);
        client.RefreshToken = tokens.Data.GetProperty("refreshToken").GetString()!;
        return client;
    }

    public string Unique(string prefix) => $"{prefix}-{Interlocked.Increment(ref _sequence)}";

    public async Task<(ApiClient Client, Guid Id, string Email)> NewUserAsync(string role, params Guid[] organizations)
    {
        var email = $"{Unique("user")}@test.local";
        var id = await Admin.CreateAsync("users", new
        {
            fullName = "Test User", email, preferredLanguage = "en", password = Password, roles = new[] { role }, organizationIds = organizations
        });
        return (await SignInAsync(email), id, email);
    }

    public Task<Guid> NewCompanyAsync() => Admin.CreateAsync("organizations", new { code = Unique("ORG"), nameAr = "شركة", nameEn = "Company" });

    public Task<Guid> NewBranchAsync(Guid parent) =>
        Admin.CreateAsync("organizations", new { code = Unique("BR"), nameAr = "فرع", nameEn = "Branch", parentOrganizationId = parent });

    public static object PropertyDetails(string name = "Tower") => new
    {
        nameAr = "برج", nameEn = name, governorate = "Cairo", city = "New Cairo", addressAr = "شارع التسعين", addressEn = "90th Street"
    };

    public Task<Guid> NewPropertyAsync(Guid organization, string model = "MasterLease") => Admin.CreateAsync("properties",
        new { operatorOrganizationId = organization, code = Unique("P"), operatingModel = model, details = PropertyDetails() });

    public async Task<(Guid Property, Guid Building, Guid Floor)> NewFloorAsync(Guid organization)
    {
        var property = await NewPropertyAsync(organization);
        var building = await Admin.CreateAsync($"properties/{property}/buildings", new { code = "B1", nameAr = "مبنى", nameEn = "Building" });
        var floor = await Admin.CreateAsync($"properties/{property}/buildings/{building}/floors", new { number = 1 });
        return (property, building, floor);
    }

    public static object UnitDetails(decimal area = 50) => new { type = "PrivateOffice", areaSqm = area, capacity = 5 };

    public Task<Guid> NewUnitAsync(Guid floor) => Admin.CreateAsync("units", new { floorId = floor, code = Unique("U"), details = UnitDetails() });

    public Task<Guid> NewOwnerAsync(Guid organization) =>
        Admin.CreateAsync("owners", new { organizationId = organization, details = new { type = "Individual", nameAr = "مالك", nameEn = "Owner" } });

    /// <summary>Moves a unit along, one status change at a time: "physical-status:Ready", "availability:Available", "publish".</summary>
    public async Task MoveUnitAsync(Guid unit, params string[] steps)
    {
        foreach (var step in steps)
        {
            var parts = step.Split(':');
            var version = (await Admin.GetAsync($"units/{unit}")).Data.GetProperty("version").GetUInt32();
            var result = parts.Length == 1
                ? await Admin.PostAsync($"units/{unit}/{parts[0]}", new { version })
                : await Admin.PutAsync($"units/{unit}/{parts[0]}", new { status = parts[1], version });
            Assert.True(result.Status == 200, $"{step}: {result.Status} {result.Code}");
        }
    }

    public static readonly string[] MakeAvailable =
        ["physical-status:UnderFitOut", "physical-status:Ready", "availability:Available", "commercial-status:Offered"];

    public static readonly string[] Occupy =
        ["commercial-status:UnderNegotiation", "availability:Reserved", "commercial-status:Leased", "availability:Occupied"];

    public async Task<T> ScalarAsync<T>(string sql)
    {
        await using var connection = new NpgsqlConnection(ConnectionString);
        await connection.OpenAsync();
        return (T)(await new NpgsqlCommand(sql, connection).ExecuteScalarAsync())!;
    }

    public async Task<int> ExecuteAsync(string sql)
    {
        await using var connection = new NpgsqlConnection(ConnectionString);
        await connection.OpenAsync();
        return await new NpgsqlCommand(sql, connection).ExecuteNonQueryAsync();
    }
}

public sealed record ApiResult(int Status, JsonElement Body)
{
    public JsonElement Data => Body.GetProperty("data");
    public string? Code => Body.GetProperty("code").GetString();
    public string? Message => Body.GetProperty("message").GetString();
    public int Total => Data.GetProperty("totalCount").GetInt32();
}

public sealed class ApiClient(HttpClient http)
{
    public HttpClient Http => http;
    public string RefreshToken { get; set; } = "";

    public void UseToken(string token) => http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

    public Task<ApiResult> GetAsync(string path) => SendAsync(HttpMethod.Get, path, null);
    public Task<ApiResult> PostAsync(string path, object? body = null) => SendAsync(HttpMethod.Post, path, body);
    public Task<ApiResult> PutAsync(string path, object body) => SendAsync(HttpMethod.Put, path, body);
    public Task<ApiResult> DeleteAsync(string path) => SendAsync(HttpMethod.Delete, path, null);

    public async Task<Guid> CreateAsync(string path, object body)
    {
        var result = await PostAsync(path, body);
        Assert.True(result.Status == 201, $"POST {path}: {result.Status} {result.Body}");
        return result.Data.GetGuid();
    }

    public async Task<ApiResult> SendAsync(HttpMethod method, string path, object? body)
    {
        using var request = new HttpRequestMessage(method, $"/api/v1/{path}");
        if (body is not null) request.Content = body as HttpContent ?? JsonContent.Create(body);
        using var response = await http.SendAsync(request);
        var text = await response.Content.ReadAsStringAsync();
        Assert.True(text.StartsWith('{'), $"{method} {path}: {(int)response.StatusCode} without an envelope: {text}");
        return new ApiResult((int)response.StatusCode, JsonDocument.Parse(text).RootElement);
    }
}
