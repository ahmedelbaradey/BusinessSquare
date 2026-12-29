using BusinessSquare.BuildingBlocks.Application;

namespace BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.PlanMyViewing;

public sealed record PlanMyViewingCommand(Guid LeadId, DateTimeOffset StartsAt) : ICommand<BaseResponse<Guid>>;
