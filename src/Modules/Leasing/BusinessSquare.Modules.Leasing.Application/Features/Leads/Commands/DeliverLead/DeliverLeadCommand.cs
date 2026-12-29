using BusinessSquare.BuildingBlocks.Application;

namespace BusinessSquare.Modules.Leasing.Application.Features.Leads.Commands.DeliverLead;

/// <summary>Sent by the background job, never by a person.</summary>
public sealed record DeliverLeadCommand(Guid LeadId) : ICommand<BaseResponse<bool>>;
