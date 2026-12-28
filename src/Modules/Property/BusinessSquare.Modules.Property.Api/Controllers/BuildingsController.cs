using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Infrastructure.Web;
using BusinessSquare.Modules.Properties.Api.Requests;
using BusinessSquare.Modules.Properties.Application.Features.Buildings.Commands.AddBuilding;
using BusinessSquare.Modules.Properties.Application.Features.Buildings.Commands.DeleteBuilding;
using BusinessSquare.Modules.Properties.Application.Features.Buildings.Commands.UpdateBuilding;
using BusinessSquare.Shared.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BusinessSquare.Modules.Properties.Api.Controllers;

[Route("api/v1/properties")]
public sealed class BuildingsController : ApiControllerBase
{
    [HttpPost("{id:guid}/buildings"), Authorize(Permissions.Properties.Edit)]
    public Task<ActionResult<BaseResponse<Guid>>> AddBuilding(Guid id, AddBuildingRequest r) => Send(new AddBuildingCommand(id, r.Code, r.NameAr, r.NameEn));

    [HttpPut("{id:guid}/buildings/{buildingId:guid}"), Authorize(Permissions.Properties.Edit)]
    public Task<ActionResult<BaseResponse<bool>>> UpdateBuilding(Guid id, Guid buildingId, UpdateBuildingRequest r) =>
        Send(new UpdateBuildingCommand(id, buildingId, r.NameAr, r.NameEn, r.Version));

    [HttpDelete("{id:guid}/buildings/{buildingId:guid}"), Authorize(Permissions.Properties.Edit)]
    public Task<ActionResult<BaseResponse<bool>>> DeleteBuilding(Guid id, Guid buildingId) => Send(new DeleteBuildingCommand(id, buildingId));
}
