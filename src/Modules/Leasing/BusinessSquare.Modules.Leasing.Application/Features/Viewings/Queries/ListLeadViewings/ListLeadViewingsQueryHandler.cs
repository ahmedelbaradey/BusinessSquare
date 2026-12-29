using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Leasing.Application.Abstractions;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Dtos;

namespace BusinessSquare.Modules.Leasing.Application.Features.Viewings.Queries.ListLeadViewings;

internal sealed class ListLeadViewingsQueryHandler(IViewingReader viewings, IViewingNames names) : IQueryHandler<ListLeadViewingsQuery, BaseResponse<IReadOnlyList<ViewingDto>>>
{
    public async Task<BaseResponse<IReadOnlyList<ViewingDto>>> Handle(ListLeadViewingsQuery request, CancellationToken ct) =>
        Response.Success(await names.AddToAsync(await viewings.ListOfLeadAsync(request.LeadId, null, ct), ct));
}
