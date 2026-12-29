using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Leasing.Domain;

namespace BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.RecordViewingOutcome;

public sealed record RecordViewingOutcomeCommand(Guid Id, ViewingOutcome Outcome, uint Version) : ICommand<BaseResponse<bool>>;
