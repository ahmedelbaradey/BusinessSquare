namespace BusinessSquare.BuildingBlocks.Domain.ErrorCodes;

/// <summary>Expected failures about: tenant. Each code is also the key of its message in SharedResources.</summary>
public static class TenantErrorCodes
{
    public const string NotFound = "tenant.not_found";
    public const string AlreadyMember = "tenant.already_member";
    public const string MemberNotFound = "tenant.member_not_found";
}
