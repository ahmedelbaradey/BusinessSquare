namespace BusinessSquare.Shared.Contracts;

public static class SystemRoles
{
    public const string SuperAdmin = "SuperAdmin";
    public const string Management = "Management";
    public const string BranchManager = "BranchManager";
    public const string LeasingManager = "LeasingManager";
    public const string Sales = "Sales";
    public const string OperationsManager = "OperationsManager";
    public const string Finance = "Finance";
    public const string CustomerService = "CustomerService";
    public const string Owner = "Owner";
    public const string TenantAdministrator = "TenantAdministrator";
    public const string TenantEmployee = "TenantEmployee";

    /// <summary>Super admins work everywhere, and portal users do not work for us. Every other role is held in a company or branch.</summary>
    public static readonly IReadOnlyList<string> WithoutOrganization = [SuperAdmin, Owner, TenantAdministrator, TenantEmployee];
}
