using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Leasing.Application.Abstractions;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Dtos;

namespace BusinessSquare.Modules.Leasing.Application.Features.Leads.Queries.GetLead;

internal sealed class GetLeadQueryHandler(ILeadReader leads, ILeadNames names) : IQueryHandler<GetLeadQuery, BaseResponse<LeadDto>>
{
    public async Task<BaseResponse<LeadDto>> Handle(GetLeadQuery request, CancellationToken ct) =>
        Response.Success(await names.AddToAsync(await leads.GetAsync(request.Id, employeeId: null, ct), ct));
}
