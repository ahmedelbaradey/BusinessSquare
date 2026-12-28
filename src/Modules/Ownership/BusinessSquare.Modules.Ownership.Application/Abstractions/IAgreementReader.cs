using BusinessSquare.Modules.Ownership.Application.Features.Agreements.Dtos;

namespace BusinessSquare.Modules.Ownership.Application.Abstractions;

public interface IAgreementReader
{
    Task<IReadOnlyList<OwnershipAgreementDto>> ListAsync(Guid propertyId, CancellationToken ct);
}
