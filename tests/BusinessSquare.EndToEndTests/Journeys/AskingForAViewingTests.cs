using BusinessSquare.IntegrationTests;
using Xunit;
using Xunit.Abstractions;

namespace BusinessSquare.EndToEndTests.Journeys;

public class AskingForAViewingTests(TestedSystem system, ITestOutputHelper output) : Journey(system, output)
{
    [Fact]
    public async Task From_the_website_to_a_sales_employee()
    {
        Step("A branch has two offices; one is on the website");
        var company = await OpenCompanyAsync();
        var branch = await OpenBranchAsync(company, "GIZA");
        var leasing = (await HireAsync("LeasingManager", branch)).Api;
        var (sales, colleague) = (await HireAsync("Sales", branch), await HireAsync("Sales", branch));
        var floor = await AddFloorAsync(Admin, await AddPropertyAsync(Admin, branch, $"P-{Run}"));
        var (office, hidden) = (await AddUnitAsync(Admin, floor, "301"), await AddUnitAsync(Admin, floor, "302"));
        await MoveAsync(Admin, office, "physical-status", "Ready");
        await MoveAsync(leasing, office, "availability", "Open");
        await AddPhotoAsync(leasing, office);
        await MoveAsync(leasing, office, "publish");

        Step("A visitor without an account opens it, and cannot open the other one");
        var visitor = System.Anonymous();
        Assert.Equal("Giza", (await visitor.GetAsync($"public/units/{office}")).Data.GetProperty("property").GetProperty("city").GetString());
        Is(404, await visitor.GetAsync($"public/units/{hidden}"));
        Is(401, await visitor.GetAsync($"units/{office}"));

        Step("They mistype their phone number, correct it, and get a reference");
        var submission = Guid.NewGuid();
        object Form(string phone) => new { submissionId = submission, unitId = office, name = $"منى {Run}", phone, contactBy = "WhatsApp", language = "ar", utmSource = "meta", utmCampaign = "autumn" };
        var phone = $"010{Random.Shared.Next(100_000_000):00000000}";
        Is(422, await visitor.PostAsync("public/viewing-requests", Form("12")));
        var first = await visitor.PostAsync("public/viewing-requests", Form(phone));
        Is(201, first);
        Assert.Equal(first.Data.GetString(), (await visitor.PostAsync("public/viewing-requests", Form(phone))).Data.GetString()); // The button was pressed twice.

        Step("It reaches the CRM by itself, and the Leasing Manager finds one request");
        var found = await EventuallyAsync(() => leasing.GetAsync($"leads?search={first.Data.GetString()}"),
            x => x.GetProperty("totalCount").GetInt32() == 1 && x.GetProperty("items")[0].GetProperty("delivery").GetString() == "Delivered");
        var lead = found.GetProperty("items")[0].GetProperty("id").GetGuid();

        Step("They assign it; it is a sales employee's as soon as the CRM has it, and only theirs");
        Is(200, await leasing.PutAsync($"leads/{lead}/employee", new { employeeId = sales.Id, version = (await leasing.GetAsync($"leads/{lead}")).Version }));
        var mine = await EventuallyAsync(() => sales.Api.GetAsync($"my-leads/{lead}"), _ => true);
        Assert.Equal(("+20" + phone[1..], $"منى {Run}"), (mine.GetProperty("phone").GetString(), mine.GetProperty("name").GetString()));
        Is(404, await colleague.Api.GetAsync($"my-leads/{lead}"));
        Is(403, await sales.Api.GetAsync("leads"));

        Step("They call the visitor and agree on a time, and the Branch Manager knows whom to expect");
        var viewing = await sales.Api.CreateAsync($"my-leads/{lead}/viewings", new { startsAt = DateTimeOffset.UtcNow.AddDays(1) });
        var reception = (await HireAsync("BranchManager", branch)).Api;
        Assert.Equal($"منى {Run}", (await reception.GetAsync($"viewings/{viewing}")).Data.GetProperty("visitorName").GetString());
        Is(403, await reception.GetAsync($"leads/{lead}"));
        Is(404, await colleague.Api.GetAsync($"my-viewings/{viewing}"));
        Refused("viewing.not_started", await sales.Api.PutAsync($"my-viewings/{viewing}/outcome", new { outcome = "Interested", version = await VersionAsync() }));

        Step("The visitor is early, sees the office and likes it");
        var soon = DateTimeOffset.UtcNow.AddSeconds(2);
        Is(200, await sales.Api.PutAsync($"my-viewings/{viewing}/appointment", new { startsAt = soon, version = await VersionAsync() }));
        await Task.Delay(TimeSpan.FromSeconds(3));
        Is(200, await sales.Api.PutAsync($"my-viewings/{viewing}/outcome", new { outcome = "Interested", version = await VersionAsync() }));
        Assert.Equal("Interested", (await leasing.GetAsync($"leads/{lead}/viewings")).Data[0].GetProperty("outcome").GetString());
        async Task<uint> VersionAsync() => (await sales.Api.GetAsync($"my-viewings/{viewing}")).Version;

        Step("The visitor asks again for the same office, and it goes to the same employee");
        submission = Guid.NewGuid();
        Is(201, await visitor.PostAsync("public/viewing-requests", Form("+20" + phone[1..])));
        await EventuallyAsync(() => sales.Api.GetAsync("my-leads"), x => x.GetProperty("totalCount").GetInt32() == 2);

        Step("The office is reserved, so nobody can ask for it any more");
        await MoveAsync(leasing, office, "commercial-status", "Reserved");
        Refused("unit.no_longer_available", await visitor.GetAsync($"public/units/{office}"));
        submission = Guid.NewGuid();
        Refused("unit.no_longer_available", await visitor.PostAsync("public/viewing-requests", Form(phone)));
    }
}
