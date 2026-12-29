using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Dtos;
using BusinessSquare.Modules.Leasing.Domain;

namespace BusinessSquare.Modules.Leasing.Application.Features.Leads.Queries.ListLeads;

public sealed record ListLeadsQuery(
    int Page = 1, int PageSize = 20, string? Search = null, bool? Assigned = null, DeliveryStatus? Delivery = null, Guid? EmployeeId = null)
    : IPagedQuery, IQuery<BaseResponse<PaginatedResult<LeadListItemDto>>>;
