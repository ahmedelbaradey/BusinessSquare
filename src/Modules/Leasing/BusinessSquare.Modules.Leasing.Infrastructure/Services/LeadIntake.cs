using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Modules.Leasing.Application.Abstractions;
using BusinessSquare.Modules.Leasing.Application.Features.ViewingRequests.Commands.RequestViewing;
using BusinessSquare.Modules.Leasing.Domain;
using BusinessSquare.Modules.Leasing.Infrastructure.Persistence.Repositories;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Leasing.Infrastructure.Services;

internal sealed class LeadIntake(LeadRepository leads, LeadDeliveryRepository deliveries, IPublishedUnitDirectory units, TimeProvider clock) : ILeadIntake
{
    public async Task<string> SaveAsync(RequestViewingCommand command, CancellationToken ct)
    {
        if (await leads.FindReferenceAsync(command.SubmissionId, ct) is { } earlier) return earlier;

        // The unit may have been taken while the form was open.
        var unit = await units.FindAsync(command.UnitId, ct) ?? throw new BusinessRuleException(UnitErrorCodes.NoLongerAvailable);
        if (!PhoneNumber.TryNormalize(command.Phone, out var phone)) throw new BusinessRuleException(ValidationErrorCodes.PhoneNumber);
        var lead = Lead.Create(command.SubmissionId, LeadReference.New(),
            new RequestedUnit(unit.Id, unit.Code, unit.PropertyId, unit.OperatorOrganizationId),
            new Visitor(command.Name.Trim(), phone, Given(command.Email), Given(command.Company)),
            new ViewingWishes(command.ContactBy, command.TeamSize, command.MoveInDate, Given(command.Notes)),
            new LeadOrigin(command.Language, Given(command.Page), Given(command.UtmSource), Given(command.UtmMedium), Given(command.UtmCampaign)));
        leads.Add(lead);
        deliveries.Add(new LeadDelivery(lead.Id, clock.GetUtcNow()));
        return lead.Reference;
    }

    private static string? Given(string? text) => string.IsNullOrWhiteSpace(text) ? null : text.Trim();
}
