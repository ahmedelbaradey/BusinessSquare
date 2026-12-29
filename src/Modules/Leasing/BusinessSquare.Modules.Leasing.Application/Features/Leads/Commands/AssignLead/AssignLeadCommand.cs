using BusinessSquare.BuildingBlocks.Application;

namespace BusinessSquare.Modules.Leasing.Application.Features.Leads.Commands.AssignLead;

public sealed record AssignLeadCommand(Guid LeadId, Guid EmployeeId, uint Version) : ICommand<BaseResponse<bool>>;
