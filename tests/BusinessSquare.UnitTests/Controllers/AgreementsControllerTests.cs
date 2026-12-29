using BusinessSquare.Modules.Ownership.Api.Controllers;
using BusinessSquare.Modules.Ownership.Api.Requests;
using BusinessSquare.Modules.Ownership.Application.Features.Agreements.Commands.ChangeAgreementStatus;
using BusinessSquare.Modules.Ownership.Application.Features.Agreements.Commands.DraftAgreement;
using BusinessSquare.Modules.Ownership.Application.Features.Agreements.Queries.ListAgreementPlaces;
using BusinessSquare.Modules.Ownership.Application.Features.Agreements.Queries.ListAgreements;
using BusinessSquare.Modules.Ownership.Application.Features.Agreements.Queries.SearchAgreements;
using BusinessSquare.Modules.Ownership.Domain;
using BusinessSquare.Shared.Contracts;
using Xunit;

namespace BusinessSquare.UnitTests.Controllers;

public class AgreementsControllerTests : ControllerTests<AgreementsController>
{
    [Fact]
    public Task ListAgreements() => Sends(new ListAgreementsQuery(Id), Permissions.Agreements.View, x => x.ListAgreements(Id));

    [Fact]
    public Task SearchAgreements()
    {
        var query = new SearchAgreementsQuery(2, 10, "AG", AgreementType.Fill, AgreementStatus.Active);
        return Sends(query, Permissions.Agreements.View, x => x.SearchAgreements(query));
    }

    [Fact]
    public Task ListAgreementPlaces() => Sends(new ListAgreementPlacesQuery(Id), Permissions.Agreements.Manage, x => x.ListAgreementPlaces(Id));

    [Fact]
    public Task DraftAgreement() => Sends(
        new DraftAgreementCommand(Id, OtherId, AgreementType.Lease, AgreementCoverage.Building, ChildId, "AG-1", Samples.Day, null), Permissions.Agreements.Manage,
        x => x.DraftAgreement(Id, new DraftAgreementRequest(OtherId, AgreementType.Lease, AgreementCoverage.Building, ChildId, "AG-1", Samples.Day, null)));

    [Fact]
    public Task ChangeAgreementStatus() => Sends(
        new ChangeAgreementStatusCommand(Id, ChildId, AgreementStatus.Active, Version), Permissions.Agreements.Approve,
        x => x.ChangeAgreementStatus(Id, ChildId, new ChangeAgreementStatusRequest(AgreementStatus.Active, Version)));
}
