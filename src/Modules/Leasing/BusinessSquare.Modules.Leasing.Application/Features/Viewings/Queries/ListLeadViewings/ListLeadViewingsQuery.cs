using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Dtos;

namespace BusinessSquare.Modules.Leasing.Application.Features.Viewings.Queries.ListLeadViewings;

public sealed record ListLeadViewingsQuery(Guid LeadId) : IQuery<BaseResponse<IReadOnlyList<ViewingDto>>>;
