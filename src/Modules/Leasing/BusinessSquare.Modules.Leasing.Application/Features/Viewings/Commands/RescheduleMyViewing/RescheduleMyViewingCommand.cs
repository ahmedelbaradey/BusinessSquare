using BusinessSquare.BuildingBlocks.Application;

namespace BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.RescheduleMyViewing;

public sealed record RescheduleMyViewingCommand(Guid Id, DateTimeOffset StartsAt, uint Version) : ICommand<BaseResponse<bool>>;
