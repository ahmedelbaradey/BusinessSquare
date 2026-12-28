namespace BusinessSquare.BuildingBlocks.Application;

/// <summary>The authenticated caller, read from the validated access token.</summary>
public interface ICurrentUserService
{
    Guid? UserId { get; }
    Guid? SessionId { get; }
    bool IsInRole(string role);
}
