using BusinessSquare.Modules.Leasing.Domain;

namespace BusinessSquare.Modules.Leasing.Api.Requests;

public sealed record RecordViewingOutcomeRequest(ViewingOutcome Outcome, uint Version);
