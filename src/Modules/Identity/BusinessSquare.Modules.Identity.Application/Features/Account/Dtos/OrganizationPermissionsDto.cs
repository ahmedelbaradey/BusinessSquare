namespace BusinessSquare.Modules.Identity.Application.Features.Account.Dtos;

/// <summary>What the signed-in user may do in one company or branch.</summary>
public sealed record OrganizationPermissionsDto(Guid OrganizationId, IReadOnlyList<string> Permissions);
