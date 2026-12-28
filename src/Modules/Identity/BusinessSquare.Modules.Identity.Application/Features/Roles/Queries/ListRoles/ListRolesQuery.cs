using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Identity.Application.Features.Roles.Dtos;

namespace BusinessSquare.Modules.Identity.Application.Features.Roles.Queries.ListRoles;

public sealed record ListRolesQuery : IQuery<BaseResponse<IReadOnlyList<RoleDto>>>;
