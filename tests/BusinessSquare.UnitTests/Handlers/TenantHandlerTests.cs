using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.Modules.Tenancy.Application.Abstractions;
using BusinessSquare.Modules.Tenancy.Application.Features.TenantMembers.Commands.AddTenantMember;
using BusinessSquare.Modules.Tenancy.Application.Features.TenantMembers.Commands.RemoveTenantMember;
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
    private readonly ITenantMembershipWriter _memberships = Substitute.For<ITenantMembershipWriter>();

    [Fact]
    public async Task ListTenantsQueryHandler_returns_the_page()
    {
        var (query, page) = (new ListTenantsQuery(), Samples.Page(new TenantDto(Id, "دلتا", "Delta", TenantStatus.Active, OtherId, null, null)));
        _reader.ListAsync(query, Ct).Returns(page);
        Assert.Same(page, (await new ListTenantsQueryHandler(_reader).Handle(query, Ct)).Data);
    }

    [Fact]
    public async Task GetTenantQueryHandler_returns_the_tenant()
    {
        var tenant = new TenantDetailsDto(Id, "دلتا", "Delta", TenantStatus.Active, OtherId, null, null, null, null, [], 1);
        _reader.GetAsync(Id, Ct).Returns(tenant);
        Assert.Same(tenant, (await new GetTenantQueryHandler(_reader).Handle(new GetTenantQuery(Id), Ct)).Data);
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
        var users = Substitute.For<IUserDirectory>();
        var (handler, command) = (new AddTenantMemberCommandHandler(_memberships, users), new AddTenantMemberCommand(Id, OtherId, TenantMemberRole.Employee));
        await Assert.ThrowsAsync<NotFoundException>(() => handler.Handle(command, Ct));
        await _memberships.DidNotReceiveWithAnyArgs().AddAsync(default, default, default, default);

        users.ExistsAsync(OtherId, Ct).Returns(true);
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
