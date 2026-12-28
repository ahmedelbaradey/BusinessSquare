namespace BusinessSquare.Shared.Contracts;

public static class Policies
{
    /// <summary>User and role administration. Role-based on purpose: a permission could be granted to a role and used to escalate.</summary>
    public const string SuperAdminOnly = "SuperAdminOnly";
}
