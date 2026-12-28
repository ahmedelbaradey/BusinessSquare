using BusinessSquare.Modules.Ownership.Application.Features.Agreements.Commands.ChangeAgreementStatus;
using BusinessSquare.Modules.Ownership.Application.Features.Agreements.Commands.DraftAgreement;

namespace BusinessSquare.Modules.Ownership.Application.Abstractions;

public interface IAgreementWriter
{
    Task<Guid> DraftAsync(DraftAgreementCommand command, CancellationToken ct);
    Task ChangeStatusAsync(ChangeAgreementStatusCommand command, CancellationToken ct);
}
