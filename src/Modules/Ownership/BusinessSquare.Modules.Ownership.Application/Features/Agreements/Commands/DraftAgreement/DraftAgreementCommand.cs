using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Ownership.Domain;

namespace BusinessSquare.Modules.Ownership.Application.Features.Agreements.Commands.DraftAgreement;

public sealed record DraftAgreementCommand(Guid PropertyId, Guid OwnerId, AgreementType Type, string ReferenceNumber, DateOnly StartDate, DateOnly? EndDate)
    : ICommand<BaseResponse<Guid>>;
