using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Dtos;

namespace BusinessSquare.Modules.Leasing.Application.Features.Leads.Queries.ListLeadContacts;

public sealed record ListLeadContactsQuery(Guid LeadId) : IQuery<BaseResponse<IReadOnlyList<LeadContactDto>>>;
