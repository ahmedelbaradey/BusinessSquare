using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Leasing.Application.Abstractions;

namespace BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.RecordMyViewingOutcome;

internal sealed class RecordMyViewingOutcomeCommandHandler(IViewingCloser closer, ICurrentUserService currentUser) : ICommandHandler<RecordMyViewingOutcomeCommand, BaseResponse<bool>>
{
    public async Task<BaseResponse<bool>> Handle(RecordMyViewingOutcomeCommand request, CancellationToken ct)
    {
        await closer.RecordOutcomeAsync(request.Id, request.Outcome, request.Version, currentUser.UserId ?? Guid.Empty, ct);
        return Response.Success(true);
    }
}
