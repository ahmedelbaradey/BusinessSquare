using System.Text.Json;
using Xunit;

namespace BusinessSquare.IntegrationTests;

/// <summary>Rules R13 and R65 of the kit for viewings, with the stand-in in the place of HubSpot.</summary>
public class ViewingRuleTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task The_CRM_hears_about_every_step_and_the_deal_moves_to_visit()
    {
        var (company, _, lead) = await NewLeadAsync();
        await api.DeliverAsync();
        Assert.Equal("New", await StageAsync(lead));
        var (_, sales, email) = await api.NewUserAsync("Sales", company);
        var viewing = await api.NewViewingAsync(lead, sales);
        await api.DeliverAsync();
        Assert.Equal(("Visit", $"Confirmed  {email}"), (await StageAsync(lead), await ReportedAsync(viewing)));

        await api.BeginAsync(viewing);
        Assert.Equal(200, (await ChangeAsync(viewing, "outcome", new { outcome = "Interested" })).Status);
        await api.DeliverAsync();
        Assert.Equal(("Visit", $"Done Interested {email}"), (await StageAsync(lead), await ReportedAsync(viewing)));
    }

    [Fact]
    public async Task A_cancelled_viewing_moves_no_deal_and_a_deal_never_moves_back()
    {
        var (_, _, lead) = await NewLeadAsync();
        var viewing = await api.NewViewingAsync(lead);
        await ChangeAsync(viewing, "cancellation");
        await api.DeliverAsync();
        Assert.Equal(("New", $"Cancelled  {ApiFactory.AdminEmail}"), (await StageAsync(lead), await ReportedAsync(viewing)));

        await api.ExecuteAsync($"UPDATE crm_stand_in.\"Deals\" SET \"Stage\" = 'Proposal' WHERE \"Id\" = '{await DealOfAsync(lead)}'");
        await api.NewViewingAsync(lead);
        await api.DeliverAsync();
        Assert.Equal("Proposal", await StageAsync(lead));
    }

    [Fact]
    public async Task Viewings_go_on_while_the_CRM_is_away()
    {
        var (_, _, lead) = await NewLeadAsync();
        await api.DeliverAsync();
        await api.ExecuteAsync("ALTER SCHEMA crm_stand_in RENAME TO gone");
        var viewing = await api.NewViewingAsync(lead);
        await api.DeliverAsync();
        await api.BeginAsync(viewing);
        Assert.Equal(200, (await ChangeAsync(viewing, "outcome", new { outcome = "NotSuitable" })).Status);
        await api.DeliverAsync();
        var waiting = (await api.Admin.GetAsync($"leads/{lead}")).Data;
        Assert.Equal(("Delivered", "Unavailable"), (waiting.GetProperty("delivery").GetString(), waiting.GetProperty("deliveryProblem").GetString()));

        await api.ExecuteAsync("ALTER SCHEMA gone RENAME TO crm_stand_in");
        await api.DeliverAsync();
        Assert.Equal(("Visit", $"Done NotSuitable {ApiFactory.AdminEmail}"), (await StageAsync(lead), await ReportedAsync(viewing)));
        Assert.Equal(JsonValueKind.Null, (await api.Admin.GetAsync($"leads/{lead}")).Data.GetProperty("deliveryProblem").ValueKind);
    }

    [Fact]
    public async Task A_planned_viewing_goes_with_the_request_to_its_new_employee()
    {
        var (company, unit, first) = await NewLeadAsync();
        var phone = await api.ScalarAsync<string>($"SELECT \"Phone\" FROM leasing.\"Leads\" WHERE \"Id\" = '{first}'");
        var second = await api.NewLeadAsync(unit, phone);
        var (omar, omarId, _) = await api.NewUserAsync("Sales", company);
        var (mona, monaId, monaEmail) = await api.NewUserAsync("Sales", company);
        await api.AssignAsync(api.Admin, first, omarId);
        await api.DeliverAsync();
        // Both requests are in one deal. Omar shows the unit for the second one; the admin does it for the first.
        var (byAdmin, byOmar) = (await api.NewViewingAsync(first), await omar.CreateAsync($"my-leads/{second}/viewings", new { startsAt = DateTimeOffset.UtcNow.AddDays(2) }));

        await api.AssignAsync(api.Admin, first, monaId);
        await api.DeliverAsync();
        await api.DeliverAsync();
        Assert.Equal((await api.AdminIdAsync(), monaId), (await EmployeeOfAsync(byAdmin), await EmployeeOfAsync(byOmar)));
        Assert.Equal($"Confirmed  {monaEmail}", await ReportedAsync(byOmar));
        Assert.Equal((404, 200, 200), ((await omar.GetAsync($"my-viewings/{byOmar}")).Status, (await mona.GetAsync($"my-viewings/{byOmar}")).Status, (await mona.GetAsync($"my-viewings/{byAdmin}")).Status));
    }

    [Fact]
    public async Task One_request_has_one_planned_viewing_however_often_the_button_is_pressed()
    {
        var (_, _, lead) = await NewLeadAsync();
        var body = new { startsAt = DateTimeOffset.UtcNow.AddDays(1), employeeId = await api.AdminIdAsync() };
        var answers = await Task.WhenAll(Enumerable.Range(0, 6).Select(_ => api.Admin.PostAsync($"leads/{lead}/viewings", body)));
        Assert.Single(answers, x => x.Status == 201);
        Assert.All(answers.Where(x => x.Status != 201), x => Assert.Equal((422, "viewing.already_planned"), (x.Status, x.Code)));
    }

    [Fact]
    public async Task Two_people_cannot_both_change_the_same_viewing()
    {
        var viewing = await api.NewViewingAsync((await NewLeadAsync()).Lead);
        var version = (await api.Admin.GetAsync($"viewings/{viewing}")).Version;
        var answers = await Task.WhenAll(Enumerable.Range(1, 5).Select(async x =>
            await api.Admin.PutAsync($"viewings/{viewing}/appointment", new { startsAt = DateTimeOffset.UtcNow.AddDays(x), employeeId = await api.AdminIdAsync(), version })));
        Assert.Single(answers, x => x.Status == 200);
        Assert.All(answers.Where(x => x.Status != 200), x => Assert.Equal("common.concurrency_conflict", x.Code));
    }

    [Fact]
    public async Task Only_people_who_work_with_viewings_there_can_show_the_unit()
    {
        var (company, _, lead) = await NewLeadAsync();
        var (_, finance, _) = await api.NewUserAsync("Finance", company);
        var (_, elsewhere, _) = await api.NewUserAsync("Sales");
        var (_, sales, _) = await api.NewUserAsync("Sales", company);
        foreach (var wrong in new[] { finance, elsewhere, Guid.NewGuid() })
            Assert.Equal((422, "viewing.employee_cannot_show_it"), await PlanAsync(wrong));

        var viewing = await api.NewViewingAsync(lead, sales);
        await api.Admin.PutAsync($"users/{sales}/status", new { status = "Suspended", reason = "Left" });
        // The time can still change while somebody looks for a replacement.
        Assert.Equal(200, (await ChangeAsync(viewing, "appointment", new { startsAt = DateTimeOffset.UtcNow.AddDays(4), employeeId = sales })).Status);
        Assert.Equal("viewing.employee_cannot_show_it", (await ChangeAsync(viewing, "appointment", new { startsAt = DateTimeOffset.UtcNow.AddDays(4), employeeId = finance })).Code);

        async Task<(int, string?)> PlanAsync(Guid employee) =>
            await api.Admin.PostAsync($"leads/{lead}/viewings", new { startsAt = DateTimeOffset.UtcNow.AddDays(1), employeeId = employee }) is var r ? (r.Status, r.Code) : default;
    }

    [Fact]
    public async Task The_past_is_refused_in_the_callers_language()
    {
        var (_, _, lead) = await NewLeadAsync();
        var result = await api.Admin.PostAsync($"leads/{lead}/viewings", new { startsAt = DateTimeOffset.UtcNow.AddMinutes(-1), employeeId = await api.AdminIdAsync() });
        Assert.Equal((422, "viewing.not_in_the_future", "Choose a time that is still to come."), (result.Status, result.Code, result.Message));
    }

    [Fact]
    public async Task Everybody_stays_with_their_own()
    {
        var (company, _, lead) = await NewLeadAsync();
        var (colleague, _, _) = await api.NewUserAsync("Sales", company);
        var (other, _, _) = await api.NewUserAsync("LeasingManager");
        var (branch, _, _) = await api.NewUserAsync("BranchManager", company);
        var (management, _, _) = await api.NewUserAsync("Management", company);
        var viewing = await api.NewViewingAsync(lead);
        var version = (await api.Admin.GetAsync($"viewings/{viewing}")).Version;

        Assert.Equal((404, 404), ((await colleague.PutAsync($"my-viewings/{viewing}/cancellation", new { version })).Status, (await colleague.PostAsync($"my-leads/{lead}/viewings", new { startsAt = DateTimeOffset.UtcNow.AddDays(1) })).Status));
        Assert.Equal((404, 404), ((await other.PutAsync($"viewings/{viewing}/cancellation", new { version })).Status, (await other.GetAsync($"leads/{lead}/viewings")).Status));
        // Requests are not the Branch Manager's, so they cannot plan the first viewing of one, only change what is planned.
        Assert.Equal((403, 200), ((await branch.PostAsync($"leads/{lead}/viewings", new { startsAt = DateTimeOffset.UtcNow.AddDays(1), employeeId = Guid.NewGuid() })).Status, (await branch.GetAsync($"viewings/{viewing}")).Status));
        Assert.Equal((200, 403), ((await management.GetAsync($"viewings/{viewing}")).Status, (await management.PutAsync($"viewings/{viewing}/cancellation", new { version })).Status));
        Assert.Equal("Confirmed", (await api.Admin.GetAsync($"viewings/{viewing}")).Data.GetProperty("status").GetString());
    }

    private async Task<(Guid Company, Guid Unit, Guid Lead)> NewLeadAsync()
    {
        var company = await api.NewCompanyAsync();
        var unit = await api.NewPublishedUnitAsync((await api.NewFloorAsync(company)).Floor);
        return (company, unit, await api.NewLeadAsync(unit));
    }

    private async Task<ApiResult> ChangeAsync(Guid viewing, string what, object? values = null)
    {
        var body = JsonSerializer.SerializeToNode(values ?? new { })!.AsObject();
        body["version"] = (await api.Admin.GetAsync($"viewings/{viewing}")).Version;
        return await api.Admin.PutAsync($"viewings/{viewing}/{what}", body);
    }

    private async Task<Guid> EmployeeOfAsync(Guid viewing) => (await api.Admin.GetAsync($"viewings/{viewing}")).Data.GetProperty("employeeId").GetGuid();
    private Task<string> DealOfAsync(Guid lead) => api.ScalarAsync<string>($"SELECT \"DealId\" FROM leasing.\"Deliveries\" WHERE \"LeadId\" = '{lead}'");
    private async Task<string> StageAsync(Guid lead) => await api.ScalarAsync<string>($"SELECT \"Stage\" FROM crm_stand_in.\"Deals\" WHERE \"Id\" = '{await DealOfAsync(lead)}'");
    private Task<string> ReportedAsync(Guid viewing) => api.ScalarAsync<string>(
        $"SELECT \"Status\" || ' ' || coalesce(\"Outcome\", '') || ' ' || \"EmployeeEmail\" FROM crm_stand_in.\"Viewings\" WHERE \"Id\" = '{viewing}'");
}
