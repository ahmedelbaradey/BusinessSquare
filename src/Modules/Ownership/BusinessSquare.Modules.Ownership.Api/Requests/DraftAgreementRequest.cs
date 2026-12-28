using BusinessSquare.Modules.Ownership.Domain;

namespace BusinessSquare.Modules.Ownership.Api.Requests;

public sealed record DraftAgreementRequest(Guid OwnerId, AgreementType Type, string ReferenceNumber, DateOnly StartDate, DateOnly? EndDate);
