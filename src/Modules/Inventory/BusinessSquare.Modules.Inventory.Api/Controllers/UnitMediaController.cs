using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Infrastructure.Web;
using BusinessSquare.Modules.Inventory.Application.Features.Media.Commands.DeleteUnitMedia;
using BusinessSquare.Modules.Inventory.Application.Features.Media.Commands.UploadUnitMedia;
using BusinessSquare.Modules.Inventory.Application.Features.Media.Queries.DownloadUnitMedia;
using BusinessSquare.Modules.Inventory.Domain;
using BusinessSquare.Shared.Contracts;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BusinessSquare.Modules.Inventory.Api.Controllers;

[Route("api/v1/units")]
public sealed class UnitMediaController(ISender sender) : ApiControllerBase
{
    [EndpointSummary("Upload an image or floor plan, up to 10 MB")]
    [ProducesResponseType<BaseResponse<Guid>>(StatusCodes.Status201Created)]
    [HttpPost("{id:guid}/media"), Authorize(Permissions.Units.Edit), RequestSizeLimit(11 * 1024 * 1024)]
    public async Task<ActionResult<BaseResponse<Guid>>> UploadMedia(Guid id, [FromForm] UnitMediaKind kind, IFormFile file)
    {
        await using var content = file.OpenReadStream();
        return await Send(new UploadUnitMediaCommand(id, kind, file.FileName, content));
    }

    [EndpointSummary("Download an image or floor plan")]
    [HttpGet("{id:guid}/media/{mediaId:guid}"), Authorize(Permissions.Units.View), Produces("application/octet-stream")]
    public async Task<ActionResult> DownloadMedia(Guid id, Guid mediaId)
    {
        var response = await sender.Send(new DownloadUnitMediaQuery(id, mediaId), HttpContext.RequestAborted);
        if (response.Data is not { } media) return new JsonResult(response) { StatusCode = response.StatusCode };
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(media.Content, media.ContentType, media.FileName);
    }

    [EndpointSummary("Delete an image or floor plan")]
    [HttpDelete("{id:guid}/media/{mediaId:guid}"), Authorize(Permissions.Units.Edit)]
    public Task<ActionResult<BaseResponse<bool>>> DeleteMedia(Guid id, Guid mediaId) => Send(new DeleteUnitMediaCommand(id, mediaId));
}
