using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Leasing.Application.Abstractions;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Dtos;
using BusinessSquare.Modules.Leasing.Domain;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Leasing.Infrastructure.Persistence.Readers;

internal sealed class LeadReader(LeasingDbContext db) : ILeadReader
{
    public Task<PaginatedResult<LeadListItemDto>> ListAsync(LeadFilter filter, IPagedQuery page, CancellationToken ct)
    {
        var source = Join();
        if (filter.EmployeeId is { } employeeId) source = source.Where(x => x.Lead.EmployeeId == employeeId);
        if (filter.Assigned is { } assigned) source = source.Where(x => (x.Lead.EmployeeId != null || x.Lead.ProposedEmployeeId != null) == assigned);
        if (filter.Delivery is { } delivery) source = source.Where(x => x.Delivery.Status == delivery);
        if (!string.IsNullOrWhiteSpace(page.Search))
        {
            var pattern = page.Search.ToLikePattern();
            // A number typed the local way is found too.
            var phone = PhoneNumber.TryNormalize(page.Search, out var number) ? number : null;
            source = source.Where(x => EF.Functions.ILike(x.Lead.Name, pattern, QueryExtensions.LikeEscape) || EF.Functions.ILike(x.Lead.Company!, pattern, QueryExtensions.LikeEscape)
                || EF.Functions.ILike(x.Lead.Reference, pattern, QueryExtensions.LikeEscape) || EF.Functions.ILike(x.Lead.UnitCode!, pattern, QueryExtensions.LikeEscape)
                || EF.Functions.ILike(x.Lead.City!, pattern, QueryExtensions.LikeEscape)
                || EF.Functions.ILike(x.Lead.Phone, pattern, QueryExtensions.LikeEscape) || x.Lead.Phone == phone);
        }
        return source.OrderByDescending(x => x.Lead.CreatedAt).ThenBy(x => x.Lead.Id)
            .Select(x => new LeadListItemDto(x.Lead.Id, x.Lead.Reference, x.Lead.Name, x.Lead.Company, x.Lead.UnitCode, x.Lead.PropertyId, null, x.Lead.City, x.Lead.AreaSqm, x.Lead.Source, x.Lead.UtmCampaign,
                x.Lead.EmployeeId, null, x.Lead.ProposedEmployeeId, null, x.Delivery.Status, x.Delivery.Problem, x.Lead.CreatedAt))
            .ToPageAsync(page, ct);
    }

    public async Task<LeadDto> GetAsync(Guid id, Guid? employeeId, CancellationToken ct) =>
        await Join().Where(x => x.Lead.Id == id && (employeeId == null || x.Lead.EmployeeId == employeeId))
            .Select(x => new LeadDto(x.Lead.Id, x.Lead.Reference, x.Lead.Name, x.Lead.Phone, x.Lead.Email, x.Lead.Company,
                x.Lead.UnitId, x.Lead.UnitCode, x.Lead.PropertyId, null, x.Lead.City, x.Lead.AreaSqm, x.Lead.DeliveryLevel, x.Lead.ContactBy, x.Lead.TeamSize, x.Lead.MoveInDate, x.Lead.Notes,
                x.Lead.Source, x.Lead.Language, x.Lead.Page, x.Lead.UtmSource, x.Lead.UtmMedium, x.Lead.UtmCampaign,
                x.Lead.EmployeeId, null, x.Lead.ProposedEmployeeId, null,
                x.Delivery.Status, x.Delivery.Problem, x.Delivery.NextTryAt, x.Lead.CreatedAt, x.Lead.Version))
            .SingleOrDefaultAsync(ct) ?? throw new NotFoundException(LeadErrorCodes.NotFound);

    private IQueryable<LeadWithDelivery> Join() =>
        from lead in db.Leads.AsNoTracking()
        join delivery in db.Deliveries.AsNoTracking() on lead.Id equals delivery.LeadId
        select new LeadWithDelivery { Lead = lead, Delivery = delivery };
}
