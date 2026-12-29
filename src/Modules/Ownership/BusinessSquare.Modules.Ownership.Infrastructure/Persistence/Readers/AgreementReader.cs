using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Ownership.Application.Abstractions;
using BusinessSquare.Modules.Ownership.Application.Features.Agreements.Dtos;
using BusinessSquare.Modules.Ownership.Application.Features.Agreements.Queries.SearchAgreements;
using BusinessSquare.Modules.Ownership.Domain;
using BusinessSquare.Modules.Ownership.Infrastructure.Services;
using BusinessSquare.Shared.Contracts;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Ownership.Infrastructure.Persistence.Readers;

internal sealed class AgreementReader(OwnershipDbContext db, OwnedPropertyLookup lookup, IPropertyDirectory properties, AgreementPlaces places) : IAgreementReader
{
    public async Task<IReadOnlyList<OwnershipAgreementDto>> ListAsync(Guid propertyId, CancellationToken ct)
    {
        await lookup.FindAsync(propertyId, ct);
        return await WithNamesAsync(await Project(Agreements.Where(x => x.PropertyId == propertyId)).ToListAsync(ct), ct);
    }

    public async Task<PaginatedResult<OwnershipAgreementDto>> SearchAsync(SearchAgreementsQuery query, CancellationToken ct)
    {
        var source = Agreements;
        if (query.Type is { } type) source = source.Where(x => x.Type == type);
        if (query.Status is { } status) source = source.Where(x => x.Status == status);
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var pattern = query.Search.ToLikePattern();
            source = source.Where(x => EF.Functions.ILike(x.ReferenceNumber, pattern, QueryExtensions.LikeEscape)
                || EF.Functions.ILike(x.Owner.NameAr, pattern, QueryExtensions.LikeEscape) || EF.Functions.ILike(x.Owner.NameEn, pattern, QueryExtensions.LikeEscape));
        }
        var page = await Project(source).ToPageAsync(query, ct);
        return page with { Items = await WithNamesAsync(page.Items, ct) };
    }

    private IQueryable<OwnershipAgreement> Agreements => db.Agreements.AsNoTracking().IgnoreQueryFilters([OwnershipDbContext.OwnerScopeFilter]);

    private static IQueryable<OwnershipAgreementDto> Project(IQueryable<OwnershipAgreement> source) =>
        source.OrderByDescending(x => x.StartDate).ThenBy(x => x.Id).Select(x => new OwnershipAgreementDto(
            x.Id, x.PropertyId, null, x.OwnerId, new LocalizedName(x.Owner.NameAr, x.Owner.NameEn), x.Type, x.Coverage, x.PlaceId, null,
            x.ReferenceNumber, x.StartDate, x.EndDate, x.Status, x.Version));

    private async Task<IReadOnlyList<OwnershipAgreementDto>> WithNamesAsync(IReadOnlyList<OwnershipAgreementDto> agreements, CancellationToken ct)
    {
        var names = await properties.GetNamesAsync(agreements.Select(x => x.PropertyId).Distinct().ToList(), ct);
        var partial = agreements.Where(x => x.Coverage != AgreementCoverage.Property).Select(x => x.PropertyId).Distinct().ToList();
        var parts = (await places.FindAsync(partial, ct)).ToDictionary(x => x.Id);
        return agreements.Select(x => x with { PropertyName = names.GetValueOrDefault(x.PropertyId), Place = parts.GetValueOrDefault(x.PlaceId) }).ToList();
    }
}
