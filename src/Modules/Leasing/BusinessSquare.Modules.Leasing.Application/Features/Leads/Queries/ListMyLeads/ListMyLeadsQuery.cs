using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Dtos;

namespace BusinessSquare.Modules.Leasing.Application.Features.Leads.Queries.ListMyLeads;

/// <summary>The requests assigned to whoever asks (R65).</summary>
public sealed record ListMyLeadsQuery(int Page = 1, int PageSize = 20, string? Search = null) : IPagedQuery, IQuery<BaseResponse<PaginatedResult<LeadListItemDto>>>;
