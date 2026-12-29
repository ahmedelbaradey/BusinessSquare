using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Infrastructure.Web;
using BusinessSquare.Modules.Leasing.Api.Requests;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Commands.AssignLead;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Commands.ChooseLeadContact;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Commands.SendLeadNow;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Dtos;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Queries.GetLead;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Queries.ListLeadContacts;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Queries.ListLeadEmployees;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Queries.ListLeads;
using BusinessSquare.Shared.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BusinessSquare.Modules.Leasing.Api.Controllers;

[Route("api/v1/leads")]
public sealed class LeadsController : ApiControllerBase
{
    [EndpointSummary("Search and filter visitors' requests")]
    [HttpGet, Authorize(Permissions.Leads.View)]
    public Task<ActionResult<BaseResponse<PaginatedResult<LeadListItemDto>>>> List([FromQuery] ListLeadsQuery query) => Send(query);

    [EndpointSummary("Get a request with the visitor's details")]
    [HttpGet("{id:guid}"), Authorize(Permissions.Leads.View)]
    public Task<ActionResult<BaseResponse<LeadDto>>> Get(Guid id) => Send(new GetLeadQuery(id));

    [EndpointSummary("List the employees who may take a request")]
    [HttpGet("{id:guid}/employees"), Authorize(Permissions.Leads.Manage)]
    public Task<ActionResult<BaseResponse<IReadOnlyList<LeadEmployeeDto>>>> ListEmployees(Guid id) => Send(new ListLeadEmployeesQuery(id));

    [EndpointSummary("Assign a request to an employee; it counts once the CRM has confirmed it")]
    [HttpPut("{id:guid}/employee"), Authorize(Permissions.Leads.Manage)]
    public Task<ActionResult<BaseResponse<bool>>> Assign(Guid id, AssignLeadRequest r) => Send(new AssignLeadCommand(id, r.EmployeeId, r.Version));

    [EndpointSummary("List the two contacts to choose from when the phone number and the email belong to different ones")]
    [HttpGet("{id:guid}/contacts"), Authorize(Permissions.Leads.Manage)]
    public Task<ActionResult<BaseResponse<IReadOnlyList<LeadContactDto>>>> ListContacts(Guid id) => Send(new ListLeadContactsQuery(id));

    [EndpointSummary("Choose the contact a request belongs to")]
    [HttpPut("{id:guid}/contact"), Authorize(Permissions.Leads.Manage)]
    public Task<ActionResult<BaseResponse<bool>>> ChooseContact(Guid id, ChooseLeadContactRequest r) => Send(new ChooseLeadContactCommand(id, r.ContactId));

    [EndpointSummary("Send a waiting request to the CRM without waiting for the next try")]
    [HttpPost("{id:guid}/send-now"), Authorize(Permissions.Leads.Manage)]
    public Task<ActionResult<BaseResponse<bool>>> SendNow(Guid id) => Send(new SendLeadNowCommand(id));
}
