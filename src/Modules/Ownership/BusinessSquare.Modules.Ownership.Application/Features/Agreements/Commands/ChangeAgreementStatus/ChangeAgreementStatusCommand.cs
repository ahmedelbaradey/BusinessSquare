using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Ownership.Domain;

namespace BusinessSquare.Modules.Ownership.Application.Features.Agreements.Commands.ChangeAgreementStatus;

public sealed record ChangeAgreementStatusCommand(Guid PropertyId, Guid AgreementId, AgreementStatus Status, uint Version) : ICommand<BaseResponse<bool>>;
