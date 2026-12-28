using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Identity.Application.Features.Users.Dtos;

public sealed record UserOrganizationDto(Guid Id, LocalizedName? Name);
