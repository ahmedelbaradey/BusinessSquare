using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Inventory.Application.Abstractions;
using BusinessSquare.Modules.Inventory.Application.Features.PublicUnits.Dtos;
using BusinessSquare.Modules.Inventory.Application.Features.PublicUnits.Queries.ListPublicUnits;
using BusinessSquare.Modules.Inventory.Domain;
using BusinessSquare.Modules.Inventory.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace BusinessSquare.Modules.Inventory.Infrastructure.Persistence.Readers;

internal sealed class PublicUnitReader(InventoryDbContext db, IFileStorage storage, IOptions<WebsiteOptions> options) : IPublicUnitReader
{
    private IQueryable<Unit> Published => Everything.Where(x => x.PublicationStatus == PublicationStatus.Published);
    private IQueryable<Unit> Everything => db.Units.AsNoTracking().IgnoreQueryFilters([ModuleDbContext.ScopeFilter]);

    public async Task<PaginatedResult<PublicUnitListItemDto>> ListAsync(ListPublicUnitsQuery query, IReadOnlyCollection<Guid> propertyIds, CancellationToken ct)
    {
        var large = options.Value.LargeSpaceSqm;
        var source = Published.Where(x => propertyIds.Contains(x.PropertyId));
        if (query.Type is { } type) source = source.Where(x => x.Type == type);
        if (query.DeliveryLevel is { } level) source = source.Where(x => x.DeliveryLevels.Contains(level));
        if (query.AreaFrom is { } from) source = source.Where(x => x.AreaSqm >= from);
        if (query.AreaBelow is { } below) source = source.Where(x => x.AreaSqm < below);
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var pattern = query.Search.ToLikePattern();
            source = source.Where(x => EF.Functions.ILike(x.Code, pattern, QueryExtensions.LikeEscape) || EF.Functions.ILike(x.NameAr!, pattern, QueryExtensions.LikeEscape) || EF.Functions.ILike(x.NameEn!, pattern, QueryExtensions.LikeEscape));
        }
        if (query.IsLarge is { } isLarge) source = source.Where(x => x.AreaSqm >= large == isLarge);
        return await (await OrderAsync(source, query.SimilarTo, ct)).ThenBy(x => x.Id)
            .Select(x => new PublicUnitListItemDto(x.Id, x.Code, x.Type, x.DeliveryLevels, x.AreaSqm, x.AreaSqm >= large, x.Capacity, x.NameAr, x.NameEn, x.PropertyId, null,
                x.Media.Where(m => m.Kind == UnitMediaKind.Image).OrderBy(m => m.CreatedAt).Select(m => (Guid?)m.Id).FirstOrDefault()))
            .ToPageAsync(query, ct);
    }

    public async Task<PublicUnitDto> GetAsync(Guid id, CancellationToken ct) =>
        await Published.Where(x => x.Id == id).Select(x => new PublicUnitDto(
            x.Id, x.Code, x.Type, x.DeliveryLevels, x.AreaSqm, x.Capacity, x.NameAr, x.NameEn, x.DescriptionAr, x.DescriptionEn, x.PropertyId, null, x.FloorId, null,
            x.Media.OrderBy(m => m.CreatedAt).Select(m => new PublicUnitFileDto(m.Id, m.Kind, m.ContentType)).ToList())).SingleOrDefaultAsync(ct)
            ?? throw new NotFoundException(UnitErrorCodes.NoLongerAvailable);

    public async Task<IReadOnlyList<Guid>> ListPropertyIdsAsync(CancellationToken ct) => await Published.Select(x => x.PropertyId).Distinct().ToListAsync(ct);

    public async Task<MediaContent> OpenMediaAsync(Guid unitId, Guid mediaId, CancellationToken ct)
    {
        var media = await Published.Where(x => x.Id == unitId).SelectMany(x => x.Media).SingleOrDefaultAsync(x => x.Id == mediaId, ct)
            ?? throw new NotFoundException(UnitErrorCodes.FileNotFound);
        var content = await storage.OpenReadAsync(media.StorageKey, ct) ?? throw new NotFoundException(UnitErrorCodes.FileNotFound);
        return new MediaContent(content, media.ContentType, media.FileName);
    }

    /// <summary>From the largest down (R54). Next to another unit: the same type, the same property and the closest area first.</summary>
    private async Task<IOrderedQueryable<Unit>> OrderAsync(IQueryable<Unit> source, Guid? similarTo, CancellationToken ct)
    {
        var other = similarTo is { } id ? await Everything.Where(x => x.Id == id).Select(x => new { x.Type, x.PropertyId, x.AreaSqm }).SingleOrDefaultAsync(ct) : null;
        if (other is not null)
            return source.Where(x => x.Id != similarTo).OrderByDescending(x => x.Type == other.Type).ThenByDescending(x => x.PropertyId == other.PropertyId)
                .ThenBy(x => Math.Abs(x.AreaSqm - other.AreaSqm));
        return source.OrderByDescending(x => x.AreaSqm).ThenByDescending(x => x.CreatedAt);
    }
}
