using BusinessSquare.Modules.Ownership.Domain;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Ownership.Application.Features.Agreements.Dtos;

/// <summary>A part of a property an agreement can cover. A floor or unit also says which building it is in.</summary>
public sealed record AgreementPlaceDto(Guid Id, AgreementCoverage Coverage, LocalizedName Building, int? FloorNumber, string? UnitCode);
