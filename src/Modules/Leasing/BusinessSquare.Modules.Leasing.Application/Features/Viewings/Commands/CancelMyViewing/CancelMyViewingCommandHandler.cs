using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Leasing.Application.Abstractions;

namespace BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.CancelMyViewing;

internal sealed class CancelMyViewingCommandHandler(IViewingCloser closer, ICurrentUserService currentUser) : ICommandHandler<CancelMyViewingCommand, BaseResponse<bool>>
{
    public async Task<BaseResponse<bool>> Handle(CancelMyViewingCommand request, CancellationToken ct)
    {
        await closer.CancelAsync(request.Id, request.Version, currentUser.UserId ?? Guid.Empty, ct);
        return Response.Success(true);
    }
}
