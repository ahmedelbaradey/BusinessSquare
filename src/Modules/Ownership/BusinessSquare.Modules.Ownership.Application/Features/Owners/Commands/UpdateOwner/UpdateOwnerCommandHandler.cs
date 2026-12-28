using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Ownership.Application.Abstractions;

namespace BusinessSquare.Modules.Ownership.Application.Features.Owners.Commands.UpdateOwner;

internal sealed class UpdateOwnerCommandHandler(IOwnerWriter owners) : ICommandHandler<UpdateOwnerCommand, BaseResponse<bool>>
{
    public async Task<BaseResponse<bool>> Handle(UpdateOwnerCommand request, CancellationToken ct)
    {
        await owners.UpdateAsync(request, ct);
        return Response.Success(true);
    }
}
