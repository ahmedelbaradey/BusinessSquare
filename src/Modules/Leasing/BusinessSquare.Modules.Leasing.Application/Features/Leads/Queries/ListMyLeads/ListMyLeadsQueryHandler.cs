using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Leasing.Application.Abstractions;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Dtos;

namespace BusinessSquare.Modules.Leasing.Application.Features.Leads.Queries.ListMyLeads;

internal sealed class ListMyLeadsQueryHandler(ILeadReader leads, ILeadNames names, ICurrentUserService currentUser) : IQueryHandler<ListMyLeadsQuery, BaseResponse<PaginatedResult<LeadListItemDto>>>
{
    public async Task<BaseResponse<PaginatedResult<LeadListItemDto>>> Handle(ListMyLeadsQuery request, CancellationToken ct)
    {
        var page = await leads.ListAsync(new LeadFilter(currentUser.UserId ?? Guid.Empty), request, ct);
        return Response.Success(page with { Items = await names.AddToAsync(page.Items, ct) });
    }
}
