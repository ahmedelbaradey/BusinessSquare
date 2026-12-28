using BusinessSquare.Modules.Identity.Application.Features.Sessions.Dtos;

namespace BusinessSquare.Modules.Identity.Application.Abstractions;

public interface ISessionReader
{
    Task<IReadOnlyList<SessionDto>> ListActiveAsync(Guid userId, CancellationToken ct);
}
