using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Infrastructure.Web;
using BusinessSquare.Modules.Ownership.Api.Requests;
using BusinessSquare.Modules.Ownership.Application.Features.Agreements.Commands.ChangeAgreementStatus;
using BusinessSquare.Modules.Ownership.Application.Features.Agreements.Commands.DraftAgreement;
using BusinessSquare.Modules.Ownership.Application.Features.Agreements.Dtos;
using BusinessSquare.Modules.Ownership.Application.Features.Agreements.Queries.ListAgreements;
using BusinessSquare.Shared.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BusinessSquare.Modules.Ownership.Api.Controllers;

[Route("api/v1/properties/{propertyId:guid}")]
public sealed class AgreementsController : ApiControllerBase
{
    [EndpointSummary("List the operating agreements of a property")]
    [HttpGet("agreements"), Authorize(Permissions.Agreements.View)]
    public Task<ActionResult<BaseResponse<IReadOnlyList<OwnershipAgreementDto>>>> ListAgreements(Guid propertyId) => Send(new ListAgreementsQuery(propertyId));

    [EndpointSummary("Draft an agreement with an owner of the property")]
    [ProducesResponseType<BaseResponse<Guid>>(StatusCodes.Status201Created)]
    [HttpPost("agreements"), Authorize(Permissions.Agreements.Manage)]
    public Task<ActionResult<BaseResponse<Guid>>> DraftAgreement(Guid propertyId, DraftAgreementRequest r) =>
        Send(new DraftAgreementCommand(propertyId, r.OwnerId, r.Type, r.ReferenceNumber, r.StartDate, r.EndDate));

    [EndpointSummary("Activate or terminate an agreement")]
    [HttpPut("agreements/{agreementId:guid}/status"), Authorize(Permissions.Agreements.Approve)]
    public Task<ActionResult<BaseResponse<bool>>> ChangeAgreementStatus(Guid propertyId, Guid agreementId, ChangeAgreementStatusRequest r) =>
        Send(new ChangeAgreementStatusCommand(propertyId, agreementId, r.Status, r.Version));
}
