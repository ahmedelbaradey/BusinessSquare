using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Leasing.Application.Abstractions;

namespace BusinessSquare.Modules.Leasing.Application.Features.Leads.Commands.DeliverLead;

internal sealed class DeliverLeadCommandHandler(ILeadDeliverer deliverer) : ICommandHandler<DeliverLeadCommand, BaseResponse<bool>>
{
    public async Task<BaseResponse<bool>> Handle(DeliverLeadCommand request, CancellationToken ct)
    {
        await deliverer.DeliverAsync(request.LeadId, ct);
        return Response.Success(true);
    }
}
