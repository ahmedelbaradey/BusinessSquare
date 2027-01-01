using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Modules.Leasing.Application.Abstractions;
using BusinessSquare.Modules.Leasing.Application.Features.SpaceRequests.Commands.RequestSpace;
using BusinessSquare.Modules.Leasing.Domain;
using BusinessSquare.Shared.Contracts;
using Microsoft.Extensions.Options;

namespace BusinessSquare.Modules.Leasing.Infrastructure.Services;

/// <summary>A request without a unit has no branch either, so it goes to the company itself.</summary>
internal sealed class SpaceRequestIntake(LeadRegistrar registrar, IOrganizationDirectory organizations, IOptions<SpaceRequestOptions> options) : ISpaceRequestIntake
{
    public Task<string> SaveAsync(RequestSpaceCommand command, CancellationToken ct) => registrar.SaveOnceAsync(command.SubmissionId, async reference =>
    {
        var company = await organizations.FindCompanyAsync(options.Value.CompanyCode, ct) ?? throw new BusinessRuleException(LeadErrorCodes.NoCompanyToTakeIt);
        return Lead.ForSpace(command.SubmissionId, reference, company, new SpaceWishes(VisitorFormReader.Given(command.City), command.AreaSqm, command.DeliveryLevel),
            command.ToVisitor(),
            new ViewingWishes(ContactMethod.PhoneCall, command.TeamSize, command.MoveInDate, null), // The website promises a call.
            command.ToOrigin());
    }, ct);
}
