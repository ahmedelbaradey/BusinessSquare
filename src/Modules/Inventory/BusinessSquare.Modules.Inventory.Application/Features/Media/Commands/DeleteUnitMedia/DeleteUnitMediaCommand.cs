using BusinessSquare.BuildingBlocks.Application;

namespace BusinessSquare.Modules.Inventory.Application.Features.Media.Commands.DeleteUnitMedia;

public sealed record DeleteUnitMediaCommand(Guid UnitId, Guid MediaId) : ICommand<BaseResponse<bool>>;
