using BusinessSquare.BuildingBlocks.Application;

namespace BusinessSquare.Modules.Leasing.Application.Features.Leads.Commands.SendLeadNow;

public sealed record SendLeadNowCommand(Guid LeadId) : ICommand<BaseResponse<bool>>;
