using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Leasing.Application.Abstractions;

namespace BusinessSquare.Modules.Leasing.Application.Features.Leads.Commands.AssignLead;

internal sealed class AssignLeadCommandHandler(ILeadAssigner assigner) : ICommandHandler<AssignLeadCommand, BaseResponse<bool>>
{
    public async Task<BaseResponse<bool>> Handle(AssignLeadCommand request, CancellationToken ct)
    {
        await assigner.ProposeAsync(request.LeadId, request.EmployeeId, request.Version, ct);
        return Response.Success(true);
    }
}
