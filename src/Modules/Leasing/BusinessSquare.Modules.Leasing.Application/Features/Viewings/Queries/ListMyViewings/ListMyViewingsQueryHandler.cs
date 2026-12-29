using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Leasing.Application.Abstractions;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Dtos;

namespace BusinessSquare.Modules.Leasing.Application.Features.Viewings.Queries.ListMyViewings;

internal sealed class ListMyViewingsQueryHandler(IViewingReader viewings, IViewingNames names, ICurrentUserService currentUser) : IQueryHandler<ListMyViewingsQuery, BaseResponse<IReadOnlyList<ViewingDto>>>
{
    public async Task<BaseResponse<IReadOnlyList<ViewingDto>>> Handle(ListMyViewingsQuery request, CancellationToken ct) =>
        Response.Success(await names.AddToAsync(await viewings.ListAsync(request.From, request.To, currentUser.UserId ?? Guid.Empty, ct), ct));
}
