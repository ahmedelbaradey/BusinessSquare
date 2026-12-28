using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Common;
using BusinessSquare.Modules.Tenancy.Domain;

namespace BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Commands.UpdateTenant;

public sealed record UpdateTenantCommand(
    Guid Id, string NameAr, string NameEn, string? CommercialRegistrationNumber, string? TaxNumber,
    string? ContactEmail, string? ContactPhone, TenantStatus Status, uint Version) : ITenantFields, ICommand<BaseResponse<bool>>;
