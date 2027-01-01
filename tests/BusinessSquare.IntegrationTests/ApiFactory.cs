using BusinessSquare.Modules.Leasing.Infrastructure.Crm;
using BusinessSquare.Shared.Contracts;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Testcontainers.PostgreSql;
using Xunit;

namespace BusinessSquare.IntegrationTests;

/// <summary>The real API on a real PostgreSQL. One container for the run, one migrated database per test class.</summary>
public class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    public const string AdminEmail = "admin@test.local", Password = "Test-Passw0rd!", JwtSecret = "integration-tests-signing-key-0123456789-abcdef";

    /// <summary>A role with every permission, for tests that are not about who may do what.</summary>
    public const string Everything = "Everything";

    private static readonly Lazy<Task<PostgreSqlContainer>> Container = new(async () =>
    {
        var container = new PostgreSqlBuilder("postgres:17-alpine").WithCommand("-c", "fsync=off", "-c", "max_connections=300").Build();
        await container.StartAsync();
        return container;
    });

    private readonly string _storage = Path.Combine(Path.GetTempPath(), "bs-tests", Guid.NewGuid().ToString("N"));
    private int _sequence;
    protected virtual int AuthRequestsPerMinute => 100_000;
    protected virtual int VisitorRequestsPerMinute => 100_000;
    protected virtual string Crm => "StandIn";
    public string ConnectionString { get; private set; } = "";

    /// <summary>The super admin, who can also do everything else in the companies made with <see cref="NewCompanyAsync"/>.</summary>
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
        await Admin.CreateAsync("roles", new { name = Everything, permissions = Permissions.All });
        await LetAdminDoEverythingInAsync(Guid.NewGuid());
        Admin = await SignInAsync(AdminEmail); // The token lists what they may do somewhere.
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:Default", ConnectionString);
        builder.UseSetting("Database:MigrateOnStartup", "true");
        builder.UseSetting("Jwt:Secret", JwtSecret);
        builder.UseSetting("AdminSeed:Email", AdminEmail);
        builder.UseSetting("AdminSeed:Password", Password);
        builder.UseSetting("RateLimits:AuthPerMinute", AuthRequestsPerMinute.ToString());
        builder.UseSetting("RateLimits:VisitorRequestsPerMinute", VisitorRequestsPerMinute.ToString());
        builder.UseSetting("Crm:Provider", Crm);
        // Tests send requests on themselves, with DeliverAsync, and do not wait between tries.
        builder.UseSetting("Crm:CheckEverySeconds", "0");
        for (var i = 0; i < 4; i++) builder.UseSetting($"Crm:RetryAfterSeconds:{i}", "0");
        builder.UseSetting("Storage:LocalPath", _storage);
        builder.UseSetting("Logging:LogLevel:Default", "Warning");
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await base.DisposeAsync();
        if (Directory.Exists(_storage)) Directory.Delete(_storage, recursive: true);
        if (File.Exists(_storage)) File.Delete(_storage);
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
        // Staff always work somewhere. A test that does not care where gets an empty company.
        if (organizations.Length == 0 && RoleChoice.NeedsOrganization(role)) organizations = [await NewCompanyAsync()];
        var (id, email) = await CreateUserAsync(RoleChoice.InNone(role), RoleChoice.In(role, organizations));
        return (await SignInAsync(email), id, email);
    }

    /// <summary>Someone with different roles in different places.</summary>
    public async Task<ApiClient> NewUserWithAsync(params object[] organizationRoles) => await SignInAsync((await CreateUserAsync([], organizationRoles)).Email);

    private async Task<(Guid Id, string Email)> CreateUserAsync(string[] roles, object[] organizationRoles)
    {
        var email = $"{Unique("user")}@test.local";
        var id = await Admin.CreateAsync("users", new { fullName = "Test User", email, preferredLanguage = "en", password = Password, roles, organizationRoles });
        return (id, email);
    }

    public async Task<Guid> NewCompanyAsync()
    {
        var company = await Admin.CreateAsync("organizations", new { code = Unique("ORG"), nameAr = "شركة", nameEn = "Company" });
        await LetAdminDoEverythingInAsync(company);
        return company;
    }

    /// <summary>Not through the API, which would sign the admin out every time.</summary>
    private Task LetAdminDoEverythingInAsync(Guid organization) => ExecuteAsync($"""
        INSERT INTO identity."OrganizationRoles" ("Id", "UserId", "OrganizationId", "RoleId", "CreatedAt")
        SELECT gen_random_uuid(), u."Id", '{organization}', r."Id", now() FROM identity."Users" u, identity."Roles" r WHERE u."Email" = '{AdminEmail}' AND r."Name" = '{Everything}'
        """);

    public Task<Guid> NewBranchAsync(Guid parent) =>
        Admin.CreateAsync("organizations", new { code = Unique("BR"), nameAr = "فرع", nameEn = "Branch", parentOrganizationId = parent });

    public static object PropertyDetails(string name = "Tower") => new
    {
        nameAr = "برج", nameEn = name, governorate = "Cairo", city = "New Cairo", addressAr = "شارع التسعين", addressEn = "90th Street"
    };

    public Task<Guid> NewPropertyAsync(Guid organization) => Admin.CreateAsync("properties",
        new { operatorOrganizationId = organization, code = Unique("P"), details = PropertyDetails() });

    public async Task<(Guid Property, Guid Building, Guid Floor)> NewFloorAsync(Guid organization)
    {
        var property = await NewPropertyAsync(organization);
        var building = await Admin.CreateAsync($"properties/{property}/buildings", new { code = "B1", nameAr = "مبنى", nameEn = "Building" });
        var floor = await Admin.CreateAsync($"properties/{property}/buildings/{building}/floors", new { number = 1 });
        return (property, building, floor);
    }

    public static object UnitDetails(decimal area = 50) => new { type = "PrivateOffice", areaSqm = area, capacity = 5, deliveryLevels = new[] { "FullyFinished" } };

    public Task<Guid> NewUnitAsync(Guid floor) => Admin.CreateAsync("units", new { floorId = floor, code = Unique("U"), details = UnitDetails() });

    public Task<Guid> NewOwnerAsync(Guid organization) =>
        Admin.CreateAsync("owners", new { organizationId = organization, details = new { type = "Individual", nameAr = "مالك", nameEn = "Owner" } });

    /// <summary>An active agreement for a part of a property, with an owner who has no share of the property.</summary>
    public async Task<Guid> NewAgreementAsync(Guid organization, Guid property, string type, string coverage, Guid place, string start = "2026-01-01", string? end = null)
    {
        var body = new { ownerId = await NewOwnerAsync(organization), type, coverage, placeId = place, referenceNumber = Unique("AG"), startDate = start, endDate = end };
        var id = await Admin.CreateAsync($"properties/{property}/agreements", body);
        await SetAgreementStatusAsync(property, id, "Active");
        return id;
    }

    public async Task SetAgreementStatusAsync(Guid property, Guid agreement, string status)
    {
        var listed = (await Admin.GetAsync($"properties/{property}/agreements")).Data.EnumerateArray().Single(x => x.GetProperty("id").GetGuid() == agreement);
        var result = await Admin.PutAsync($"properties/{property}/agreements/{agreement}/status", new { status, version = listed.GetProperty("version").GetUInt32() });
        if (result.Status != 200) throw new InvalidOperationException($"{result.Status} {result.Code}");
    }

    /// <summary>Moves a unit along, one step at a time: "physical-status:Ready", "availability:Open", "photo", "publish".</summary>
    public async Task MoveUnitAsync(Guid unit, params string[] steps)
    {
        foreach (var step in steps)
        {
            if (step == "photo")
            {
                await AddPhotoAsync(unit);
                continue;
            }
            var parts = step.Split(':');
            var version = (await Admin.GetAsync($"units/{unit}")).Data.GetProperty("version").GetUInt32();
            var result = parts.Length == 1
                ? await Admin.PostAsync($"units/{unit}/{parts[0]}", new { version })
                : await Admin.PutAsync($"units/{unit}/{parts[0]}", new { status = parts[1], version });
            Assert.True(result.Status == 200, $"{step}: {result.Status} {result.Code}");
        }
    }

    public static readonly string[] MakeAvailable =
        ["physical-status:Ready", "availability:Open"];

    public static readonly string[] Publish = [.. MakeAvailable, "photo", "publish"];

    public static readonly string[] Occupy =
        ["commercial-status:Reserved", "commercial-status:Signed", "commercial-status:Occupied"];

    public Task<Guid> AddPhotoAsync(Guid unit) => Admin.CreateAsync($"units/{unit}/media", new MultipartFormDataContent
    {
        { new StringContent("Image"), "kind" }, { new ByteArrayContent([0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 1, 2, 3, 4]), "file", "room.png" }
    });

    public async Task<Guid> NewPublishedUnitAsync(Guid floor)
    {
        var unit = await NewUnitAsync(floor);
        await MoveUnitAsync(unit, Publish);
        return unit;
    }

    /// <summary>A mobile number nobody else in this database has.</summary>
    public string NewPhone() => $"010{Interlocked.Increment(ref _sequence):00000000}";

    public static object ViewingRequest(Guid unit, string phone, string? email = null, string name = "Sara Adel", Guid? submission = null, string? campaign = null) => new
    {
        submissionId = submission ?? Guid.NewGuid(), unitId = unit, name, phone, email, contactBy = "WhatsApp", language = "ar", utmSource = "meta", utmCampaign = campaign
    };

    /// <summary>A visitor asks to see a unit. Returns the id our staff know the request by.</summary>
    public async Task<Guid> NewLeadAsync(Guid unit, string? phone = null, string? email = null, string name = "Sara Adel", string? campaign = null)
    {
        var answer = await Anonymous().PostAsync("public/viewing-requests", ViewingRequest(unit, phone ?? NewPhone(), email, name, campaign: campaign));
        Assert.True(answer.Status == 201, $"{answer.Status} {answer.Body}");
        return await ScalarAsync<Guid>($"SELECT \"Id\" FROM leasing.\"Leads\" WHERE \"Reference\" = '{answer.Data.GetString()}'");
    }

    public static object SpaceRequest(string phone, Guid? submission = null) => new
    {
        submissionId = submission ?? Guid.NewGuid(), areaSqm = 1200, city = "New Cairo", teamSize = 150, deliveryLevel = "CoreAndShell", name = "Sara Adel", phone, company = "Studio", language = "ar"
    };

    /// <summary>A visitor asks for a space without naming a unit. It goes to the company that was added first.</summary>
    public async Task<Guid> NewSpaceRequestAsync(string? phone = null)
    {
        var answer = await Anonymous().PostAsync("public/space-requests", SpaceRequest(phone ?? NewPhone()));
        Assert.True(answer.Status == 201, $"{answer.Status} {answer.Body}");
        return await ScalarAsync<Guid>($"SELECT \"Id\" FROM leasing.\"Leads\" WHERE \"Reference\" = '{answer.Data.GetString()}'");
    }

    /// <summary>What the background job does every few seconds.</summary>
    public Task<int> DeliverAsync() => Services.GetRequiredService<LeadDeliveryRun>().RunAsync(CancellationToken.None);

    public async Task<ApiResult> AssignAsync(ApiClient manager, Guid lead, Guid employee) =>
        await manager.PutAsync($"leads/{lead}/employee", new { employeeId = employee, version = (await manager.GetAsync($"leads/{lead}")).Version });

    /// <summary>Plans a viewing for tomorrow. The admin shows the unit unless somebody else is named.</summary>
    public async Task<Guid> NewViewingAsync(Guid lead, Guid? employee = null, DateTimeOffset? startsAt = null) =>
        await Admin.CreateAsync($"leads/{lead}/viewings", new { startsAt = startsAt ?? DateTimeOffset.UtcNow.AddDays(1), employeeId = employee ?? await AdminIdAsync() });

    public Task<Guid> AdminIdAsync() => ScalarAsync<Guid>($"SELECT \"Id\" FROM identity.\"Users\" WHERE \"Email\" = '{AdminEmail}'");

    /// <summary>As if the time of the viewing had come an hour ago.</summary>
    public Task BeginAsync(Guid viewing) => ExecuteAsync($"UPDATE leasing.\"Viewings\" SET \"StartsAt\" = now() - interval '1 hour' WHERE \"Id\" = '{viewing}'");

    public async Task<T> ScalarAsync<T>(string sql)
    {
        await using var connection = new NpgsqlConnection(ConnectionString);
        await connection.OpenAsync();
        return (T)(await new NpgsqlCommand(sql, connection).ExecuteScalarAsync())!;
    }

    /// <summary>Puts a file where the storage folder should be.</summary>
    public void BreakStorage()
    {
        if (Directory.Exists(_storage)) Directory.Delete(_storage, recursive: true);
        Directory.CreateDirectory(Path.GetDirectoryName(_storage)!);
        File.WriteAllText(_storage, "");
    }

    public async Task DropDatabaseAsync()
    {
        await using var connection = new NpgsqlConnection((await Container.Value).GetConnectionString());
        await connection.OpenAsync();
        var name = new NpgsqlConnectionStringBuilder(ConnectionString).Database;
        await new NpgsqlCommand($"DROP DATABASE {name} WITH (FORCE)", connection).ExecuteNonQueryAsync();
    }

    public async Task<int> ExecuteAsync(string sql)
    {
        await using var connection = new NpgsqlConnection(ConnectionString);
        await connection.OpenAsync();
        return await new NpgsqlCommand(sql, connection).ExecuteNonQueryAsync();
    }
}
