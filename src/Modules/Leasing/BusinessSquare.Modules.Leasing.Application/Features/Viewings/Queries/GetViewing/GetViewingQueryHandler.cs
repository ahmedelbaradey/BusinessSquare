using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Leasing.Application.Abstractions;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Dtos;

namespace BusinessSquare.Modules.Leasing.Application.Features.Viewings.Queries.GetViewing;

internal sealed class GetViewingQueryHandler(IViewingReader viewings, IViewingNames names) : IQueryHandler<GetViewingQuery, BaseResponse<ViewingDto>>
{
    public async Task<BaseResponse<ViewingDto>> Handle(GetViewingQuery request, CancellationToken ct) =>
        Response.Success((await names.AddToAsync([await viewings.GetAsync(request.Id, null, ct)], ct))[0]);
}
