using BusinessSquare.Modules.Ownership.Application.Features.PropertyOwnerships.Commands.AssignOwnership;
using BusinessSquare.Modules.Ownership.Application.Features.PropertyOwnerships.Commands.EndOwnership;

namespace BusinessSquare.Modules.Ownership.Application.Abstractions;

public interface IPropertyOwnershipWriter
{
    Task<Guid> AssignAsync(AssignOwnershipCommand command, CancellationToken ct);
    Task EndAsync(EndOwnershipCommand command, CancellationToken ct);
}
