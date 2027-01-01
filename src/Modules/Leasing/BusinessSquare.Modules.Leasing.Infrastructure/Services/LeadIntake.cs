using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Modules.Leasing.Application.Abstractions;
using BusinessSquare.Modules.Leasing.Application.Features.ViewingRequests.Commands.RequestViewing;
using BusinessSquare.Modules.Leasing.Domain;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Leasing.Infrastructure.Services;

internal sealed class LeadIntake(LeadRegistrar registrar, IPublishedUnitDirectory units) : ILeadIntake
{
    public Task<string> SaveAsync(RequestViewingCommand command, CancellationToken ct) => registrar.SaveOnceAsync(command.SubmissionId, async reference =>
    {
        // The unit may have been taken while the form was open.
        var unit = await units.FindAsync(command.UnitId, ct) ?? throw new BusinessRuleException(UnitErrorCodes.NoLongerAvailable);
        return Lead.ForUnit(command.SubmissionId, reference, new RequestedUnit(unit.Id, unit.Code, unit.PropertyId, unit.OperatorOrganizationId),
            command.ToVisitor(command.Email),
            new ViewingWishes(command.ContactBy, command.TeamSize, command.MoveInDate, VisitorFormReader.Given(command.Notes)),
            command.ToOrigin());
    }, ct);
}
