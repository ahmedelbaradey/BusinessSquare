using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Modules.Leasing.Application.Abstractions;
using BusinessSquare.Modules.Leasing.Domain;
using BusinessSquare.Modules.Leasing.Infrastructure.Persistence.Repositories;

namespace BusinessSquare.Modules.Leasing.Infrastructure.Services;

internal sealed class ViewingCloser(ViewingRepository viewings, LeadDeliveryRepository deliveries, TimeProvider clock) : IViewingCloser
{
    public Task CancelAsync(Guid id, uint version, Guid? employeeId, CancellationToken ct) => CloseAsync(id, version, employeeId, x => x.Cancel(), ct);

    public Task RecordOutcomeAsync(Guid id, ViewingOutcome outcome, uint version, Guid? employeeId, CancellationToken ct) =>
        CloseAsync(id, version, employeeId, x => x.RecordOutcome(outcome, clock.GetUtcNow()), ct);

    private async Task CloseAsync(Guid id, uint version, Guid? employeeId, Action<Viewing> close, CancellationToken ct)
    {
        var viewing = await viewings.FindLockedAsync(id, employeeId, ct) ?? throw new NotFoundException(ViewingErrorCodes.NotFound);
        viewings.ExpectVersion(viewing, version);
        close(viewing);
        (await deliveries.GetAsync(viewing.LeadId, ct)).ReportViewings(clock.GetUtcNow());
    }
}
