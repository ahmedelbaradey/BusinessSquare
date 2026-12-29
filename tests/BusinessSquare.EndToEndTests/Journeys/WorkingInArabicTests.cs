using BusinessSquare.IntegrationTests;
using Xunit;
using Xunit.Abstractions;

namespace BusinessSquare.EndToEndTests.Journeys;

public class WorkingInArabicTests(TestedSystem system, ITestOutputHelper output) : Journey(system, output)
{
    [Fact]
    public async Task Every_mistake_is_explained_in_arabic()
    {
        var company = await OpenCompanyAsync();
        var role = $"PropertyEditor-{Run}";
        await Admin.CreateAsync("roles", new { name = role, permissions = new[] { "Properties.View", "Properties.Create", "Properties.Edit", "Properties.Delete", "Units.View", "Units.Create", "Units.Edit", "Units.Publish" } });
        var manager = (await HireAsync(role, company)).Api;
        manager.Http.DefaultRequestHeaders.AcceptLanguage.ParseAdd("ar-EG");
        var property = await AddPropertyAsync(manager, company, $"P-{Run}");
        var floor = await AddFloorAsync(manager, property);
        var unit = await AddUnitAsync(manager, floor, "101");

        Step("A form filled in wrongly names each field");
        var form = await manager.PostAsync("units", new { floorId = floor, code = "غرفة ١", details = new { type = "DayOffice", areaSqm = 0, capacity = 0 } });
        Is(422, form);
        Assert.Equal(["code", "details.areaSqm", "details.capacity"], form.Body.GetProperty("errors").EnumerateArray().Select(x => x.GetProperty("field").GetString()).Order());
        Assert.All(form.Body.GetProperty("errors").EnumerateArray(), x => InArabic(x.GetProperty("message").GetString()));

        Step("So does everything else that can go wrong");
        foreach (var (code, result) in new[]
        {
            ("common.duplicate", await manager.PostAsync("units", new { floorId = floor, code = "101", details = new { type = "DayOffice", areaSqm = 5 } })),
            ("common.concurrency_conflict", await manager.PostAsync($"units/{unit}/unpublish", new { version = 1 })),
            ("unit.not_found", await manager.GetAsync($"units/{Guid.NewGuid()}")),
            ("unit.not_marketable", await TryMoveAsync(manager, unit, "publish")),
            ("property.not_empty", await manager.DeleteAsync($"properties/{property}")),
            ("common.forbidden", await manager.GetAsync("users")),
            ("common.invalid_request", await manager.GetAsync("units?type=Castle"))
        })
        {
            Refused(code, result);
            InArabic(result.Message);
        }
    }

    private static void InArabic(string? message) => Assert.Contains(message!, x => x is >= '\u0600' and <= '\u06ff');
}
