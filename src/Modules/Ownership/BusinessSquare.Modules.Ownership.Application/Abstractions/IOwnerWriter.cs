using BusinessSquare.Modules.Ownership.Application.Features.Owners.Commands.CreateOwner;
using BusinessSquare.Modules.Ownership.Application.Features.Owners.Commands.UpdateOwner;

namespace BusinessSquare.Modules.Ownership.Application.Abstractions;

public interface IOwnerWriter
{
    Task<Guid> CreateAsync(CreateOwnerCommand command, CancellationToken ct);
    Task UpdateAsync(UpdateOwnerCommand command, CancellationToken ct);
}
