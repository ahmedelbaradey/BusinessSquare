using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Leasing.Application.Abstractions;

namespace BusinessSquare.Modules.Leasing.Application.Features.Leads.Commands.ChooseLeadContact;

internal sealed class ChooseLeadContactCommandHandler(ILeadContactChooser contacts) : ICommandHandler<ChooseLeadContactCommand, BaseResponse<bool>>
{
    public async Task<BaseResponse<bool>> Handle(ChooseLeadContactCommand request, CancellationToken ct)
    {
        await contacts.ChooseAsync(request.LeadId, request.ContactId, ct);
        return Response.Success(true);
    }
}
