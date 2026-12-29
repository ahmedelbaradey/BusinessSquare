using BusinessSquare.Modules.Leasing.Api.Controllers;
using BusinessSquare.Modules.Leasing.Api.Requests;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Commands.AssignLead;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Commands.ChooseLeadContact;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Commands.SendLeadNow;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Queries.GetLead;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Queries.ListLeadContacts;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Queries.ListLeadEmployees;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Queries.ListLeads;
using BusinessSquare.Shared.Contracts;
using Xunit;

namespace BusinessSquare.UnitTests.Controllers;

public class LeadsControllerTests : ControllerTests<LeadsController>
{
    [Fact]
    public Task List() => Sends(new ListLeadsQuery(Assigned: false), Permissions.Leads.View, x => x.List(new ListLeadsQuery(1, 20, null, false, null, null)));

    [Fact]
    public Task Get() => Sends(new GetLeadQuery(Id), Permissions.Leads.View, x => x.Get(Id));

    [Fact]
    public Task ListEmployees() => Sends(new ListLeadEmployeesQuery(Id), Permissions.Leads.Manage, x => x.ListEmployees(Id));

    [Fact]
    public Task Assign() => Sends(new AssignLeadCommand(Id, OtherId, Version), Permissions.Leads.Manage, x => x.Assign(Id, new AssignLeadRequest(OtherId, Version)));

    [Fact]
    public Task ListContacts() => Sends(new ListLeadContactsQuery(Id), Permissions.Leads.Manage, x => x.ListContacts(Id));

    [Fact]
    public Task ChooseContact() => Sends(new ChooseLeadContactCommand(Id, "c-1"), Permissions.Leads.Manage, x => x.ChooseContact(Id, new ChooseLeadContactRequest("c-1")));

    [Fact]
    public Task SendNow() => Sends(new SendLeadNowCommand(Id), Permissions.Leads.Manage, x => x.SendNow(Id));
}
