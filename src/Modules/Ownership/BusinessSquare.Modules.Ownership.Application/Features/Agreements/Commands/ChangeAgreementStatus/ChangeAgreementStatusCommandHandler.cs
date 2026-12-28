using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Ownership.Application.Abstractions;

namespace BusinessSquare.Modules.Ownership.Application.Features.Agreements.Commands.ChangeAgreementStatus;

internal sealed class ChangeAgreementStatusCommandHandler(IAgreementWriter agreements) : ICommandHandler<ChangeAgreementStatusCommand, BaseResponse<bool>>
{
    public async Task<BaseResponse<bool>> Handle(ChangeAgreementStatusCommand request, CancellationToken ct)
    {
        await agreements.ChangeStatusAsync(request, ct);
        return Response.Success(true);
    }
}
