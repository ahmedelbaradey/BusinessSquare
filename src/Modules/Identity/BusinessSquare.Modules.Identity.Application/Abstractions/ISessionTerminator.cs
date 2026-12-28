using BusinessSquare.Modules.Identity.Domain;

namespace BusinessSquare.Modules.Identity.Application.Abstractions;

public interface ISessionTerminator
{
    Task TerminateAsync(Guid sessionId, SessionTerminationReason reason, CancellationToken ct);
    Task TerminateAllAsync(Guid userId, SessionTerminationReason reason, Guid? exceptSessionId, CancellationToken ct);
}
