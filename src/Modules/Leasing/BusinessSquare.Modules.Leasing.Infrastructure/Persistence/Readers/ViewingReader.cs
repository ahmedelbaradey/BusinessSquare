using System.Linq.Expressions;
using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Modules.Leasing.Application.Abstractions;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Dtos;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Leasing.Infrastructure.Persistence.Readers;

internal sealed class ViewingReader(LeasingDbContext db) : IViewingReader
{
    private static readonly Expression<Func<ViewingWithLead, ViewingDto>> ToDto = x => new ViewingDto(
        x.Viewing.Id, x.Viewing.StartsAt, x.Viewing.Status, x.Viewing.Outcome, x.Viewing.EmployeeId, null,
        x.Lead.Id, x.Lead.Reference, x.Lead.Name, x.Lead.Phone, x.Lead.Email, x.Lead.Company, x.Lead.Notes,
        x.Lead.UnitId!.Value, x.Lead.UnitCode!, x.Lead.PropertyId!.Value, null, x.Viewing.Version);

    public async Task<IReadOnlyList<ViewingDto>> ListAsync(DateOnly from, DateOnly to, Guid? employeeId, CancellationToken ct)
    {
        var (start, end) = (from.StartInEgypt(), to.AddDays(1).StartInEgypt());
        return await Join(employeeId).Where(x => x.Viewing.StartsAt >= start && x.Viewing.StartsAt < end)
            .OrderBy(x => x.Viewing.StartsAt).ThenBy(x => x.Viewing.Id).Select(ToDto).ToListAsync(ct);
    }

    public async Task<IReadOnlyList<ViewingDto>> ListOfLeadAsync(Guid leadId, Guid? employeeId, CancellationToken ct)
    {
        if (!await db.Leads.AnyAsync(x => x.Id == leadId && (employeeId == null || x.EmployeeId == employeeId), ct)) throw new NotFoundException(LeadErrorCodes.NotFound);
        return await Join(employeeId).Where(x => x.Lead.Id == leadId).OrderByDescending(x => x.Viewing.StartsAt).ThenBy(x => x.Viewing.Id).Select(ToDto).ToListAsync(ct);
    }

    public async Task<ViewingDto> GetAsync(Guid id, Guid? employeeId, CancellationToken ct) =>
        await Join(employeeId).Where(x => x.Viewing.Id == id).Select(ToDto).SingleOrDefaultAsync(ct) ?? throw new NotFoundException(ViewingErrorCodes.NotFound);

    private IQueryable<ViewingWithLead> Join(Guid? employeeId) =>
        from viewing in db.Viewings.AsNoTracking()
        join lead in db.Leads.AsNoTracking() on viewing.LeadId equals lead.Id
        where employeeId == null || viewing.EmployeeId == employeeId || lead.EmployeeId == employeeId
        select new ViewingWithLead { Viewing = viewing, Lead = lead };
}
