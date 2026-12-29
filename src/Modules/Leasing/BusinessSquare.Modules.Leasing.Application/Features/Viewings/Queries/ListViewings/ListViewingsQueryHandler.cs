using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Leasing.Application.Abstractions;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Dtos;

namespace BusinessSquare.Modules.Leasing.Application.Features.Viewings.Queries.ListViewings;

internal sealed class ListViewingsQueryHandler(IViewingReader viewings, IViewingNames names) : IQueryHandler<ListViewingsQuery, BaseResponse<IReadOnlyList<ViewingDto>>>
{
    public async Task<BaseResponse<IReadOnlyList<ViewingDto>>> Handle(ListViewingsQuery request, CancellationToken ct) =>
        Response.Success(await names.AddToAsync(await viewings.ListAsync(request.From, request.To, null, ct), ct));
}
