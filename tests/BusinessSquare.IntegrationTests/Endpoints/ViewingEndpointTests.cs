using System.Text.Json;
using Xunit;

namespace BusinessSquare.IntegrationTests.Endpoints;

[Collection(EndpointCollection.Name)]
public class ViewingEndpointTests(ApiFactory api)
{
    [Fact, Covers("POST leads/{leadId}/viewings")]
    public async Task Plan_sets_a_time_and_a_person()
    {
        var (company, lead) = await NewLeadAsync();
        var (_, sales, _) = await api.NewUserAsync("Sales", company);
        var (service, _, _) = await api.NewUserAsync("CustomerService", company);
        var start = Tomorrow(10);
        var viewing = await service.CreateAsync($"leads/{lead}/viewings", new { startsAt = start, employeeId = sales });
        var data = (await api.Admin.GetAsync($"viewings/{viewing}")).Data;
        Assert.Equal((start, "Confirmed", sales), (data.GetProperty("startsAt").GetDateTimeOffset(), Text(data, "status"), data.GetProperty("employeeId").GetGuid()));
    }

    [Fact, Covers("GET leads/{leadId}/viewings")]
    public async Task A_request_shows_its_viewings_the_latest_first()
    {
        var (_, lead) = await NewLeadAsync();
        Assert.Empty((await api.Admin.GetAsync($"leads/{lead}/viewings")).Data.EnumerateArray());
        var first = await api.NewViewingAsync(lead);
        await api.Admin.PutAsync($"viewings/{first}/cancellation", new { version = await VersionAsync(first) });
        var second = await api.NewViewingAsync(lead, startsAt: Tomorrow(10).AddDays(3));
        Assert.Equal([second, first], Ids(await api.Admin.GetAsync($"leads/{lead}/viewings")));
    }

    [Fact, Covers("GET leads/{leadId}/viewings/employees")]
    public async Task Employees_are_those_who_work_with_viewings_in_the_branch_and_its_company()
    {
        var company = await api.NewCompanyAsync();
        var (branch, sibling) = (await api.NewBranchAsync(company), await api.NewBranchAsync(company));
        var lead = await api.NewLeadAsync(await api.NewPublishedUnitAsync((await api.NewFloorAsync(branch)).Floor));
        var expected = new List<Guid> { await api.AdminIdAsync() };
        foreach (var (role, place) in new[] { ("Sales", branch), ("BranchManager", branch), ("LeasingManager", company), ("CustomerService", company) })
            expected.Add((await api.NewUserAsync(role, place)).Id);
        await api.NewUserAsync("Sales", sibling);
        await api.NewUserAsync("Finance", branch);
        var left = (await api.NewUserAsync("Sales", branch)).Id;
        await api.Admin.PutAsync($"users/{left}/status", new { status = "Suspended", reason = "Left" });
        Assert.Equal(expected.Order(), Ids(await api.Admin.GetAsync($"leads/{lead}/viewings/employees")).Order());
    }

    [Fact, Covers("GET viewings")]
    public async Task The_calendar_goes_by_days_in_Egypt()
    {
        var (company, lead) = await NewLeadAsync();
        var (manager, _, _) = await api.NewUserAsync("BranchManager", company);
        // Half past midnight in Cairo is still the evening before in UTC.
        var viewing = await api.NewViewingAsync(lead, startsAt: DateTimeOffset.Parse("2099-01-05T00:30:00+02:00"));
        Assert.Equal([viewing], Ids(await manager.GetAsync("viewings?from=2099-01-05&to=2099-01-05")));
        Assert.Empty((await manager.GetAsync("viewings?from=2099-01-04&to=2099-01-04")).Data.EnumerateArray());

        var found = (await manager.GetAsync("viewings?from=2099-01-01&to=2099-01-31")).Data[0];
        Assert.Equal(("Sara Adel", "Administrator", "Tower"), (Text(found, "visitorName"), Text(found, "employeeName"), Text(found.GetProperty("property"), "en")));
        foreach (var period in new[] { "", "?from=2099-01-01", "?from=2099-01-02&to=2099-01-01", "?from=2099-01-01&to=2099-02-01" })
            Assert.Equal((422, "common.validation_failed"), await manager.GetAsync("viewings" + period) is var r ? (r.Status, r.Code) : default);
    }

    [Fact, Covers("GET viewings/{id}")]
    public async Task Get_tells_the_branch_manager_whom_to_expect()
    {
        var company = await api.NewCompanyAsync();
        var (unit, phone) = (await api.NewPublishedUnitAsync((await api.NewFloorAsync(company)).Floor), api.NewPhone());
        var viewing = await api.NewViewingAsync(await api.NewLeadAsync(unit, phone));
        var (manager, _, _) = await api.NewUserAsync("BranchManager", company);
        var data = (await manager.GetAsync($"viewings/{viewing}")).Data;
        Assert.Equal(("+20" + phone[1..], unit), (Text(data, "phone"), data.GetProperty("unitId").GetGuid()));
    }

    [Fact, Covers("PUT viewings/{id}/appointment")]
    public async Task Reschedule_changes_the_time_and_the_person()
    {
        var (company, lead) = await NewLeadAsync();
        var viewing = await api.NewViewingAsync(lead);
        var (_, sales, _) = await api.NewUserAsync("Sales", company);
        var (manager, _, _) = await api.NewUserAsync("BranchManager", company);
        var body = new { startsAt = Tomorrow(15), employeeId = sales, version = await VersionAsync(viewing) };
        Assert.Equal(200, (await manager.PutAsync($"viewings/{viewing}/appointment", body)).Status);
        var data = (await manager.GetAsync($"viewings/{viewing}")).Data;
        Assert.Equal((Tomorrow(15), sales), (data.GetProperty("startsAt").GetDateTimeOffset(), data.GetProperty("employeeId").GetGuid()));
        Assert.Equal((409, "common.concurrency_conflict"), await manager.PutAsync($"viewings/{viewing}/appointment", body) is var r ? (r.Status, r.Code) : default);
    }

    [Fact, Covers("PUT viewings/{id}/cancellation")]
    public async Task Cancel_ends_it()
    {
        var viewing = await api.NewViewingAsync((await NewLeadAsync()).Lead);
        Assert.Equal(200, (await api.Admin.PutAsync($"viewings/{viewing}/cancellation", new { version = await VersionAsync(viewing) })).Status);
        Assert.Equal("Cancelled", Text((await api.Admin.GetAsync($"viewings/{viewing}")).Data, "status"));
        Assert.Equal((422, "viewing.closed"), await api.Admin.PutAsync($"viewings/{viewing}/cancellation", new { version = await VersionAsync(viewing) }) is var r ? (r.Status, r.Code) : default);
    }

    [Fact, Covers("PUT viewings/{id}/outcome")]
    public async Task An_outcome_is_recorded_once_and_not_too_early()
    {
        var viewing = await api.NewViewingAsync((await NewLeadAsync()).Lead);
        Assert.Equal((422, "viewing.not_started"), await RecordAsync("Interested"));
        await api.BeginAsync(viewing);
        Assert.Equal((200, null), await RecordAsync("NotSuitable"));
        Assert.Equal((422, "viewing.closed"), await RecordAsync("Interested"));
        var data = (await api.Admin.GetAsync($"viewings/{viewing}")).Data;
        Assert.Equal(("Done", "NotSuitable"), (Text(data, "status"), Text(data, "outcome")));

        async Task<(int, string?)> RecordAsync(string outcome) =>
            await api.Admin.PutAsync($"viewings/{viewing}/outcome", new { outcome, version = await VersionAsync(viewing) }) is var r ? (r.Status, r.Status == 200 ? null : r.Code) : default;
    }

    [Fact, Covers("POST my-leads/{leadId}/viewings")]
    public async Task A_sales_employee_plans_for_themselves()
    {
        var (me, id, lead) = await NewOwnLeadAsync();
        var viewing = await me.CreateAsync($"my-leads/{lead}/viewings", new { startsAt = Tomorrow(9) });
        Assert.Equal(id, (await me.GetAsync($"my-viewings/{viewing}")).Data.GetProperty("employeeId").GetGuid());
    }

    [Fact, Covers("GET my-leads/{leadId}/viewings")]
    public async Task My_request_shows_its_viewings()
    {
        var (me, _, lead) = await NewOwnLeadAsync();
        var viewing = await api.NewViewingAsync(lead);
        Assert.Equal([viewing], Ids(await me.GetAsync($"my-leads/{lead}/viewings")));
    }

    [Fact, Covers("GET my-viewings")]
    public async Task My_calendar_has_what_I_do_and_what_others_do_for_my_requests()
    {
        var (me, id, lead) = await NewOwnLeadAsync();
        var unit = (await api.Admin.GetAsync($"leads/{lead}")).Data.GetProperty("unitId").GetGuid();
        var (byAnother, byMe, strange) = (await api.NewViewingAsync(lead, startsAt: Tomorrow(9)),
            await api.NewViewingAsync(await api.NewLeadAsync(unit), id, Tomorrow(11)), await api.NewViewingAsync(await api.NewLeadAsync(unit), startsAt: Tomorrow(10)));
        var day = Tomorrow(9).ToString("yyyy-MM-dd");
        Assert.Equal([byAnother, byMe], Ids(await me.GetAsync($"my-viewings?from={day}&to={day}")));
        Assert.Equal((404, 403), ((await me.GetAsync($"my-viewings/{strange}")).Status, (await me.GetAsync($"viewings/{strange}")).Status));
    }

    [Fact, Covers("GET my-viewings/{id}")]
    public async Task My_viewing_shows_how_to_reach_the_visitor()
    {
        var (me, _, lead) = await NewOwnLeadAsync();
        Assert.StartsWith("+20", Text((await me.GetAsync($"my-viewings/{await api.NewViewingAsync(lead)}")).Data, "phone"));
    }

    [Fact, Covers("PUT my-viewings/{id}/appointment")]
    public async Task Moving_my_viewing_keeps_the_person()
    {
        var (me, _, lead) = await NewOwnLeadAsync();
        var viewing = await api.NewViewingAsync(lead);
        Assert.Equal(200, (await me.PutAsync($"my-viewings/{viewing}/appointment", new { startsAt = Tomorrow(16), version = await VersionAsync(viewing) })).Status);
        var data = (await me.GetAsync($"my-viewings/{viewing}")).Data;
        Assert.Equal((Tomorrow(16), await api.AdminIdAsync()), (data.GetProperty("startsAt").GetDateTimeOffset(), data.GetProperty("employeeId").GetGuid()));
    }

    [Fact, Covers("PUT my-viewings/{id}/cancellation")]
    public async Task I_can_cancel_my_viewing()
    {
        var (me, _, lead) = await NewOwnLeadAsync();
        var viewing = await me.CreateAsync($"my-leads/{lead}/viewings", new { startsAt = Tomorrow(9) });
        Assert.Equal(200, (await me.PutAsync($"my-viewings/{viewing}/cancellation", new { version = await VersionAsync(viewing) })).Status);
        await me.CreateAsync($"my-leads/{lead}/viewings", new { startsAt = Tomorrow(12) }); // There is room for another one.
    }

    [Fact, Covers("PUT my-viewings/{id}/outcome")]
    public async Task I_record_what_came_of_my_viewing()
    {
        var (me, _, lead) = await NewOwnLeadAsync();
        var viewing = await me.CreateAsync($"my-leads/{lead}/viewings", new { startsAt = Tomorrow(9) });
        await api.BeginAsync(viewing);
        Assert.Equal(200, (await me.PutAsync($"my-viewings/{viewing}/outcome", new { outcome = "DidNotAttend", version = await VersionAsync(viewing) })).Status);
        Assert.Equal("DidNotAttend", Text((await me.GetAsync($"my-viewings/{viewing}")).Data, "outcome"));
    }

    private async Task<(Guid Company, Guid Lead)> NewLeadAsync()
    {
        var company = await api.NewCompanyAsync();
        return (company, await api.NewLeadAsync(await api.NewPublishedUnitAsync((await api.NewFloorAsync(company)).Floor)));
    }

    private async Task<(ApiClient Me, Guid Id, Guid Lead)> NewOwnLeadAsync()
    {
        var (company, lead) = await NewLeadAsync();
        var (me, id, _) = await api.NewUserAsync("Sales", company);
        await api.AssignAsync(api.Admin, lead, id);
        await api.DeliverAsync();
        return (me, id, lead);
    }

    private async Task<uint> VersionAsync(Guid viewing) => (await api.Admin.GetAsync($"viewings/{viewing}")).Version;

    private static DateTimeOffset Tomorrow(int hour) => new(DateTime.UtcNow.Date.AddDays(1).AddHours(hour), TimeSpan.Zero);
    private static string Text(JsonElement x, string field) => x.GetProperty(field).GetString()!;
    private static IEnumerable<Guid> Ids(ApiResult list) => list.Data.EnumerateArray().Select(x => x.GetProperty("id").GetGuid());
}
