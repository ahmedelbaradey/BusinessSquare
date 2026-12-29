using BusinessSquare.Modules.Leasing.Application.Abstractions;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Dtos;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.CancelMyViewing;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.CancelViewing;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.PlanMyViewing;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.PlanViewing;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.RecordMyViewingOutcome;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.RecordViewingOutcome;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.RescheduleMyViewing;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.RescheduleViewing;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Dtos;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Queries.GetMyViewing;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Queries.GetViewing;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Queries.ListLeadViewings;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Queries.ListMyLeadViewings;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Queries.ListMyViewings;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Queries.ListViewingEmployees;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Queries.ListViewings;
using BusinessSquare.Modules.Leasing.Domain;
using NSubstitute;
using Xunit;

namespace BusinessSquare.UnitTests.Handlers;

public class ViewingHandlerTests
{
    private static readonly Guid Id = Guid.NewGuid(), Lead = Guid.NewGuid(), Employee = Guid.NewGuid(), Me = SignedInUser.User;
    private static readonly DateTimeOffset Start = new(2027, 2, 1, 8, 0, 0, TimeSpan.Zero);
    private static readonly DateOnly Day = Samples.Day;
    private static readonly CancellationToken Ct = CancellationToken.None;
    private static readonly ViewingDto Item = new(Id, Start, default, null, Employee, null, Lead, "BS-1", "Sara", "+201012345678", null, null, null, Id, "A-1", Id, null, 1);

    private readonly IViewingReader _reader = Substitute.For<IViewingReader>();
    private readonly IViewingNames _names = Substitute.For<IViewingNames>();
    private readonly IViewingPlanner _planner = Substitute.For<IViewingPlanner>();
    private readonly IViewingCloser _closer = Substitute.For<IViewingCloser>();

    public ViewingHandlerTests() =>
        _names.AddToAsync(Arg.Any<IReadOnlyList<ViewingDto>>(), Ct).Returns(x => x.Arg<IReadOnlyList<ViewingDto>>().Select(v => v with { EmployeeName = "Named" }).ToList());

    [Fact]
    public async Task ListViewingsQueryHandler_reads_everybodys_calendar()
    {
        _reader.ListAsync(Day, Day, null, Ct).Returns([Item]);
        Assert.Equal("Named", Assert.Single((await new ListViewingsQueryHandler(_reader, _names).Handle(new ListViewingsQuery(Day, Day), Ct)).Data!).EmployeeName);
    }

    [Fact]
    public async Task ListMyViewingsQueryHandler_reads_only_the_callers_calendar()
    {
        _reader.ListAsync(Day, Day, Me, Ct).Returns([Item]);
        Assert.Equal("Named", Assert.Single((await new ListMyViewingsQueryHandler(_reader, _names, new SignedInUser()).Handle(new ListMyViewingsQuery(Day, Day), Ct)).Data!).EmployeeName);
    }

    [Fact]
    public async Task ListLeadViewingsQueryHandler_reads_the_viewings_of_any_request()
    {
        _reader.ListOfLeadAsync(Lead, null, Ct).Returns([Item]);
        Assert.Single((await new ListLeadViewingsQueryHandler(_reader, _names).Handle(new ListLeadViewingsQuery(Lead), Ct)).Data!);
    }

    [Fact]
    public async Task ListMyLeadViewingsQueryHandler_asks_only_for_the_callers_own()
    {
        _reader.ListOfLeadAsync(Lead, Me, Ct).Returns([Item]);
        Assert.Single((await new ListMyLeadViewingsQueryHandler(_reader, _names, new SignedInUser()).Handle(new ListMyLeadViewingsQuery(Lead), Ct)).Data!);
    }

    [Fact]
    public async Task GetViewingQueryHandler_finds_anybodys_viewing()
    {
        _reader.GetAsync(Id, null, Ct).Returns(Item);
        Assert.Equal("Named", (await new GetViewingQueryHandler(_reader, _names).Handle(new GetViewingQuery(Id), Ct)).Data!.EmployeeName);
    }

    [Fact]
    public async Task GetMyViewingQueryHandler_asks_only_for_the_callers_own()
    {
        _reader.GetAsync(Id, Me, Ct).Returns(Item);
        Assert.Equal(Id, (await new GetMyViewingQueryHandler(_reader, _names, new SignedInUser()).Handle(new GetMyViewingQuery(Id), Ct)).Data!.Id);
    }

    [Fact]
    public async Task ListViewingEmployeesQueryHandler_lists_who_may_show_the_unit()
    {
        var employees = Substitute.For<IViewingEmployees>();
        employees.ListAsync(Lead, Ct).Returns([new LeadEmployeeDto(Employee, "Omar")]);
        Assert.Equal("Omar", Assert.Single((await new ListViewingEmployeesQueryHandler(employees).Handle(new ListViewingEmployeesQuery(Lead), Ct)).Data!).FullName);
    }

    [Fact]
    public async Task PlanViewingCommandHandler_plans_for_the_chosen_employee()
    {
        _planner.PlanAsync(Lead, Start, Employee, Ct).Returns(Id);
        Answer.IsCreated(Id, await new PlanViewingCommandHandler(_planner).Handle(new PlanViewingCommand(Lead, Start, Employee), Ct));
    }

    [Fact]
    public async Task PlanMyViewingCommandHandler_plans_for_the_caller()
    {
        _planner.PlanOwnAsync(Lead, Start, Me, Ct).Returns(Id);
        Answer.IsCreated(Id, await new PlanMyViewingCommandHandler(_planner, new SignedInUser()).Handle(new PlanMyViewingCommand(Lead, Start), Ct));
    }

    [Fact]
    public async Task RescheduleViewingCommandHandler_passes_the_new_time_and_person_on()
    {
        Answer.IsDone(await new RescheduleViewingCommandHandler(_planner).Handle(new RescheduleViewingCommand(Id, Start, Employee, 3), Ct));
        await _planner.Received(1).RescheduleAsync(Id, Start, Employee, 3, Ct);
    }

    [Fact]
    public async Task RescheduleMyViewingCommandHandler_passes_the_caller_on()
    {
        Answer.IsDone(await new RescheduleMyViewingCommandHandler(_planner, new SignedInUser()).Handle(new RescheduleMyViewingCommand(Id, Start, 3), Ct));
        await _planner.Received(1).RescheduleOwnAsync(Id, Start, Me, 3, Ct);
    }

    [Fact]
    public async Task CancelViewingCommandHandler_cancels_anybodys_viewing()
    {
        Answer.IsDone(await new CancelViewingCommandHandler(_closer).Handle(new CancelViewingCommand(Id, 3), Ct));
        await _closer.Received(1).CancelAsync(Id, 3, null, Ct);
    }

    [Fact]
    public async Task CancelMyViewingCommandHandler_cancels_only_the_callers_own()
    {
        Answer.IsDone(await new CancelMyViewingCommandHandler(_closer, new SignedInUser()).Handle(new CancelMyViewingCommand(Id, 3), Ct));
        await _closer.Received(1).CancelAsync(Id, 3, Me, Ct);
    }

    [Fact]
    public async Task RecordViewingOutcomeCommandHandler_records_it()
    {
        Answer.IsDone(await new RecordViewingOutcomeCommandHandler(_closer).Handle(new RecordViewingOutcomeCommand(Id, ViewingOutcome.NotSuitable, 3), Ct));
        await _closer.Received(1).RecordOutcomeAsync(Id, ViewingOutcome.NotSuitable, 3, null, Ct);
    }

    [Fact]
    public async Task RecordMyViewingOutcomeCommandHandler_records_it_only_for_the_callers_own()
    {
        Answer.IsDone(await new RecordMyViewingOutcomeCommandHandler(_closer, new SignedInUser()).Handle(new RecordMyViewingOutcomeCommand(Id, ViewingOutcome.Interested, 3), Ct));
        await _closer.Received(1).RecordOutcomeAsync(Id, ViewingOutcome.Interested, 3, Me, Ct);
    }
}
