namespace BusinessSquare.BuildingBlocks.Domain.ErrorCodes;

/// <summary>Expected failures about: organization. Each code is also the key of its message in SharedResources.</summary>
public static class OrganizationErrorCodes
{
    public const string NotFound = "organization.not_found";
    public const string BranchParentMustBeCompany = "organization.branch_parent_must_be_company";
    public const string OnlySuperAdminCreatesCompanies = "organization.only_super_admin_creates_companies";
}
