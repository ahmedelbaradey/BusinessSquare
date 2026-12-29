using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Leasing.Application.Abstractions;

namespace BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.RecordViewingOutcome;

internal sealed class RecordViewingOutcomeCommandHandler(IViewingCloser closer) : ICommandHandler<RecordViewingOutcomeCommand, BaseResponse<bool>>
{
    public async Task<BaseResponse<bool>> Handle(RecordViewingOutcomeCommand request, CancellationToken ct)
    {
        await closer.RecordOutcomeAsync(request.Id, request.Outcome, request.Version, null, ct);
        return Response.Success(true);
    }
}
