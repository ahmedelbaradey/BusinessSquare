using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.Modules.Tenancy.Application.Abstractions;
using BusinessSquare.Modules.Tenancy.Application.Features.TenantMembers.Commands.AddTenantMember;
using BusinessSquare.Modules.Tenancy.Application.Features.TenantMembers.Commands.RemoveTenantMember;
using BusinessSquare.Modules.Tenancy.Application.Features.TenantMembers.Dtos;
using BusinessSquare.Modules.Tenancy.Application.Features.TenantMembers.Queries.ListTenantMembers;
using BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Commands.CreateTenant;
using BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Commands.UpdateTenant;
using BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Dtos;
using BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Queries.GetTenant;
using BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Queries.ListTenants;
using BusinessSquare.Modules.Tenancy.Domain;
using BusinessSquare.Shared.Contracts;
using NSubstitute;
using Xunit;

namespace BusinessSquare.UnitTests.Handlers;

public class TenantHandlerTests
{
    private static readonly Guid Id = Guid.NewGuid(), OtherId = Guid.NewGuid();
    private static readonly CancellationToken Ct = CancellationToken.None;

    private readonly ITenantReader _reader = Substitute.For<ITenantReader>();
    private readonly ITenantWriter _writer = Substitute.For<ITenantWriter>();
    private readonly IUserDirectory _users = Substitute.For<IUserDirectory>();
    private readonly ITenantMembershipWriter _memberships = Substitute.For<ITenantMembershipWriter>();

    [Fact]
    public async Task ListTenantsQueryHandler_returns_the_page()
    {
        var (query, page) = (new ListTenantsQuery(), Samples.Page(new TenantDto(Id, "دلتا", "Delta", TenantStatus.Active, OtherId, null, null)));
        _reader.ListAsync(query, Ct).Returns(page);
        Assert.Same(page, (await new ListTenantsQueryHandler(_reader).Handle(query, Ct)).Data);
    }

    [Fact]
    public async Task GetTenantQueryHandler_names_the_servicing_company()
    {
        _reader.GetAsync(Id, Ct).Returns(new TenantDetailsDto(Id, "دلتا", "Delta", TenantStatus.Active, OtherId, null, null, null, null, null, 1));
        var organizations = Substitute.For<IOrganizationDirectory>();
        organizations.GetNamesAsync(default!, default).ReturnsForAnyArgs(new Dictionary<Guid, LocalizedName> { [OtherId] = new("شركة", "Company") });
        Assert.Equal("Company", (await new GetTenantQueryHandler(_reader, organizations).Handle(new GetTenantQuery(Id), Ct)).Data!.ServicingOrganizationName!.En);
    }

    [Fact]
    public async Task ListTenantMembersQueryHandler_names_the_members_and_keeps_those_without_an_account()
    {
        var members = Substitute.For<ITenantMemberReader>();
        members.ListAsync(Id, Ct).Returns([new(OtherId, TenantMemberRole.Employee, null), new(Guid.NewGuid(), TenantMemberRole.Administrator, null)]);
        _users.GetProfilesAsync(default!, default).ReturnsForAnyArgs(new Dictionary<Guid, UserProfile> { [OtherId] = new("Sara", "sara@example.com") });
        var found = (await new ListTenantMembersQueryHandler(members, _users).Handle(new ListTenantMembersQuery(Id), Ct)).Data!;
        Assert.Equal(["Sara", null], found.Select(x => x.Profile?.FullName));
    }

    [Fact]
    public async Task CreateTenantCommandHandler_answers_with_the_new_id()
    {
        var command = new CreateTenantCommand(OtherId, "دلتا", "Delta", null, null, null, null);
        _writer.CreateAsync(command, Ct).Returns(Id);
        Answer.IsCreated(Id, await new CreateTenantCommandHandler(_writer).Handle(command, Ct));
    }

    [Fact]
    public async Task UpdateTenantCommandHandler_saves_the_changes()
    {
        var command = new UpdateTenantCommand(Id, "دلتا", "Delta", null, null, null, null, TenantStatus.Active, 1);
        Answer.IsDone(await new UpdateTenantCommandHandler(_writer).Handle(command, Ct));
        await _writer.Received(1).UpdateAsync(command, Ct);
    }

    [Fact]
    public async Task AddTenantMemberCommandHandler_adds_existing_users_only()
    {
        const string email = "sara@example.com";
        var (handler, command) = (new AddTenantMemberCommandHandler(_memberships, _users), new AddTenantMemberCommand(Id, email, TenantMemberRole.Employee));
        Assert.Equal("user.not_found", (await Assert.ThrowsAsync<NotFoundException>(() => handler.Handle(command, Ct))).Code);
        await _memberships.DidNotReceiveWithAnyArgs().AddAsync(default, default, default, default);

        _users.FindByEmailAsync(email, Ct).Returns(OtherId);
        Answer.IsDone(await handler.Handle(command, Ct));
        await _memberships.Received(1).AddAsync(Id, OtherId, TenantMemberRole.Employee, Ct);
    }

    [Fact]
    public async Task RemoveTenantMemberCommandHandler_removes_the_member()
    {
        Answer.IsDone(await new RemoveTenantMemberCommandHandler(_memberships).Handle(new RemoveTenantMemberCommand(Id, OtherId), Ct));
        await _memberships.Received(1).RemoveAsync(Id, OtherId, Ct);
    }
}
