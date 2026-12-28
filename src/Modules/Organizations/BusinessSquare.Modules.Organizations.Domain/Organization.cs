using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;

namespace BusinessSquare.Modules.Organizations.Domain;

/// <summary>
/// The party that operates properties and employs staff users. It is the isolation boundary for staff data.
/// Not an owner (who holds title) and not a tenant (who occupies units).
/// </summary>
public sealed class Organization : AuditedEntity
{
    private Organization() { }

    public string Code { get; private set; } = "";
    public string NameAr { get; private set; } = "";
    public string NameEn { get; private set; } = "";
    public OrganizationType Type { get; private set; }
    public Guid? ParentOrganizationId { get; private set; }
    public string? CommercialRegistrationNumber { get; private set; }
    public string? TaxNumber { get; private set; }
    public bool IsActive { get; private set; } = true;

    public static Organization CreateCompany(string code, string nameAr, string nameEn, string? registration, string? taxNumber) => new()
    {
        Code = code, NameAr = nameAr, NameEn = nameEn, Type = OrganizationType.OperatingCompany,
        CommercialRegistrationNumber = registration, TaxNumber = taxNumber
    };

    public static Organization CreateBranch(Organization parent, string code, string nameAr, string nameEn)
    {
        if (parent.Type != OrganizationType.OperatingCompany)
            throw new BusinessRuleException(OrganizationErrorCodes.BranchParentMustBeCompany);
        return new() { Code = code, NameAr = nameAr, NameEn = nameEn, Type = OrganizationType.Branch, ParentOrganizationId = parent.Id };
    }

    public void Update(string nameAr, string nameEn, string? registration, string? taxNumber, bool isActive)
    {
        NameAr = nameAr;
        NameEn = nameEn;
        CommercialRegistrationNumber = registration;
        TaxNumber = taxNumber;
        IsActive = isActive;
    }
}
