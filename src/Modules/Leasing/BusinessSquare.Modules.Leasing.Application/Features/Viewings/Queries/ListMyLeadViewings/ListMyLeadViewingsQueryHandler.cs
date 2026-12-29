using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Leasing.Application.Abstractions;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Dtos;

namespace BusinessSquare.Modules.Leasing.Application.Features.Viewings.Queries.ListMyLeadViewings;

internal sealed class ListMyLeadViewingsQueryHandler(IViewingReader viewings, IViewingNames names, ICurrentUserService currentUser) : IQueryHandler<ListMyLeadViewingsQuery, BaseResponse<IReadOnlyList<ViewingDto>>>
{
    public async Task<BaseResponse<IReadOnlyList<ViewingDto>>> Handle(ListMyLeadViewingsQuery request, CancellationToken ct) =>
        Response.Success(await names.AddToAsync(await viewings.ListOfLeadAsync(request.LeadId, currentUser.UserId ?? Guid.Empty, ct), ct));
}
