using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Infrastructure.Web;
using BusinessSquare.Modules.Organizations.Api.Requests;
using BusinessSquare.Modules.Organizations.Application.Features.Organizations.Commands.CreateOrganization;
using BusinessSquare.Modules.Organizations.Application.Features.Organizations.Commands.UpdateOrganization;
using BusinessSquare.Modules.Organizations.Application.Features.Organizations.Dtos;
using BusinessSquare.Modules.Organizations.Application.Features.Organizations.Queries.GetOrganization;
using BusinessSquare.Modules.Organizations.Application.Features.Organizations.Queries.ListOrganizations;
using BusinessSquare.Shared.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BusinessSquare.Modules.Organizations.Api.Controllers;

[Route("api/v1/organizations")]
public sealed class OrganizationsController : ApiControllerBase
{
    [EndpointSummary("Search operating companies and branches")]
    [HttpGet, Authorize(Permissions.Organizations.View)]
    public Task<ActionResult<BaseResponse<PaginatedResult<OrganizationDto>>>> List([FromQuery] ListOrganizationsQuery query) => Send(query);

    [EndpointSummary("Get an organization")]
    [HttpGet("{id:guid}"), Authorize(Permissions.Organizations.View)]
    public Task<ActionResult<BaseResponse<OrganizationDto>>> Get(Guid id) => Send(new GetOrganizationQuery(id));

    [EndpointSummary("Create a company, or a branch of one")]
    [ProducesResponseType<BaseResponse<Guid>>(StatusCodes.Status201Created)]
    [HttpPost, Authorize(Permissions.Organizations.Manage)]
    public Task<ActionResult<BaseResponse<Guid>>> Create(CreateOrganizationCommand command) => Send(command);

    [EndpointSummary("Edit an organization")]
    [HttpPut("{id:guid}"), Authorize(Permissions.Organizations.Manage)]
    public Task<ActionResult<BaseResponse<bool>>> Update(Guid id, UpdateOrganizationRequest r) =>
        Send(new UpdateOrganizationCommand(id, r.NameAr, r.NameEn, r.CommercialRegistrationNumber, r.TaxNumber, r.IsActive, r.Version));
}
