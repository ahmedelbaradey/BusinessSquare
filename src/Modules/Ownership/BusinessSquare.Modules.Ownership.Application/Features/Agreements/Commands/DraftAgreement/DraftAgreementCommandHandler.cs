using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Ownership.Application.Abstractions;

namespace BusinessSquare.Modules.Ownership.Application.Features.Agreements.Commands.DraftAgreement;

internal sealed class DraftAgreementCommandHandler(IAgreementWriter agreements) : ICommandHandler<DraftAgreementCommand, BaseResponse<Guid>>
{
    public async Task<BaseResponse<Guid>> Handle(DraftAgreementCommand request, CancellationToken ct) =>
        Response.Created(await agreements.DraftAsync(request, ct));
}
