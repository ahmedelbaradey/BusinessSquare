using BusinessSquare.BuildingBlocks.Application;

namespace BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.RescheduleViewing;

public sealed record RescheduleViewingCommand(Guid Id, DateTimeOffset StartsAt, Guid EmployeeId, uint Version) : ICommand<BaseResponse<bool>>;
