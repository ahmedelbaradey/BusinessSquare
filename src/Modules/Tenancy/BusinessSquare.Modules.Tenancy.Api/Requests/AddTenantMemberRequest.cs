using BusinessSquare.Modules.Tenancy.Domain;

namespace BusinessSquare.Modules.Tenancy.Api.Requests;

public sealed record AddTenantMemberRequest(string Email, TenantMemberRole Role);
