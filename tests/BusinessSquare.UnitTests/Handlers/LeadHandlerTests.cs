using BusinessSquare.Modules.Leasing.Application.Abstractions;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Commands.AssignLead;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Commands.ChooseLeadContact;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Commands.DeliverLead;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Commands.SendLeadNow;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Dtos;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Queries.GetLead;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Queries.GetMyLead;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Queries.ListLeadContacts;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Queries.ListLeadEmployees;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Queries.ListLeads;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Queries.ListMyLeads;
using BusinessSquare.Modules.Leasing.Application.Features.SpaceRequests.Commands.RequestSpace;
using BusinessSquare.Modules.Leasing.Application.Features.ViewingRequests.Commands.RequestViewing;
using BusinessSquare.Modules.Leasing.Domain;
using NSubstitute;
using Xunit;

namespace BusinessSquare.UnitTests.Handlers;

public class LeadHandlerTests
{
    private static readonly Guid Id = Guid.NewGuid(), Employee = Guid.NewGuid();
    private static readonly CancellationToken Ct = CancellationToken.None;
    private static readonly LeadListItemDto Item = new(Id, "BS-1", "Sara", null, "A-1", Id, null, null, null, default, null, null, null, null, null, default, null, default);
    private static readonly LeadDto Details = new(Id, "BS-1", "Sara", "+201012345678", null, null, Id, "A-1", Id, null, null, null, null, default, null, null, null, default, "ar",
        null, null, null, null, null, null, null, null, default, null, null, default, 1);

    private readonly ILeadReader _reader = Substitute.For<ILeadReader>();
    private readonly ILeadNames _names = Substitute.For<ILeadNames>();
    private readonly ILeadAssigner _assigner = Substitute.For<ILeadAssigner>();
    private readonly ILeadContactChooser _contacts = Substitute.For<ILeadContactChooser>();
    private readonly ILeadDeliverer _deliverer = Substitute.For<ILeadDeliverer>();

    public LeadHandlerTests()
    {
        _names.AddToAsync(Arg.Any<IReadOnlyList<LeadListItemDto>>(), Ct).Returns(x => x.Arg<IReadOnlyList<LeadListItemDto>>().Select(l => l with { EmployeeName = "Named" }).ToList());
        _names.AddToAsync(Arg.Any<LeadDto>(), Ct).Returns(x => x.Arg<LeadDto>() with { EmployeeName = "Named" });
    }

    [Fact]
    public async Task RequestViewingCommandHandler_answers_with_the_reference()
    {
        var intake = Substitute.For<ILeadIntake>();
        intake.SaveAsync(Samples.ViewingRequest, Ct).Returns("BS-23456789");
        var answer = await new RequestViewingCommandHandler(intake).Handle(Samples.ViewingRequest, Ct);
        Assert.Equal((201, "BS-23456789"), (answer.StatusCode, answer.Data));
    }

    [Fact]
    public async Task RequestSpaceCommandHandler_answers_with_the_reference()
    {
        var intake = Substitute.For<ISpaceRequestIntake>();
        intake.SaveAsync(Samples.SpaceRequest, Ct).Returns("BS-98765432");
        var answer = await new RequestSpaceCommandHandler(intake).Handle(Samples.SpaceRequest, Ct);
        Assert.Equal((201, "BS-98765432"), (answer.StatusCode, answer.Data));
    }

    [Fact]
    public async Task ListLeadsQueryHandler_passes_the_filters_on_and_adds_the_names()
    {
        var query = new ListLeadsQuery(Assigned: true, Delivery: DeliveryStatus.NeedsContactChoice, EmployeeId: Employee);
        _reader.ListAsync(new LeadFilter(Employee, true, DeliveryStatus.NeedsContactChoice), query, Ct).Returns(Samples.Page(Item));
        Assert.Equal("Named", Assert.Single((await new ListLeadsQueryHandler(_reader, _names).Handle(query, Ct)).Data!.Items).EmployeeName);
    }

    [Fact]
    public async Task GetLeadQueryHandler_finds_anybodys_request()
    {
        _reader.GetAsync(Id, null, Ct).Returns(Details);
        Assert.Equal("Named", (await new GetLeadQueryHandler(_reader, _names).Handle(new GetLeadQuery(Id), Ct)).Data!.EmployeeName);
    }

    [Fact]
    public async Task ListMyLeadsQueryHandler_asks_only_for_the_callers_own()
    {
        var query = new ListMyLeadsQuery();
        _reader.ListAsync(new LeadFilter(SignedInUser.User), query, Ct).Returns(Samples.Page(Item));
        Assert.Single((await new ListMyLeadsQueryHandler(_reader, _names, new SignedInUser()).Handle(query, Ct)).Data!.Items);
    }

    [Fact]
    public async Task GetMyLeadQueryHandler_asks_only_for_the_callers_own()
    {
        _reader.GetAsync(Id, SignedInUser.User, Ct).Returns(Details);
        Assert.Equal(Id, (await new GetMyLeadQueryHandler(_reader, _names, new SignedInUser()).Handle(new GetMyLeadQuery(Id), Ct)).Data!.Id);
    }

    [Fact]
    public async Task ListLeadEmployeesQueryHandler_lists_who_may_take_it()
    {
        _assigner.ListEmployeesAsync(Id, Ct).Returns([new LeadEmployeeDto(Employee, "Omar")]);
        Assert.Equal("Omar", Assert.Single((await new ListLeadEmployeesQueryHandler(_assigner).Handle(new ListLeadEmployeesQuery(Id), Ct)).Data!).FullName);
    }

    [Fact]
    public async Task ListLeadContactsQueryHandler_shows_the_contacts()
    {
        _contacts.ListAsync(Id, Ct).Returns([new CrmContact("c-1", new CrmPerson("Sara", "+201012345678", null, "Studio"))]);
        Assert.Equal(new LeadContactDto("c-1", "Sara", "+201012345678", null, "Studio"),
            Assert.Single((await new ListLeadContactsQueryHandler(_contacts).Handle(new ListLeadContactsQuery(Id), Ct)).Data!));
    }

    [Fact]
    public async Task AssignLeadCommandHandler_proposes_the_employee()
    {
        Answer.IsDone(await new AssignLeadCommandHandler(_assigner).Handle(new AssignLeadCommand(Id, Employee, 3), Ct));
        await _assigner.Received(1).ProposeAsync(Id, Employee, 3, Ct);
    }

    [Fact]
    public async Task ChooseLeadContactCommandHandler_keeps_the_choice()
    {
        Answer.IsDone(await new ChooseLeadContactCommandHandler(_contacts).Handle(new ChooseLeadContactCommand(Id, "c-1"), Ct));
        await _contacts.Received(1).ChooseAsync(Id, "c-1", Ct);
    }

    [Fact]
    public async Task SendLeadNowCommandHandler_does_not_wait()
    {
        Answer.IsDone(await new SendLeadNowCommandHandler(_deliverer).Handle(new SendLeadNowCommand(Id), Ct));
        await _deliverer.Received(1).HurryAsync(Id, Ct);
    }

    [Fact]
    public async Task DeliverLeadCommandHandler_delivers()
    {
        Answer.IsDone(await new DeliverLeadCommandHandler(_deliverer).Handle(new DeliverLeadCommand(Id), Ct));
        await _deliverer.Received(1).DeliverAsync(Id, Ct);
    }
}
