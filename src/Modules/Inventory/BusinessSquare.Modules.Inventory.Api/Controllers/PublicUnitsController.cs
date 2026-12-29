using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Infrastructure.Web;
using BusinessSquare.Modules.Inventory.Application.Features.PublicUnits.Dtos;
using BusinessSquare.Modules.Inventory.Application.Features.PublicUnits.Queries.DownloadPublicUnitMedia;
using BusinessSquare.Modules.Inventory.Application.Features.PublicUnits.Queries.GetPublicUnit;
using BusinessSquare.Modules.Inventory.Application.Features.PublicUnits.Queries.ListPublicCities;
using BusinessSquare.Modules.Inventory.Application.Features.PublicUnits.Queries.ListPublicUnits;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BusinessSquare.Modules.Inventory.Api.Controllers;

/// <summary>The units on the website, for anyone.</summary>
[Route("api/v1/public"), AllowAnonymous]
public sealed class PublicUnitsController(ISender sender) : ApiControllerBase
{
    [EndpointSummary("Search published units, or list those most similar to another one")]
    [HttpGet("units")]
    public Task<ActionResult<BaseResponse<PaginatedResult<PublicUnitListItemDto>>>> List([FromQuery] ListPublicUnitsQuery query) => Send(query);

    [EndpointSummary("Get a published unit")]
    [HttpGet("units/{id:guid}")]
    public Task<ActionResult<BaseResponse<PublicUnitDto>>> Get(Guid id) => Send(new GetPublicUnitQuery(id));

    [EndpointSummary("Show an image or floor plan of a published unit")]
    [HttpGet("units/{id:guid}/media/{mediaId:guid}"), Produces("application/octet-stream")]
    public async Task<ActionResult> DownloadMedia(Guid id, Guid mediaId)
    {
        var response = await sender.Send(new DownloadPublicUnitMediaQuery(id, mediaId), HttpContext.RequestAborted);
        if (response.Data is not { } media) return new JsonResult(response) { StatusCode = response.StatusCode };
        Response.Headers.XContentTypeOptions = "nosniff";
        // Without the name the file had on somebody's computer.
        return File(media.Content, media.ContentType);
    }

    [EndpointSummary("List the cities that have published units")]
    [HttpGet("cities")]
    public Task<ActionResult<BaseResponse<IReadOnlyList<string>>>> ListCities() => Send(new ListPublicCitiesQuery());
}
