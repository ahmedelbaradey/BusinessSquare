using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Leasing.Application.Abstractions;

namespace BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.CancelViewing;

internal sealed class CancelViewingCommandHandler(IViewingCloser closer) : ICommandHandler<CancelViewingCommand, BaseResponse<bool>>
{
    public async Task<BaseResponse<bool>> Handle(CancelViewingCommand request, CancellationToken ct)
    {
        await closer.CancelAsync(request.Id, request.Version, null, ct);
        return Response.Success(true);
    }
}
