using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Leasing.Application.Abstractions;

namespace BusinessSquare.Modules.Leasing.Application.Features.Leads.Commands.SendLeadNow;

internal sealed class SendLeadNowCommandHandler(ILeadDeliverer deliverer) : ICommandHandler<SendLeadNowCommand, BaseResponse<bool>>
{
    public async Task<BaseResponse<bool>> Handle(SendLeadNowCommand request, CancellationToken ct)
    {
        await deliverer.HurryAsync(request.LeadId, ct);
        return Response.Success(true);
    }
}
