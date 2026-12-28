using BusinessSquare.Modules.Ownership.Application.Features.PropertyOwnerships.Dtos;

namespace BusinessSquare.Modules.Ownership.Application.Abstractions;

public interface IPropertyOwnershipReader
{
    Task<IReadOnlyList<PropertyOwnershipDto>> ListAsync(Guid propertyId, CancellationToken ct);
}
