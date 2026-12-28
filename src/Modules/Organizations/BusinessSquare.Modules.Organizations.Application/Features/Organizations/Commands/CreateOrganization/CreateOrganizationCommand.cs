using BusinessSquare.BuildingBlocks.Application;

namespace BusinessSquare.Modules.Organizations.Application.Features.Organizations.Commands.CreateOrganization;

/// <summary>Creates a branch when a parent is given, otherwise an operating company (super admins only).</summary>
public sealed record CreateOrganizationCommand(
    string Code, string NameAr, string NameEn, Guid? ParentOrganizationId, string? CommercialRegistrationNumber, string? TaxNumber)
    : ICommand<BaseResponse<Guid>>;
