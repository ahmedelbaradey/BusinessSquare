using System.Text.Json;
using Xunit;

namespace BusinessSquare.IntegrationTests;

/// <summary>Rules R06, R07, R34 and R37 of the kit, with the stand-in in the place of HubSpot.</summary>
public class LeadDeliveryTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task The_same_phone_number_is_one_contact_with_two_requests_in_one_deal()
    {
        var (_, unit, _) = await NewUnitsAsync();
        var phone = api.NewPhone();
        var first = await api.NewLeadAsync(unit, phone, campaign: "autumn");
        var second = await api.NewLeadAsync(unit, "+20" + phone[1..], $"{api.Unique("v")}@test.local", "Somebody else");
        await api.DeliverAsync();

        var contact = await ContactOfAsync(first);
        Assert.Equal((contact, await DealOfAsync(first)), (await ContactOfAsync(second), await DealOfAsync(second)));
        Assert.Equal(2, await CountAsync("Activities", $"\"DealId\" = '{await DealOfAsync(first)}'"));
        // The first name and source stay; the missing email is added.
        Assert.Equal(1, await CountAsync("Contacts", $"\"Id\" = '{contact}' AND \"Name\" = 'Sara Adel' AND \"Email\" IS NOT NULL"));
        Assert.Equal(1, await CountAsync("Deals", $"\"ContactId\" = '{contact}' AND \"Source\" = 'Campaign' AND \"UtmCampaign\" = 'autumn' AND \"Branch\" = 'Company' AND \"Property\" = 'Tower'"));
    }

    [Fact]
    public async Task Another_unit_or_a_closed_deal_makes_a_new_deal_for_the_same_contact()
    {
        var (_, unit, other) = await NewUnitsAsync();
        var phone = api.NewPhone();
        var (first, second) = (await api.NewLeadAsync(unit, phone), await api.NewLeadAsync(other, phone));
        await api.DeliverAsync();
        Assert.Equal(await ContactOfAsync(first), await ContactOfAsync(second));
        Assert.NotEqual(await DealOfAsync(first), await DealOfAsync(second));

        await api.ExecuteAsync($"UPDATE crm_stand_in.\"Deals\" SET \"Stage\" = 'Lost' WHERE \"Id\" = '{await DealOfAsync(first)}'");
        var third = await api.NewLeadAsync(unit, phone);
        await api.DeliverAsync();
        Assert.Equal(await ContactOfAsync(first), await ContactOfAsync(third));
        Assert.NotEqual(await DealOfAsync(first), await DealOfAsync(third));
    }

    [Fact]
    public async Task Requests_for_any_suitable_space_share_a_deal_that_no_unit_joins()
    {
        var (_, unit, _) = await NewUnitsAsync();
        var phone = api.NewPhone();
        var (first, second, forUnit) = (await api.NewSpaceRequestAsync(phone), await api.NewSpaceRequestAsync(phone), await api.NewLeadAsync(unit, phone));
        await api.DeliverAsync();
        Assert.Equal(await DealOfAsync(first), await DealOfAsync(second));
        Assert.NotEqual(await DealOfAsync(first), await DealOfAsync(forUnit));
        Assert.Equal(1, await CountAsync("Deals", $"\"Id\" = '{await DealOfAsync(first)}' AND \"UnitId\" IS NULL AND \"Property\" IS NULL AND \"Branch\" = 'Company'"));
        Assert.Equal(2, await CountAsync("Activities", $"\"DealId\" = '{await DealOfAsync(first)}' AND \"Request\"->'Space'->>'City' = 'New Cairo'"));
    }

    [Fact]
    public async Task The_same_email_is_the_same_contact_even_from_another_phone()
    {
        var (_, unit, _) = await NewUnitsAsync();
        var email = $"{api.Unique("visitor")}@test.local";
        var (first, second) = (await api.NewLeadAsync(unit, email: email), await api.NewLeadAsync(unit, email: email.ToUpperInvariant()));
        await api.DeliverAsync();
        Assert.Equal(await ContactOfAsync(first), await ContactOfAsync(second));
    }

    [Fact]
    public async Task An_employee_can_be_chosen_before_the_contact_is()
    {
        var (company, unit, other) = await NewUnitsAsync();
        var (phone, email) = (api.NewPhone(), $"{api.Unique("visitor")}@test.local");
        await api.NewLeadAsync(unit, phone);
        await api.NewLeadAsync(unit, email: email);
        await api.DeliverAsync();
        var lead = await api.NewLeadAsync(other, phone, email);
        await api.DeliverAsync();
        var (_, employee, _) = await api.NewUserAsync("Sales", company);
        Assert.Equal(200, (await api.AssignAsync(api.Admin, lead, employee)).Status);
        await api.DeliverAsync();
        Assert.Equal(("NeedsContactChoice", null), await StateAsync(lead));

        var contact = (await api.Admin.GetAsync($"leads/{lead}/contacts")).Data[0].GetProperty("id").GetString();
        await api.Admin.PutAsync($"leads/{lead}/contact", new { contactId = contact });
        await api.DeliverAsync();
        Assert.Equal(("Delivered", employee), await StateAsync(lead));
    }

    [Fact]
    public async Task Everybody_in_a_deal_has_the_same_employee()
    {
        var (company, unit, _) = await NewUnitsAsync();
        var phone = api.NewPhone();
        var first = await api.NewLeadAsync(unit, phone);
        var (_, omar, _) = await api.NewUserAsync("Sales", company);
        var (_, mona, _) = await api.NewUserAsync("Sales", company);
        await api.AssignAsync(api.Admin, first, omar);
        await api.DeliverAsync();

        var second = await api.NewLeadAsync(unit, phone);
        await api.DeliverAsync();
        Assert.Equal(omar, (await StateAsync(second)).Employee);

        await api.AssignAsync(api.Admin, second, mona);
        await api.DeliverAsync();
        Assert.Equal((mona, mona), ((await StateAsync(first)).Employee, (await StateAsync(second)).Employee));
        Assert.Equal(1, await CountAsync("Deals", $"\"Id\" = '{await DealOfAsync(first)}' AND \"EmployeeEmail\" = (SELECT \"Email\" FROM identity.\"Users\" WHERE \"Id\" = '{mona}')"));

        // Mona leaves, so the next request waits for the Leasing Manager again.
        await api.Admin.PutAsync($"users/{mona}/status", new { status = "Suspended", reason = "Left" });
        var third = await api.NewLeadAsync(unit, phone);
        await api.DeliverAsync();
        Assert.Equal(("Delivered", null), await StateAsync(third));
    }

    [Fact]
    public async Task Sending_a_form_again_makes_no_second_request()
    {
        var (_, unit, _) = await NewUnitsAsync();
        var (submission, phone) = (Guid.NewGuid(), api.NewPhone());
        var body = ApiFactory.ViewingRequest(unit, phone, submission: submission);
        var answers = await Task.WhenAll(Enumerable.Range(0, 6).Select(_ => api.Anonymous().PostAsync("public/viewing-requests", body)));
        Assert.All(answers, x => Assert.Equal((201, answers[0].Data.GetString()), (x.Status, x.Data.GetString())));
        // Even when the unit was taken in the meantime, because the request was already accepted.
        await api.MoveUnitAsync(unit, "commercial-status:Reserved");
        Assert.Equal(answers[0].Data.GetString(), (await api.Anonymous().PostAsync("public/viewing-requests", body)).Data.GetString());
        Assert.Equal(1L, await api.ScalarAsync<long>($"SELECT count(*) FROM leasing.\"Leads\" WHERE \"SubmissionId\" = '{submission}'"));
    }

    [Fact]
    public async Task Sending_the_form_for_any_suitable_space_again_makes_no_second_request()
    {
        await api.NewCompanyAsync(); // Somebody has to take it.
        var (submission, phone) = (Guid.NewGuid(), api.NewPhone());
        var answers = await Task.WhenAll(Enumerable.Range(0, 5).Select(_ => api.Anonymous().PostAsync("public/space-requests", ApiFactory.SpaceRequest(phone, submission))));
        Assert.Single(answers.Select(x => x.Data.GetString()).Distinct());
        Assert.Equal(1L, await api.ScalarAsync<long>($"SELECT count(*) FROM leasing.\"Leads\" WHERE \"SubmissionId\" = '{submission}'"));
    }

    [Fact]
    public async Task A_unit_that_was_taken_or_whose_property_closed_cannot_be_asked_for()
    {
        var (_, unit, other) = await NewUnitsAsync();
        await api.MoveUnitAsync(unit, "commercial-status:Reserved");
        await RefusedAsync(unit);
        var property = (await api.Admin.GetAsync($"units/{other}")).Data.GetProperty("propertyId").GetGuid();
        var version = (await api.Admin.GetAsync($"properties/{property}")).Version;
        await api.Admin.PutAsync($"properties/{property}", new { details = ApiFactory.PropertyDetails(), isActive = false, version });
        await RefusedAsync(other);
        await RefusedAsync(Guid.NewGuid());
        Assert.Equal(404, (await api.Anonymous().GetAsync($"public/units/{other}")).Status);

        async Task RefusedAsync(Guid id)
        {
            var answer = await api.Anonymous().PostAsync("public/viewing-requests", ApiFactory.ViewingRequest(id, api.NewPhone()));
            Assert.Equal((422, "unit.no_longer_available"), (answer.Status, answer.Code));
        }
    }

    [Fact]
    public async Task One_request_that_cannot_be_saved_does_not_hold_up_the_others()
    {
        var (_, unit, _) = await NewUnitsAsync();
        var (stuck, next) = (await api.NewLeadAsync(unit), await api.NewLeadAsync(unit));
        await api.ExecuteAsync($"ALTER TABLE leasing.\"Deliveries\" ADD CONSTRAINT stuck CHECK (\"LeadId\" <> '{stuck}' OR \"ContactId\" IS NULL)");
        await api.DeliverAsync();
        Assert.Equal(("Waiting", "Delivered"), ((await StateAsync(stuck)).Delivery, (await StateAsync(next)).Delivery));

        await api.ExecuteAsync("ALTER TABLE leasing.\"Deliveries\" DROP CONSTRAINT stuck");
        await api.DeliverAsync();
        Assert.Equal("Delivered", (await StateAsync(stuck)).Delivery);
        Assert.Equal(1, await CountAsync("Activities", $"\"DealId\" = '{await DealOfAsync(stuck)}'"));
    }

    [Fact]
    public async Task Two_servers_do_not_make_two_contacts_of_one_person()
    {
        var (_, unit, _) = await NewUnitsAsync();
        var phone = api.NewPhone();
        for (var i = 0; i < 4; i++) await api.NewLeadAsync(unit, phone);
        await Task.WhenAll(Enumerable.Range(0, 5).Select(_ => api.DeliverAsync()));
        await api.DeliverAsync();
        Assert.Equal(1, await CountAsync("Contacts", $"\"Phone\" = '+20{phone[1..]}'"));
        Assert.Equal(4, await CountAsync("Activities", $"\"Request\"->'Visitor'->>'Phone' = '+20{phone[1..]}'"));
    }

    private async Task<(Guid Company, Guid Unit, Guid Other)> NewUnitsAsync()
    {
        var company = await api.NewCompanyAsync();
        var floor = (await api.NewFloorAsync(company)).Floor;
        return (company, await api.NewPublishedUnitAsync(floor), await api.NewPublishedUnitAsync(floor));
    }

    private async Task<(string? Delivery, Guid? Employee)> StateAsync(Guid lead)
    {
        var data = (await api.Admin.GetAsync($"leads/{lead}")).Data;
        return (data.GetProperty("delivery").GetString(), data.GetProperty("employeeId").ValueKind == JsonValueKind.Null ? null : data.GetProperty("employeeId").GetGuid());
    }

    private Task<string> ContactOfAsync(Guid lead) => api.ScalarAsync<string>($"SELECT \"ContactId\" FROM leasing.\"Deliveries\" WHERE \"LeadId\" = '{lead}'");
    private Task<string> DealOfAsync(Guid lead) => api.ScalarAsync<string>($"SELECT \"DealId\" FROM leasing.\"Deliveries\" WHERE \"LeadId\" = '{lead}'");
    private Task<long> CountAsync(string table, string where) => api.ScalarAsync<long>($"SELECT count(*) FROM crm_stand_in.\"{table}\" WHERE {where}");
}
