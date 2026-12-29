using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Infrastructure.Web;
using BusinessSquare.Modules.Properties.Api.Requests;
using BusinessSquare.Modules.Properties.Application.Features.Properties.Commands.CreateProperty;
using BusinessSquare.Modules.Properties.Application.Features.Properties.Commands.DeleteProperty;
using BusinessSquare.Modules.Properties.Application.Features.Properties.Commands.UpdateProperty;
using BusinessSquare.Modules.Properties.Application.Features.Properties.Dtos;
using BusinessSquare.Modules.Properties.Application.Features.Properties.Queries.GetProperty;
using BusinessSquare.Modules.Properties.Application.Features.Properties.Queries.ListProperties;
using BusinessSquare.Modules.Properties.Application.Features.Properties.Queries.ListPropertyNames;
using BusinessSquare.Shared.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BusinessSquare.Modules.Properties.Api.Controllers;

[Route("api/v1/properties")]
public sealed class PropertiesController : ApiControllerBase
{
    [EndpointSummary("Search and filter properties")]
    [HttpGet, Authorize(Permissions.Properties.View)]
    public Task<ActionResult<BaseResponse<PaginatedResult<PropertyListItemDto>>>> List([FromQuery] ListPropertiesQuery query) => Send(query);

    [EndpointSummary("Search the names of the properties whose agreements you may see")]
    [HttpGet("names"), Authorize(Permissions.Agreements.View)]
    public Task<ActionResult<BaseResponse<PaginatedResult<PropertyNameDto>>>> ListNames([FromQuery] ListPropertyNamesQuery query) => Send(query);

    [EndpointSummary("Get a property with its buildings and floors")]
    [HttpGet("{id:guid}"), Authorize(Permissions.Properties.View)]
    public Task<ActionResult<BaseResponse<PropertyDto>>> Get(Guid id) => Send(new GetPropertyQuery(id));

    [EndpointSummary("Create a property")]
    [ProducesResponseType<BaseResponse<Guid>>(StatusCodes.Status201Created)]
    [HttpPost, Authorize(Permissions.Properties.Create)]
    public Task<ActionResult<BaseResponse<Guid>>> Create(CreatePropertyCommand command) => Send(command);

    [EndpointSummary("Edit a property")]
    [HttpPut("{id:guid}"), Authorize(Permissions.Properties.Edit)]
    public Task<ActionResult<BaseResponse<bool>>> Update(Guid id, UpdatePropertyRequest r) =>
        Send(new UpdatePropertyCommand(id, r.Details, r.IsActive, r.Version));

    [EndpointSummary("Delete a property that has no buildings or agreements")]
    [HttpDelete("{id:guid}"), Authorize(Permissions.Properties.Delete)]
    public Task<ActionResult<BaseResponse<bool>>> Delete(Guid id) => Send(new DeletePropertyCommand(id));
}
