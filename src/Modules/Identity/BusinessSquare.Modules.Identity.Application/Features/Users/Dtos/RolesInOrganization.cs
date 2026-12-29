namespace BusinessSquare.Modules.Identity.Application.Features.Users.Dtos;

/// <summary>One or more roles to give somebody in a company or branch. In a company, they also cover its branches.</summary>
public sealed record RolesInOrganization(Guid OrganizationId, IReadOnlyList<string> Roles);
