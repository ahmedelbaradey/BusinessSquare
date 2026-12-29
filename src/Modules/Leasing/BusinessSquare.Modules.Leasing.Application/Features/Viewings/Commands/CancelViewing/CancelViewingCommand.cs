using BusinessSquare.BuildingBlocks.Application;

namespace BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.CancelViewing;

public sealed record CancelViewingCommand(Guid Id, uint Version) : ICommand<BaseResponse<bool>>;
