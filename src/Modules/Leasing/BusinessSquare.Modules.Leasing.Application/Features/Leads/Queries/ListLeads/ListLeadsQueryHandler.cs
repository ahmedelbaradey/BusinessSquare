using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Leasing.Application.Abstractions;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Dtos;

namespace BusinessSquare.Modules.Leasing.Application.Features.Leads.Queries.ListLeads;

internal sealed class ListLeadsQueryHandler(ILeadReader leads, ILeadNames names) : IQueryHandler<ListLeadsQuery, BaseResponse<PaginatedResult<LeadListItemDto>>>
{
    public async Task<BaseResponse<PaginatedResult<LeadListItemDto>>> Handle(ListLeadsQuery request, CancellationToken ct)
    {
        var page = await leads.ListAsync(new LeadFilter(request.EmployeeId, request.Assigned, request.Delivery), request, ct);
        return Response.Success(page with { Items = await names.AddToAsync(page.Items, ct) });
    }
}
