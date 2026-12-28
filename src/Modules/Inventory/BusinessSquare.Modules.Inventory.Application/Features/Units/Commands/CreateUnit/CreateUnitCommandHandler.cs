using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Inventory.Application.Abstractions;

namespace BusinessSquare.Modules.Inventory.Application.Features.Units.Commands.CreateUnit;

internal sealed class CreateUnitCommandHandler(IUnitWriter units) : ICommandHandler<CreateUnitCommand, BaseResponse<Guid>>
{
    public async Task<BaseResponse<Guid>> Handle(CreateUnitCommand request, CancellationToken ct) =>
        Response.Created(await units.CreateAsync(request, ct));
}
