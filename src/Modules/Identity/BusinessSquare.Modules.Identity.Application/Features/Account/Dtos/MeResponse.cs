using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Identity.Application.Features.Account.Dtos;

public sealed record MeResponse(
    Guid Id, string FullName, string Email, string PreferredLanguage, bool IsSuperAdmin,
    IReadOnlyList<string> Roles, IReadOnlyList<string> Permissions, IReadOnlyList<Guid> OrganizationIds);
