using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Ownership.Application.Abstractions;

namespace BusinessSquare.Modules.Ownership.Application.Features.Owners.Commands.CreateOwner;

internal sealed class CreateOwnerCommandHandler(IOwnerWriter owners) : ICommandHandler<CreateOwnerCommand, BaseResponse<Guid>>
{
    public async Task<BaseResponse<Guid>> Handle(CreateOwnerCommand request, CancellationToken ct) =>
        Response.Created(await owners.CreateAsync(request, ct));
}
