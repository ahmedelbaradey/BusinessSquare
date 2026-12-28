using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Ownership.Application.Abstractions;

namespace BusinessSquare.Modules.Ownership.Application.Features.PropertyOwnerships.Commands.EndOwnership;

internal sealed class EndOwnershipCommandHandler(IPropertyOwnershipWriter ownerships) : ICommandHandler<EndOwnershipCommand, BaseResponse<bool>>
{
    public async Task<BaseResponse<bool>> Handle(EndOwnershipCommand request, CancellationToken ct)
    {
        await ownerships.EndAsync(request, ct);
        return Response.Success(true);
    }
}
