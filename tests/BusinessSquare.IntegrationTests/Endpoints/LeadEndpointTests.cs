using System.Text.Json;
using Xunit;

namespace BusinessSquare.IntegrationTests.Endpoints;

[Collection(EndpointCollection.Name)]
public class LeadEndpointTests(ApiFactory api)
{
    [Fact, Covers("POST public/viewing-requests")]
    public async Task A_visitor_gets_a_reference_number()
    {
        var (_, unit) = await NewUnitAsync();
        var answer = await api.Anonymous().PostAsync("public/viewing-requests", ApiFactory.ViewingRequest(unit, api.NewPhone()));
        Assert.Equal(201, answer.Status);
        Assert.Matches("^BS-[2-9A-HJ-NP-Z]{8}$", answer.Data.GetString());
    }

    [Fact, Covers("POST public/space-requests")]
    public async Task A_request_for_any_suitable_space_reaches_the_leads_without_a_unit()
    {
        await api.NewCompanyAsync(); // Somebody has to take it.
        var lead = await api.NewSpaceRequestAsync();
        var data = (await api.Admin.GetAsync($"leads/{lead}")).Data;
        Assert.Equal((JsonValueKind.Null, JsonValueKind.Null), (data.GetProperty("unitId").ValueKind, data.GetProperty("property").ValueKind));
        Assert.Equal(("New Cairo", "CoreAndShell", "PhoneCall", 1200m), (Text(data, "city"), Text(data, "deliveryLevel"), Text(data, "contactBy"), data.GetProperty("areaSqm").GetDecimal()));
        Assert.Contains(lead, Ids(await api.Admin.GetAsync("leads?pageSize=100")));
        var visit = await api.Admin.PostAsync($"leads/{lead}/viewings", new { startsAt = DateTimeOffset.UtcNow.AddDays(1), employeeId = await api.AdminIdAsync() });
        Assert.Equal((422, "viewing.unit_needed"), (visit.Status, visit.Code));
    }

    [Fact, Covers("GET leads")]
    public async Task List_finds_requests_by_what_is_known_about_them()
    {
        var (company, unit) = await NewUnitAsync();
        var phone = api.NewPhone();
        var lead = await api.NewLeadAsync(unit, phone, name: "Hoda Samir", campaign: "autumn");
        await api.NewLeadAsync(unit);
        var (manager, _, _) = await api.NewUserAsync("LeasingManager", company);
        Assert.Equal(2, (await manager.GetAsync("leads")).Total);
        foreach (var search in new[] { "hoda", phone, "%2B20" + phone[1..], phone[5..] })
            Assert.Contains(lead, Ids(await manager.GetAsync($"leads?search={search}")));
        var found = Assert.Single((await manager.GetAsync("leads?search=hoda")).Data.GetProperty("items").EnumerateArray());
        Assert.Equal(("Campaign", "autumn", "Waiting", "Tower"), (Text(found, "source"), Text(found, "campaign"), Text(found, "delivery"), found.GetProperty("property").GetProperty("en").GetString()));
        Assert.Equal((2, 0, 0), ((await manager.GetAsync("leads?assigned=false")).Total, (await manager.GetAsync("leads?assigned=true")).Total, (await manager.GetAsync("leads?delivery=NeedsContactChoice")).Total));
    }

    [Fact, Covers("GET leads/{id}")]
    public async Task Get_shows_what_the_visitor_wrote()
    {
        var (_, unit) = await NewUnitAsync();
        var phone = api.NewPhone();
        var data = (await api.Admin.GetAsync($"leads/{await api.NewLeadAsync(unit, phone)}")).Data;
        Assert.Equal(("Sara Adel", "+20" + phone[1..], "WhatsApp", "ar", "meta"), (Text(data, "name"), Text(data, "phone"), Text(data, "contactBy"), Text(data, "language"), Text(data, "utmSource")));
        Assert.Equal(unit, data.GetProperty("unitId").GetGuid());
    }

    [Fact, Covers("GET leads/{id}/employees")]
    public async Task Employees_are_active_sales_people_of_the_branch_and_its_company()
    {
        var company = await api.NewCompanyAsync();
        var (branch, sibling) = (await api.NewBranchAsync(company), await api.NewBranchAsync(company));
        var lead = await api.NewLeadAsync(await api.NewPublishedUnitAsync((await api.NewFloorAsync(branch)).Floor));
        var (here, above) = ((await api.NewUserAsync("Sales", branch)).Id, (await api.NewUserAsync("Sales", company)).Id);
        await api.NewUserAsync("Sales", sibling);
        await api.NewUserAsync("BranchManager", branch);
        var left = (await api.NewUserAsync("Sales", branch)).Id;
        await api.Admin.PutAsync($"users/{left}/status", new { status = "Suspended", reason = "Left" });

        var listed = (await api.Admin.GetAsync($"leads/{lead}/employees")).Data.EnumerateArray().Select(x => x.GetProperty("id").GetGuid()).ToHashSet();
        Assert.Contains(here, listed);
        Assert.Contains(above, listed);
        Assert.DoesNotContain(left, listed);
        Assert.Equal(3, listed.Count); // The third is the tests' own admin, who can do everything.
    }

    [Fact, Covers("PUT leads/{id}/employee")]
    public async Task Assign_counts_once_it_was_sent()
    {
        var (company, unit) = await NewUnitAsync();
        var lead = await api.NewLeadAsync(unit);
        var (_, employee, _) = await api.NewUserAsync("Sales", company);
        Assert.Equal(200, (await api.AssignAsync(api.Admin, lead, employee)).Status);
        Assert.Equal((null, employee), await EmployeesAsync(lead));
        await api.DeliverAsync();
        Assert.Equal((employee, null), await EmployeesAsync(lead));
        Assert.Equal("Test User", Text((await api.Admin.GetAsync($"leads/{lead}")).Data, "employeeName"));
    }

    [Fact, Covers("GET leads/{id}/contacts")]
    public async Task Contacts_are_empty_when_there_is_nothing_to_choose()
    {
        var (_, unit) = await NewUnitAsync();
        Assert.Empty((await api.Admin.GetAsync($"leads/{await api.NewLeadAsync(unit)}/contacts")).Data.EnumerateArray());
    }

    [Fact, Covers("PUT leads/{id}/contact")]
    public async Task Choosing_a_contact_settles_whose_request_it_is()
    {
        var (_, unit) = await NewUnitAsync();
        var (phone, email) = (api.NewPhone(), $"{api.Unique("visitor")}@test.local");
        await api.NewLeadAsync(unit, phone, name: "Has the phone");
        await api.NewLeadAsync(unit, api.NewPhone(), email, "Has the email");
        await api.DeliverAsync();
        var lead = await api.NewLeadAsync(unit, phone, email);
        await api.DeliverAsync();
        Assert.Equal("NeedsContactChoice", Text((await api.Admin.GetAsync($"leads/{lead}")).Data, "delivery"));

        var options = (await api.Admin.GetAsync($"leads/{lead}/contacts")).Data.EnumerateArray().ToDictionary(x => Text(x, "name"), x => Text(x, "id"));
        Assert.Equal(["Has the email", "Has the phone"], options.Keys.Order());
        Assert.Equal((422, "lead.not_one_of_the_contacts"), await api.Admin.PutAsync($"leads/{lead}/contact", new { contactId = "contact-1" }) is var wrong ? (wrong.Status, wrong.Code) : default);
        Assert.Equal(200, (await api.Admin.PutAsync($"leads/{lead}/contact", new { contactId = options["Has the email"] })).Status);
        await api.DeliverAsync();
        Assert.Equal("Delivered", Text((await api.Admin.GetAsync($"leads/{lead}")).Data, "delivery"));
        Assert.Equal(options["Has the email"], await api.ScalarAsync<string>($"SELECT \"ContactId\" FROM leasing.\"Deliveries\" WHERE \"LeadId\" = '{lead}'"));
        Assert.Equal("lead.no_contact_to_choose", (await api.Admin.PutAsync($"leads/{lead}/contact", new { contactId = options["Has the phone"] })).Code);
    }

    [Fact, Covers("POST leads/{id}/send-now")]
    public async Task Send_now_is_for_requests_that_wait()
    {
        var (_, unit) = await NewUnitAsync();
        var lead = await api.NewLeadAsync(unit);
        Assert.Equal(200, (await api.Admin.PostAsync($"leads/{lead}/send-now")).Status);
        await api.DeliverAsync();
        Assert.Equal((422, "lead.nothing_to_send"), await api.Admin.PostAsync($"leads/{lead}/send-now") is var sent ? (sent.Status, sent.Code) : default);
    }

    [Fact, Covers("GET my-leads")]
    public async Task My_leads_are_only_mine()
    {
        var (company, unit) = await NewUnitAsync();
        var (mine, _) = (await api.NewLeadAsync(unit), await api.NewLeadAsync(unit));
        var (me, id, _) = await api.NewUserAsync("Sales", company);
        await api.AssignAsync(api.Admin, mine, id);
        await api.DeliverAsync();
        Assert.Equal([mine], Ids(await me.GetAsync("my-leads")));
    }

    [Fact, Covers("GET my-leads/{id}")]
    public async Task My_lead_shows_how_to_reach_the_visitor()
    {
        var (company, unit) = await NewUnitAsync();
        var phone = api.NewPhone();
        var lead = await api.NewLeadAsync(unit, phone);
        var (me, id, _) = await api.NewUserAsync("Sales", company);
        await api.AssignAsync(api.Admin, lead, id);
        await api.DeliverAsync();
        Assert.Equal("+20" + phone[1..], Text((await me.GetAsync($"my-leads/{lead}")).Data, "phone"));
    }

    private async Task<(Guid Company, Guid Unit)> NewUnitAsync()
    {
        var company = await api.NewCompanyAsync();
        return (company, await api.NewPublishedUnitAsync((await api.NewFloorAsync(company)).Floor));
    }

    private async Task<(Guid? Employee, Guid? Proposed)> EmployeesAsync(Guid lead)
    {
        var data = (await api.Admin.GetAsync($"leads/{lead}")).Data;
        return (Id(data, "employeeId"), Id(data, "proposedEmployeeId"));
    }

    private static Guid? Id(JsonElement x, string field) => x.GetProperty(field) is { ValueKind: JsonValueKind.String } id ? id.GetGuid() : null;
    private static string Text(JsonElement x, string field) => x.GetProperty(field).GetString()!;
    private static IEnumerable<Guid> Ids(ApiResult list) => list.Data.GetProperty("items").EnumerateArray().Select(x => x.GetProperty("id").GetGuid());
}
