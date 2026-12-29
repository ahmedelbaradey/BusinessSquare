using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Dtos;

namespace BusinessSquare.Modules.Leasing.Application.Features.Viewings.Queries.ListMyLeadViewings;

public sealed record ListMyLeadViewingsQuery(Guid LeadId) : IQuery<BaseResponse<IReadOnlyList<ViewingDto>>>;
