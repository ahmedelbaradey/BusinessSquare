using BusinessSquare.Modules.Ownership.Application.Features.Agreements.Dtos;

namespace BusinessSquare.Modules.Ownership.Application.Abstractions;

public interface IAgreementPlaceReader
{
    /// <summary>The buildings, floors and units of a property.</summary>
    Task<IReadOnlyList<AgreementPlaceDto>> ListAsync(Guid propertyId, CancellationToken ct);
}
