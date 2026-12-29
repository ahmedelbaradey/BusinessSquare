using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Properties.Application.Abstractions;
using BusinessSquare.Modules.Properties.Application.Features.Properties.Dtos;
using BusinessSquare.Modules.Properties.Application.Features.Properties.Queries.ListProperties;
using BusinessSquare.Modules.Properties.Application.Features.Properties.Queries.ListPropertyNames;
using BusinessSquare.Modules.Properties.Domain;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Properties.Infrastructure.Persistence.Readers;

internal sealed class PropertyReader(PropertyDbContext db) : IPropertyReader
{
    public Task<PaginatedResult<PropertyListItemDto>> ListAsync(ListPropertiesQuery query, CancellationToken ct)
    {
        var source = db.Properties.AsNoTracking();
        if (query.OrganizationId is { } organizationId) source = source.Where(x => x.OperatorOrganizationId == organizationId);
        if (query.IsActive is { } isActive) source = source.Where(x => x.IsActive == isActive);
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var pattern = query.Search.ToLikePattern();
            source = source.Where(x => EF.Functions.ILike(x.NameAr, pattern, QueryExtensions.LikeEscape) || EF.Functions.ILike(x.NameEn, pattern, QueryExtensions.LikeEscape)
                || EF.Functions.ILike(x.Code, pattern, QueryExtensions.LikeEscape) || EF.Functions.ILike(x.City, pattern, QueryExtensions.LikeEscape));
        }
        return source.OrderByDescending(x => x.CreatedAt).ThenBy(x => x.Id)
            .Select(x => new PropertyListItemDto(x.Id, x.Code, x.NameAr, x.NameEn, x.OperatorOrganizationId,
                x.Governorate, x.City, x.IsActive, x.Buildings.Count))
            .ToPageAsync(query, ct);
    }

    public Task<PaginatedResult<PropertyNameDto>> ListNamesAsync(ListPropertyNamesQuery query, CancellationToken ct)
    {
        var source = db.Properties.AsNoTracking();
        if (query.PropertyId is { } id) source = source.Where(x => x.Id == id);
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var pattern = query.Search.ToLikePattern();
            source = source.Where(x => EF.Functions.ILike(x.NameAr, pattern, QueryExtensions.LikeEscape) || EF.Functions.ILike(x.NameEn, pattern, QueryExtensions.LikeEscape)
                || EF.Functions.ILike(x.Code, pattern, QueryExtensions.LikeEscape));
        }
        return source.OrderBy(x => x.NameEn).ThenBy(x => x.Id)
            .Select(x => new PropertyNameDto(x.Id, x.Code, x.NameAr, x.NameEn, x.OperatorOrganizationId)).ToPageAsync(query, ct);
    }

    public async Task<PropertyDto> GetAsync(Guid id, CancellationToken ct) =>
        await db.Properties.AsNoTracking().Where(x => x.Id == id).Select(x => new PropertyDto(
            x.Id, x.Code, x.NameAr, x.NameEn, x.DescriptionAr, x.DescriptionEn, x.OperatorOrganizationId, null,
            x.Governorate, x.City, x.AddressAr, x.AddressEn, x.Latitude, x.Longitude, x.IsActive,
            x.Buildings.OrderBy(b => b.Code).Select(b => new BuildingDto(b.Id, b.Code, b.NameAr, b.NameEn,
                b.Floors.OrderBy(f => f.Number).Select(f => new FloorDto(f.Id, f.Number, f.GrossAreaSqm, f.Version)).ToList(), b.Version)).ToList(),
            x.CreatedAt, x.UpdatedAt, x.Version)).SingleOrDefaultAsync(ct)
            ?? throw new NotFoundException(PropertyErrorCodes.NotFound);
}
