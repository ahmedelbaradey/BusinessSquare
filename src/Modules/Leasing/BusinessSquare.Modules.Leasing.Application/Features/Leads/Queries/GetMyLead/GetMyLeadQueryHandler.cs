using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Leasing.Application.Abstractions;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Dtos;

namespace BusinessSquare.Modules.Leasing.Application.Features.Leads.Queries.GetMyLead;

internal sealed class GetMyLeadQueryHandler(ILeadReader leads, ILeadNames names, ICurrentUserService currentUser) : IQueryHandler<GetMyLeadQuery, BaseResponse<LeadDto>>
{
    public async Task<BaseResponse<LeadDto>> Handle(GetMyLeadQuery request, CancellationToken ct) =>
        Response.Success(await names.AddToAsync(await leads.GetAsync(request.Id, currentUser.UserId ?? Guid.Empty, ct), ct));
}
