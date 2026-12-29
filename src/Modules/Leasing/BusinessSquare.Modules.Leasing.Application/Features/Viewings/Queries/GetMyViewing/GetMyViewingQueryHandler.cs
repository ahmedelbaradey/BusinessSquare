using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Leasing.Application.Abstractions;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Dtos;

namespace BusinessSquare.Modules.Leasing.Application.Features.Viewings.Queries.GetMyViewing;

internal sealed class GetMyViewingQueryHandler(IViewingReader viewings, IViewingNames names, ICurrentUserService currentUser) : IQueryHandler<GetMyViewingQuery, BaseResponse<ViewingDto>>
{
    public async Task<BaseResponse<ViewingDto>> Handle(GetMyViewingQuery request, CancellationToken ct) =>
        Response.Success((await names.AddToAsync([await viewings.GetAsync(request.Id, currentUser.UserId ?? Guid.Empty, ct)], ct))[0]);
}
