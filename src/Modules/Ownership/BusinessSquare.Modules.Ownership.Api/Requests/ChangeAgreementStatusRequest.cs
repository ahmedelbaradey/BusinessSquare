using BusinessSquare.Modules.Ownership.Domain;

namespace BusinessSquare.Modules.Ownership.Api.Requests;

public sealed record ChangeAgreementStatusRequest(AgreementStatus Status, uint Version);
