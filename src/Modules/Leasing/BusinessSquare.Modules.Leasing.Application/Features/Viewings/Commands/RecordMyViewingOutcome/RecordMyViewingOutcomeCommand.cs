using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Leasing.Domain;

namespace BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.RecordMyViewingOutcome;

public sealed record RecordMyViewingOutcomeCommand(Guid Id, ViewingOutcome Outcome, uint Version) : ICommand<BaseResponse<bool>>;
