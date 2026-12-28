using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;

namespace BusinessSquare.Modules.Tenancy.Domain;

/// <summary>
/// A customer company that rents space. Its members only ever see their own tenant's data.
/// It is served by an operating organization, whose staff manage it.
/// </summary>
public sealed class Tenant : AuditedEntity
{
    private readonly List<TenantMembership> _memberships = [];
    private Tenant() { }

    public Guid ServicingOrganizationId { get; private init; }
    public string NameAr { get; private set; } = "";
    public string NameEn { get; private set; } = "";
    public string? CommercialRegistrationNumber { get; private set; }
    public string? TaxNumber { get; private set; }
    public string? ContactEmail { get; private set; }
    public string? ContactPhone { get; private set; }
    public TenantStatus Status { get; private set; }
    public IReadOnlyCollection<TenantMembership> Memberships => _memberships;

    public static Tenant Create(Guid servicingOrganizationId, string nameAr, string nameEn, string? registration, string? taxNumber, string? email, string? phone)
    {
        var tenant = new Tenant { ServicingOrganizationId = servicingOrganizationId };
        tenant.Update(nameAr, nameEn, registration, taxNumber, email, phone, TenantStatus.Active);
        return tenant;
    }

    public void Update(string nameAr, string nameEn, string? registration, string? taxNumber, string? email, string? phone, TenantStatus status)
    {
        NameAr = nameAr;
        NameEn = nameEn;
        CommercialRegistrationNumber = registration;
        TaxNumber = taxNumber;
        ContactEmail = email;
        ContactPhone = phone;
        Status = status;
    }

    public TenantMembership AddMember(Guid userId, TenantMemberRole role)
    {
        if (_memberships.Any(x => x.UserId == userId))
            throw new ConflictException(TenantErrorCodes.AlreadyMember);
        var membership = new TenantMembership(Id, userId, role);
        _memberships.Add(membership);
        return membership;
    }

    public void RemoveMember(Guid userId) =>
        _memberships.Remove(_memberships.SingleOrDefault(x => x.UserId == userId) ?? throw new NotFoundException(TenantErrorCodes.MemberNotFound));
}
