using BusinessSquare.BuildingBlocks.Application;

namespace BusinessSquare.Modules.Properties.Application.Features.Properties.Commands.DeleteProperty;

public sealed record DeletePropertyCommand(Guid Id) : ICommand<BaseResponse<bool>>;
