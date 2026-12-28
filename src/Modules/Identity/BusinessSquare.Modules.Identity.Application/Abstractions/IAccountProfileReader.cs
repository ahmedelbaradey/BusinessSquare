using BusinessSquare.Modules.Identity.Application.Features.Account.Dtos;

namespace BusinessSquare.Modules.Identity.Application.Abstractions;

public interface IAccountProfileReader
{
    Task<MeResponse> GetAsync(Guid userId, CancellationToken ct);
}
