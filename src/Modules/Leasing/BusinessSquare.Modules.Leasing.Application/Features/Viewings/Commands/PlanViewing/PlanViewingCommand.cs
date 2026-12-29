using BusinessSquare.BuildingBlocks.Application;

namespace BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.PlanViewing;

public sealed record PlanViewingCommand(Guid LeadId, DateTimeOffset StartsAt, Guid EmployeeId) : ICommand<BaseResponse<Guid>>;
