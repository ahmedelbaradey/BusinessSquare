using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Organizations.Application.Abstractions;
using BusinessSquare.Modules.Organizations.Application.Features.Organizations.Dtos;
using BusinessSquare.Modules.Organizations.Application.Features.Organizations.Queries.ListOrganizations;
using BusinessSquare.Modules.Organizations.Domain;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Organizations.Infrastructure.Persistence.Readers;

internal sealed class OrganizationReader(OrganizationsDbContext db) : IOrganizationReader
{
    public Task<PaginatedResult<OrganizationDto>> ListAsync(ListOrganizationsQuery query, CancellationToken ct)
    {
        var source = db.Organizations.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var pattern = query.Search.ToLikePattern();
            source = source.Where(x => EF.Functions.ILike(x.NameAr, pattern, QueryExtensions.LikeEscape) || EF.Functions.ILike(x.NameEn, pattern, QueryExtensions.LikeEscape) || EF.Functions.ILike(x.Code, pattern, QueryExtensions.LikeEscape));
        }
        return Project(source.OrderBy(x => x.Code)).ToPageAsync(query, ct);
    }

    public async Task<OrganizationDto> GetAsync(Guid id, CancellationToken ct) =>
        await Project(db.Organizations.AsNoTracking().Where(x => x.Id == id)).SingleOrDefaultAsync(ct)
            ?? throw new NotFoundException(OrganizationErrorCodes.NotFound);

    private static IQueryable<OrganizationDto> Project(IQueryable<Organization> source) => source.Select(x => new OrganizationDto(
        x.Id, x.Code, x.NameAr, x.NameEn, x.Type, x.ParentOrganizationId, x.CommercialRegistrationNumber, x.TaxNumber, x.IsActive, x.Version));
}
