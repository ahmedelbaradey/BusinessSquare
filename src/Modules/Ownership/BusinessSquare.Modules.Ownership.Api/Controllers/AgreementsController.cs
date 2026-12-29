using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Infrastructure.Web;
using BusinessSquare.Modules.Ownership.Api.Requests;
using BusinessSquare.Modules.Ownership.Application.Features.Agreements.Commands.ChangeAgreementStatus;
using BusinessSquare.Modules.Ownership.Application.Features.Agreements.Commands.DraftAgreement;
using BusinessSquare.Modules.Ownership.Application.Features.Agreements.Dtos;
using BusinessSquare.Modules.Ownership.Application.Features.Agreements.Queries.ListAgreementPlaces;
using BusinessSquare.Modules.Ownership.Application.Features.Agreements.Queries.ListAgreements;
using BusinessSquare.Modules.Ownership.Application.Features.Agreements.Queries.SearchAgreements;
using BusinessSquare.Shared.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BusinessSquare.Modules.Ownership.Api.Controllers;

[Route("api/v1")]
public sealed class AgreementsController : ApiControllerBase
{
    [EndpointSummary("Search the agreements of every property")]
    [HttpGet("agreements"), Authorize(Permissions.Agreements.View)]
    public Task<ActionResult<BaseResponse<PaginatedResult<OwnershipAgreementDto>>>> SearchAgreements([FromQuery] SearchAgreementsQuery query) => Send(query);

    [EndpointSummary("List the agreements of a property")]
    [HttpGet("properties/{propertyId:guid}/agreements"), Authorize(Permissions.Agreements.View)]
    public Task<ActionResult<BaseResponse<IReadOnlyList<OwnershipAgreementDto>>>> ListAgreements(Guid propertyId) => Send(new ListAgreementsQuery(propertyId));

    [EndpointSummary("List the buildings, floors and units an agreement can cover")]
    [HttpGet("properties/{propertyId:guid}/agreements/places"), Authorize(Permissions.Agreements.Manage)]
    public Task<ActionResult<BaseResponse<IReadOnlyList<AgreementPlaceDto>>>> ListAgreementPlaces(Guid propertyId) => Send(new ListAgreementPlacesQuery(propertyId));

    [EndpointSummary("Draft an agreement for a property, building, floor or unit")]
    [ProducesResponseType<BaseResponse<Guid>>(StatusCodes.Status201Created)]
    [HttpPost("properties/{propertyId:guid}/agreements"), Authorize(Permissions.Agreements.Manage)]
    public Task<ActionResult<BaseResponse<Guid>>> DraftAgreement(Guid propertyId, DraftAgreementRequest r) =>
        Send(new DraftAgreementCommand(propertyId, r.OwnerId, r.Type, r.Coverage, r.PlaceId, r.ReferenceNumber, r.StartDate, r.EndDate));

    [EndpointSummary("Activate or terminate an agreement")]
    [HttpPut("properties/{propertyId:guid}/agreements/{agreementId:guid}/status"), Authorize(Permissions.Agreements.Approve)]
    public Task<ActionResult<BaseResponse<bool>>> ChangeAgreementStatus(Guid propertyId, Guid agreementId, ChangeAgreementStatusRequest r) =>
        Send(new ChangeAgreementStatusCommand(propertyId, agreementId, r.Status, r.Version));
}
