using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Infrastructure.Web;
using BusinessSquare.Modules.Tenancy.Api.Requests;
using BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Commands.CreateTenant;
using BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Commands.UpdateTenant;
using BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Dtos;
using BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Queries.GetTenant;
using BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Queries.ListTenants;
using BusinessSquare.Shared.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BusinessSquare.Modules.Tenancy.Api.Controllers;

[Route("api/v1/tenants")]
public sealed class TenantsController : ApiControllerBase
{
    [EndpointSummary("Search tenants")]
    [HttpGet, Authorize(Permissions.Tenants.View)]
    public Task<ActionResult<BaseResponse<PaginatedResult<TenantDto>>>> List([FromQuery] ListTenantsQuery query) => Send(query);

    [EndpointSummary("Get a tenant with its members")]
    [HttpGet("{id:guid}"), Authorize(Permissions.Tenants.View)]
    public Task<ActionResult<BaseResponse<TenantDetailsDto>>> Get(Guid id) => Send(new GetTenantQuery(id));

    [EndpointSummary("Register a tenant")]
    [ProducesResponseType<BaseResponse<Guid>>(StatusCodes.Status201Created)]
    [HttpPost, Authorize(Permissions.Tenants.Manage)]
    public Task<ActionResult<BaseResponse<Guid>>> Create(CreateTenantCommand command) => Send(command);

    [EndpointSummary("Edit or suspend a tenant")]
    [HttpPut("{id:guid}"), Authorize(Permissions.Tenants.Manage)]
    public Task<ActionResult<BaseResponse<bool>>> Update(Guid id, UpdateTenantRequest r) => Send(new UpdateTenantCommand(
        id, r.NameAr, r.NameEn, r.CommercialRegistrationNumber, r.TaxNumber, r.ContactEmail, r.ContactPhone, r.Status, r.Version));
}
