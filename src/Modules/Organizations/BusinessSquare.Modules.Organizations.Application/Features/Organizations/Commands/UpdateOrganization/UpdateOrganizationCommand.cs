using BusinessSquare.BuildingBlocks.Application;

namespace BusinessSquare.Modules.Organizations.Application.Features.Organizations.Commands.UpdateOrganization;

public sealed record UpdateOrganizationCommand(
    Guid Id, string NameAr, string NameEn, string? CommercialRegistrationNumber, string? TaxNumber, bool IsActive, uint Version)
    : ICommand<BaseResponse<bool>>;
