using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Inventory.Application.Abstractions;
using BusinessSquare.Modules.Inventory.Application.Features.Units.Dtos;
using BusinessSquare.Modules.Inventory.Application.Features.Units.Queries.ListUnits;
using BusinessSquare.Modules.Inventory.Domain;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Inventory.Infrastructure.Persistence.Readers;

internal sealed class UnitReader(InventoryDbContext db) : IUnitReader
{
    public Task<PaginatedResult<UnitListItemDto>> ListAsync(ListUnitsQuery query, CancellationToken ct)
    {
        var source = db.Units.AsNoTracking();
        if (query.PropertyId is { } propertyId) source = source.Where(x => x.PropertyId == propertyId);
        if (query.FloorId is { } floorId) source = source.Where(x => x.FloorId == floorId);
        if (query.Type is { } type) source = source.Where(x => x.Type == type);
        if (query.PhysicalStatus is { } physical) source = source.Where(x => x.PhysicalStatus == physical);
        if (query.AvailabilityStatus is { } availability) source = source.Where(x => x.AvailabilityStatus == availability);
        if (query.CommercialStatus is { } commercial) source = source.Where(x => x.CommercialStatus == commercial);
        if (query.PublicationStatus is { } publication) source = source.Where(x => x.PublicationStatus == publication);
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var pattern = query.Search.ToLikePattern();
            source = source.Where(x => EF.Functions.ILike(x.Code, pattern, QueryExtensions.LikeEscape) || EF.Functions.ILike(x.NameAr!, pattern, QueryExtensions.LikeEscape) || EF.Functions.ILike(x.NameEn!, pattern, QueryExtensions.LikeEscape));
        }
        return source.OrderByDescending(x => x.CreatedAt).ThenBy(x => x.Id)
            .Select(x => new UnitListItemDto(x.Id, x.Code, x.Type, x.DeliveryLevels, x.AreaSqm, x.Capacity, x.PropertyId, x.FloorId, null,
                x.PhysicalStatus, x.AvailabilityStatus, x.CommercialStatus, x.PublicationStatus,
                UnitLabels.For(x.PhysicalStatus, x.AvailabilityStatus, x.CommercialStatus)))
            .ToPageAsync(query, ct);
    }

    public async Task<UnitDto> GetAsync(Guid id, CancellationToken ct) =>
        await db.Units.AsNoTracking().Where(x => x.Id == id).Select(x => new UnitDto(
            x.Id, x.Code, x.Type, x.DeliveryLevels, x.AreaSqm, x.Capacity, x.NameAr, x.NameEn, x.DescriptionAr, x.DescriptionEn,
            x.OperatorOrganizationId, x.PropertyId, x.BuildingId, x.FloorId, null,
            x.PhysicalStatus, x.AvailabilityStatus, x.CommercialStatus, x.PublicationStatus,
            UnitLabels.For(x.PhysicalStatus, x.AvailabilityStatus, x.CommercialStatus), x.BlockReason, x.BlockedUntil, null,
            x.Media.OrderBy(m => m.CreatedAt).Select(m => new UnitMediaDto(m.Id, m.Kind, m.FileName, m.ContentType, m.SizeBytes)).ToList(),
            x.CreatedAt, x.UpdatedAt, x.Version)).SingleOrDefaultAsync(ct)
            ?? throw new NotFoundException(UnitErrorCodes.NotFound);
}
