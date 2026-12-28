namespace BusinessSquare.Modules.Identity.Application.Abstractions;

public interface ISessionValidator
{
    /// <summary>True when the session is live and its user is still allowed to sign in.</summary>
    Task<bool> IsActiveAsync(Guid sessionId, CancellationToken ct);
}
