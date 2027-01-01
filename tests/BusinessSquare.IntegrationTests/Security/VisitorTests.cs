using System.Text.Json;
using Xunit;

namespace BusinessSquare.IntegrationTests.Security;

/// <summary>What someone without an account can find out, and who may see what visitors write.</summary>
public class VisitorTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task The_website_tells_nothing_about_the_business_behind_it()
    {
        var company = await api.NewCompanyAsync();
        var (property, _, floor) = await api.NewFloorAsync(company);
        var unit = await api.NewPublishedUnitAsync(floor);
        await api.NewAgreementAsync(company, property, "Fill", "Floor", floor);
        foreach (var path in new[] { "public/units", $"public/units/{unit}", $"public/units?similarTo={Guid.NewGuid()}" })
        {
            var text = (await api.Anonymous().GetAsync(path)).Data.GetRawText();
            foreach (var secret in new[] { company.ToString(), "organization", "owner", "agreement", "fill", "status", "block", "room.png", "storage", "version", "createdBy" })
                Assert.DoesNotContain(secret, text, StringComparison.OrdinalIgnoreCase);
        }
    }

    [Fact]
    public async Task Similar_units_are_offered_without_saying_anything_about_a_hidden_one()
    {
        var (_, _, floor) = await api.NewFloorAsync(await api.NewCompanyAsync());
        async Task<Guid> AddAsync(string type, decimal area)
        {
            var id = await api.Admin.CreateAsync("units", new { floorId = floor, code = api.Unique("U"), details = new { type, areaSqm = area, deliveryLevels = new[] { "Furnished" } } });
            await api.MoveUnitAsync(id, ApiFactory.Publish);
            return id;
        }
        var (near, far, otherType, large) = (await AddAsync("PrivateOffice", 55), await AddAsync("PrivateOffice", 90), await AddAsync("DayOffice", 50), await AddAsync("ServicedOffice", 400));
        var hidden = await api.NewUnitAsync(floor);
        var mine = new[] { near, far, otherType, large };
        async Task<List<Guid>> OrderAsync(string query) => [.. (await api.Anonymous().GetAsync($"public/units?pageSize=100{query}")).Data.GetProperty("items").EnumerateArray()
            .Select(x => x.GetProperty("id").GetGuid()).Where(mine.Contains)];
        Assert.Equal([near, far, otherType, large], await OrderAsync($"&similarTo={hidden}"));
        Assert.Equal([large, far, near, otherType], await OrderAsync("")); // R54: from the largest down.
        Assert.Equal([far, near], await OrderAsync("&areaFrom=55&areaBelow=400"));
        Assert.DoesNotContain(near, await OrderAsync($"&similarTo={near}"));
        Assert.Equal([otherType], await OrderAsync("&type=DayOffice"));
        Assert.Empty(await OrderAsync("&city=Alexandria"));
        Assert.Equal(4, (await OrderAsync("&city=new%20cairo")).Count);
    }

    [Fact]
    public async Task A_sales_employee_sees_neither_a_colleagues_request_nor_the_units()
    {
        var company = await api.NewCompanyAsync();
        var lead = await api.NewLeadAsync(await api.NewPublishedUnitAsync((await api.NewFloorAsync(company)).Floor));
        var (_, owner, _) = await api.NewUserAsync("Sales", company);
        var (colleague, _, _) = await api.NewUserAsync("Sales", company);
        await api.AssignAsync(api.Admin, lead, owner);
        await api.DeliverAsync();
        Assert.Equal((404, 0), ((await colleague.GetAsync($"my-leads/{lead}")).Status, (await colleague.GetAsync("my-leads")).Total));
        foreach (var path in new[] { $"leads/{lead}", "leads", $"leads/{lead}/employees", "units" }) Assert.Equal(403, (await colleague.GetAsync(path)).Status);
        Assert.Equal(403, (await colleague.PutAsync($"leads/{lead}/employee", new { employeeId = owner, version = 1 })).Status);
    }

    [Fact]
    public async Task A_request_is_assigned_only_inside_the_branch_it_is_for()
    {
        var company = await api.NewCompanyAsync();
        var (here, elsewhere) = (await api.NewBranchAsync(company), await api.NewBranchAsync(company));
        var lead = await api.NewLeadAsync(await api.NewPublishedUnitAsync((await api.NewFloorAsync(here)).Floor));
        var (manager, managerId, _) = await api.NewUserAsync("LeasingManager", here);
        var (otherManager, _, _) = await api.NewUserAsync("LeasingManager", elsewhere);
        var (_, stranger, _) = await api.NewUserAsync("Sales", elsewhere);
        Assert.Equal((404, 0), ((await otherManager.GetAsync($"leads/{lead}")).Status, (await otherManager.GetAsync("leads")).Total));
        foreach (var nobody in new[] { stranger, managerId, Guid.NewGuid() })
            Assert.Equal((422, "lead.employee_cannot_take_it"), await api.AssignAsync(manager, lead, nobody) is var x ? (x.Status, x.Code) : default);
        var (_, right, _) = await api.NewUserAsync("Sales", company);
        var version = (await manager.GetAsync($"leads/{lead}")).Version;
        Assert.Equal(200, (await manager.PutAsync($"leads/{lead}/employee", new { employeeId = right, version })).Status);
        Assert.Equal((409, "common.concurrency_conflict"), await manager.PutAsync($"leads/{lead}/employee", new { employeeId = right, version }) is var late ? (late.Status, late.Code) : default);
    }

    [Fact]
    public async Task Extra_fields_in_the_form_change_nothing()
    {
        var unit = await api.NewPublishedUnitAsync((await api.NewFloorAsync(await api.NewCompanyAsync())).Floor);
        var submission = Guid.NewGuid();
        var answer = await api.Anonymous().PostAsync("public/viewing-requests", new
        {
            submissionId = submission, unitId = unit, name = "Sara", phone = "٠١٠ ٩٩٩٩ ٩٩٩٩", contactBy = "PhoneCall", language = "en",
            employeeId = Guid.NewGuid(), organizationId = Guid.NewGuid(), source = "Campaign", reference = "BS-FAKE", id = submission
        });
        Assert.Equal(201, answer.Status);
        Assert.NotEqual("BS-FAKE", answer.Data.GetString());
        var id = await api.ScalarAsync<Guid>($"SELECT \"Id\" FROM leasing.\"Leads\" WHERE \"SubmissionId\" = '{submission}'");
        Assert.NotEqual(submission, id);
        var lead = (await api.Admin.GetAsync($"leads/{id}")).Data;
        Assert.Equal(("Website", "+201099999999", JsonValueKind.Null), (lead.GetProperty("source").GetString(), lead.GetProperty("phone").GetString(), lead.GetProperty("employeeId").ValueKind));
    }
}
