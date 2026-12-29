using BusinessSquare.Modules.Ownership.Application.Abstractions;
using BusinessSquare.Modules.Ownership.Application.Features.Agreements.Commands.ChangeAgreementStatus;
using BusinessSquare.Modules.Ownership.Application.Features.Agreements.Commands.DraftAgreement;
using BusinessSquare.Modules.Ownership.Application.Features.Agreements.Dtos;
using BusinessSquare.Modules.Ownership.Application.Features.Agreements.Queries.ListAgreementPlaces;
using BusinessSquare.Modules.Ownership.Application.Features.Agreements.Queries.ListAgreements;
using BusinessSquare.Modules.Ownership.Application.Features.Agreements.Queries.SearchAgreements;
using BusinessSquare.Modules.Ownership.Application.Features.Owners.Commands.CreateOwner;
using BusinessSquare.Modules.Ownership.Application.Features.Owners.Commands.UpdateOwner;
using BusinessSquare.Modules.Ownership.Application.Features.Owners.Dtos;
using BusinessSquare.Modules.Ownership.Application.Features.Owners.Queries.GetOwner;
using BusinessSquare.Modules.Ownership.Application.Features.Owners.Queries.ListOwners;
using BusinessSquare.Modules.Ownership.Application.Features.PropertyOwnerships.Commands.AssignOwnership;
using BusinessSquare.Modules.Ownership.Application.Features.PropertyOwnerships.Commands.EndOwnership;
using BusinessSquare.Modules.Ownership.Application.Features.PropertyOwnerships.Dtos;
using BusinessSquare.Modules.Ownership.Application.Features.PropertyOwnerships.Queries.ListPropertyOwnerships;
using BusinessSquare.Modules.Ownership.Domain;
using BusinessSquare.Shared.Contracts;
using NSubstitute;
using Xunit;

namespace BusinessSquare.UnitTests.Handlers;

public class OwnershipHandlerTests
{
    private static readonly Guid Id = Guid.NewGuid(), OtherId = Guid.NewGuid();
    private static readonly CancellationToken Ct = CancellationToken.None;

    private static readonly OwnerDto Owner = new(Id, OwnerType.Company, "شركة", "Company", null, null, null, OtherId, 1);
    private static readonly LocalizedName OwnerName = new("شركة", "Company");
    private readonly IOwnerReader _owners = Substitute.For<IOwnerReader>();
    private readonly IOwnerWriter _ownerWriter = Substitute.For<IOwnerWriter>();
    private readonly IPropertyOwnershipWriter _ownerships = Substitute.For<IPropertyOwnershipWriter>();
    private readonly IAgreementWriter _agreements = Substitute.For<IAgreementWriter>();

    [Fact]
    public async Task ListOwnersQueryHandler_returns_the_page()
    {
        var (query, page) = (new ListOwnersQuery(), Samples.Page(Owner));
        _owners.ListAsync(query, Ct).Returns(page);
        Assert.Same(page, (await new ListOwnersQueryHandler(_owners).Handle(query, Ct)).Data);
    }

    [Fact]
    public async Task GetOwnerQueryHandler_returns_the_owner()
    {
        _owners.GetAsync(Id, Ct).Returns(Owner);
        Assert.Same(Owner, (await new GetOwnerQueryHandler(_owners).Handle(new GetOwnerQuery(Id), Ct)).Data);
    }

    [Fact]
    public async Task CreateOwnerCommandHandler_answers_with_the_new_id()
    {
        var command = new CreateOwnerCommand(OtherId, Samples.Owner);
        _ownerWriter.CreateAsync(command, Ct).Returns(Id);
        Answer.IsCreated(Id, await new CreateOwnerCommandHandler(_ownerWriter).Handle(command, Ct));
    }

    [Fact]
    public async Task UpdateOwnerCommandHandler_saves_the_changes()
    {
        var command = new UpdateOwnerCommand(Id, Samples.Owner, 1);
        Answer.IsDone(await new UpdateOwnerCommandHandler(_ownerWriter).Handle(command, Ct));
        await _ownerWriter.Received(1).UpdateAsync(command, Ct);
    }

    [Fact]
    public async Task ListPropertyOwnershipsQueryHandler_lists_one_property()
    {
        var reader = Substitute.For<IPropertyOwnershipReader>();
        PropertyOwnershipDto[] ownerships = [new(Id, OtherId, OwnerName, 60, Samples.Day, null, 1)];
        reader.ListAsync(Id, Ct).Returns(ownerships);
        Assert.Same(ownerships, (await new ListPropertyOwnershipsQueryHandler(reader).Handle(new ListPropertyOwnershipsQuery(Id), Ct)).Data);
    }

    [Fact]
    public async Task AssignOwnershipCommandHandler_answers_with_the_new_id()
    {
        var command = new AssignOwnershipCommand(OtherId, OtherId, 60, Samples.Day, null);
        _ownerships.AssignAsync(command, Ct).Returns(Id);
        Answer.IsCreated(Id, await new AssignOwnershipCommandHandler(_ownerships).Handle(command, Ct));
    }

    [Fact]
    public async Task EndOwnershipCommandHandler_ends_the_ownership()
    {
        var command = new EndOwnershipCommand(OtherId, Id, Samples.Day, 1);
        Answer.IsDone(await new EndOwnershipCommandHandler(_ownerships).Handle(command, Ct));
        await _ownerships.Received(1).EndAsync(command, Ct);
    }

    private static readonly OwnershipAgreementDto Agreement = new(
        Id, OtherId, null, OtherId, OwnerName, AgreementType.Lease, AgreementCoverage.Property, OtherId, null, "AG-1", Samples.Day, null, AgreementStatus.Draft, 1);

    [Fact]
    public async Task SearchAgreementsQueryHandler_returns_the_page()
    {
        var reader = Substitute.For<IAgreementReader>();
        var (query, page) = (new SearchAgreementsQuery(), Samples.Page(Agreement));
        reader.SearchAsync(query, Ct).Returns(page);
        Assert.Same(page, (await new SearchAgreementsQueryHandler(reader).Handle(query, Ct)).Data);
    }

    [Fact]
    public async Task ListAgreementPlacesQueryHandler_lists_the_parts_of_a_property()
    {
        var reader = Substitute.For<IAgreementPlaceReader>();
        AgreementPlaceDto[] places = [new(Id, AgreementCoverage.Floor, OwnerName, 3, null)];
        reader.ListAsync(OtherId, Ct).Returns(places);
        Assert.Same(places, (await new ListAgreementPlacesQueryHandler(reader).Handle(new ListAgreementPlacesQuery(OtherId), Ct)).Data);
    }

    [Fact]
    public async Task ListAgreementsQueryHandler_lists_one_property()
    {
        var reader = Substitute.For<IAgreementReader>();
        OwnershipAgreementDto[] agreements = [Agreement];
        reader.ListAsync(Id, Ct).Returns(agreements);
        Assert.Same(agreements, (await new ListAgreementsQueryHandler(reader).Handle(new ListAgreementsQuery(Id), Ct)).Data);
    }

    [Fact]
    public async Task DraftAgreementCommandHandler_answers_with_the_new_id()
    {
        var command = new DraftAgreementCommand(OtherId, OtherId, AgreementType.Lease, AgreementCoverage.Property, null, "AG-1", Samples.Day, null);
        _agreements.DraftAsync(command, Ct).Returns(Id);
        Answer.IsCreated(Id, await new DraftAgreementCommandHandler(_agreements).Handle(command, Ct));
    }

    [Fact]
    public async Task ChangeAgreementStatusCommandHandler_changes_the_status()
    {
        var command = new ChangeAgreementStatusCommand(OtherId, Id, AgreementStatus.Active, 1);
        Answer.IsDone(await new ChangeAgreementStatusCommandHandler(_agreements).Handle(command, Ct));
        await _agreements.Received(1).ChangeStatusAsync(command, Ct);
    }
}
