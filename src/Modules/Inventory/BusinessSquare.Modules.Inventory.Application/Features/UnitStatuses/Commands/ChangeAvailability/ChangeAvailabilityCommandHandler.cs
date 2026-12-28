using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Inventory.Application.Abstractions;

namespace BusinessSquare.Modules.Inventory.Application.Features.UnitStatuses.Commands.ChangeAvailability;

internal sealed class ChangeAvailabilityCommandHandler(IUnitStatusChanger statuses) : ICommandHandler<ChangeAvailabilityCommand, BaseResponse<bool>>
{
    public async Task<BaseResponse<bool>> Handle(ChangeAvailabilityCommand request, CancellationToken ct)
    {
        await statuses.ApplyAsync(request.Id, request.Version, unit => unit.ChangeAvailability(request.Status), ct);
        return Response.Success(true);
    }
}
