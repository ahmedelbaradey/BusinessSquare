using BusinessSquare.BuildingBlocks.Application;

namespace BusinessSquare.Modules.Leasing.Application.Features.Leads.Commands.ChooseLeadContact;

public sealed record ChooseLeadContactCommand(Guid LeadId, string ContactId) : ICommand<BaseResponse<bool>>;
