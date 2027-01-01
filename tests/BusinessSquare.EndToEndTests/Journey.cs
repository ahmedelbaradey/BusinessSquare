using System.Diagnostics;
using System.Text.Json;
using BusinessSquare.IntegrationTests;
using Xunit;
using Xunit.Abstractions;

namespace BusinessSquare.EndToEndTests;

/// <summary>A story told in steps. The steps appear in the test's output, so a failure shows how far it got.</summary>
[Collection(EndToEndCollection.Name)]
public abstract class Journey(TestedSystem system, ITestOutputHelper output)
{
    private int _step;

    /// <summary>Keeps this run's records apart from everything already on the server.</summary>
    protected string Run { get; } = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
    protected TestedSystem System => system;
    protected ApiClient Admin => system.Admin;

    protected void Step(string what) => output.WriteLine($"{++_step}. {what}");

    protected static void Is(int status, ApiResult result) => Assert.True(result.Status == status, $"expected {status}, got {result.Status}: {result.Body}");

    protected static void Refused(string code, ApiResult result)
    {
        Assert.True(result.Code == code, $"expected {code}, got {result.Status}: {result.Body}");
        Assert.False(string.IsNullOrWhiteSpace(result.Message));
    }

    protected Task<Guid> OpenCompanyAsync(string code = "CO") =>
        Admin.CreateAsync("organizations", new { code = $"{code}-{Run}", nameAr = "بيزنس سكوير", nameEn = $"Business Square {Run}" });

    protected Task<Guid> OpenBranchAsync(Guid company, string code) =>
        Admin.CreateAsync("organizations", new { code = $"{code}-{Run}", nameAr = "فرع", nameEn = $"{code} branch", parentOrganizationId = company });

    protected async Task<Employee> HireAsync(string role, params Guid[] organizations)
    {
        var (email, password) = ($"{role}.{Guid.NewGuid():N}@e2e.local".ToLowerInvariant(), $"Aa1!{Guid.NewGuid():N}");
        var id = await Admin.CreateAsync("users", new { fullName = $"{role} {Run}", email, preferredLanguage = "ar", password,
            roles = RoleChoice.InNone(role), organizationRoles = RoleChoice.In(role, organizations) });
        return new Employee(await system.SignInAsync(email, password), id, email, password);
    }

    protected static Task<Guid> AddPropertyAsync(ApiClient api, Guid operatedBy, string code) => api.CreateAsync("properties", new
    {
        operatorOrganizationId = operatedBy, code,
        details = new { nameAr = "برج النيل", nameEn = "Nile Tower", governorate = "Giza", city = "Giza", addressAr = "كورنيش النيل", addressEn = "Nile Corniche" }
    });

    protected static async Task<Guid> AddFloorAsync(ApiClient api, Guid property, string building = "B1")
    {
        var id = await api.CreateAsync($"properties/{property}/buildings", new { code = building, nameAr = "المبنى الرئيسي", nameEn = "Main building" });
        return await api.CreateAsync($"properties/{property}/buildings/{id}/floors", new { number = 3, grossAreaSqm = 850.5 });
    }

    protected static Task<Guid> AddUnitAsync(ApiClient api, Guid floor, string code, decimal area = 45.5m) =>
        api.CreateAsync("units", new { floorId = floor, code, details = new { type = "PrivateOffice", areaSqm = area, capacity = 6, nameAr = "مكتب", nameEn = "Office", deliveryLevels = new[] { "FullyFinished" } } });

    protected static async Task<JsonElement> UnitAsync(ApiClient api, Guid unit) => (await api.GetAsync($"units/{unit}")).Data;

    /// <summary>Changes one status of a unit, or publishes it when no status is given.</summary>
    protected static async Task<ApiResult> TryMoveAsync(ApiClient api, Guid unit, string what, string? status = null)
    {
        var version = (await api.GetAsync($"units/{unit}")).Version;
        return status is null ? await api.PostAsync($"units/{unit}/{what}", new { version }) : await api.PutAsync($"units/{unit}/{what}", new { status, version });
    }

    protected static Task<Guid> AddPhotoAsync(ApiClient api, Guid unit) => api.CreateAsync($"units/{unit}/media", new MultipartFormDataContent
    {
        { new StringContent("Image"), "kind" }, { new ByteArrayContent([0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 1, 2, 3, 4]), "file", "room.png" }
    });

    /// <summary>Waits for something the server does by itself in the background.</summary>
    protected static async Task<JsonElement> EventuallyAsync(Func<Task<ApiResult>> ask, Func<JsonElement, bool> isDone)
    {
        for (var waited = Stopwatch.StartNew(); ; await Task.Delay(250))
        {
            var answer = await ask();
            if (answer.Status == 200 && isDone(answer.Data)) return answer.Data;
            Assert.True(waited.Elapsed < TimeSpan.FromSeconds(30), $"it did not happen within 30 seconds: {answer.Status} {answer.Body}");
        }
    }

    protected static async Task MoveAsync(ApiClient api, Guid unit, string what, string? status = null) => Is(200, await TryMoveAsync(api, unit, what, status));
}
