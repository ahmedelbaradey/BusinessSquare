using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Dtos;

namespace BusinessSquare.Modules.Leasing.Application.Features.Leads.Queries.GetLead;

public sealed record GetLeadQuery(Guid Id) : IQuery<BaseResponse<LeadDto>>;
