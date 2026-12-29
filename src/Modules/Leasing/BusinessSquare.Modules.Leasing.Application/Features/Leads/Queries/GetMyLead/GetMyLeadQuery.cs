using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Dtos;

namespace BusinessSquare.Modules.Leasing.Application.Features.Leads.Queries.GetMyLead;

/// <summary>A colleague's request answers like one that does not exist (R65).</summary>
public sealed record GetMyLeadQuery(Guid Id) : IQuery<BaseResponse<LeadDto>>;
