using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Common;

namespace BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Commands.CreateTenant;

public sealed record CreateTenantCommand(
    Guid ServicingOrganizationId, string NameAr, string NameEn, string? CommercialRegistrationNumber, string? TaxNumber,
    string? ContactEmail, string? ContactPhone) : ITenantFields, ICommand<BaseResponse<Guid>>;
