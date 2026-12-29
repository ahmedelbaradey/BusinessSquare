using BusinessSquare.BuildingBlocks.Application;

namespace BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.CancelMyViewing;

public sealed record CancelMyViewingCommand(Guid Id, uint Version) : ICommand<BaseResponse<bool>>;
