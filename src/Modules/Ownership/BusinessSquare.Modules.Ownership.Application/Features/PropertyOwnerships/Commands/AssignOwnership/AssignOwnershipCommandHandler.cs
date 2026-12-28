using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Ownership.Application.Abstractions;

namespace BusinessSquare.Modules.Ownership.Application.Features.PropertyOwnerships.Commands.AssignOwnership;

internal sealed class AssignOwnershipCommandHandler(IPropertyOwnershipWriter ownerships) : ICommandHandler<AssignOwnershipCommand, BaseResponse<Guid>>
{
    public async Task<BaseResponse<Guid>> Handle(AssignOwnershipCommand request, CancellationToken ct) =>
        Response.Created(await ownerships.AssignAsync(request, ct));
}
