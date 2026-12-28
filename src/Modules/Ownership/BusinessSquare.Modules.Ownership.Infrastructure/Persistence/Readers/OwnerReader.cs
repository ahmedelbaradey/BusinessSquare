using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Ownership.Application.Abstractions;
using BusinessSquare.Modules.Ownership.Application.Features.Owners.Dtos;
using BusinessSquare.Modules.Ownership.Application.Features.Owners.Queries.ListOwners;
using BusinessSquare.Modules.Ownership.Domain;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Ownership.Infrastructure.Persistence.Readers;

internal sealed class OwnerReader(OwnershipDbContext db) : IOwnerReader
{
    public Task<PaginatedResult<OwnerDto>> ListAsync(ListOwnersQuery query, CancellationToken ct)
    {
        var source = db.Owners.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var pattern = query.Search.ToLikePattern();
            source = source.Where(x => EF.Functions.ILike(x.NameAr, pattern, QueryExtensions.LikeEscape) || EF.Functions.ILike(x.NameEn, pattern, QueryExtensions.LikeEscape));
        }
        return Project(source.OrderBy(x => x.NameEn).ThenBy(x => x.Id)).ToPageAsync(query, ct);
    }

    public async Task<OwnerDto> GetAsync(Guid id, CancellationToken ct) =>
        await Project(db.Owners.AsNoTracking().Where(x => x.Id == id)).SingleOrDefaultAsync(ct)
            ?? throw new NotFoundException(OwnerErrorCodes.NotFound);

    private static IQueryable<OwnerDto> Project(IQueryable<Owner> source) => source.Select(x =>
        new OwnerDto(x.Id, x.Type, x.NameAr, x.NameEn, x.IdentificationNumber, x.Email, x.Phone, x.RegisteredByOrganizationId, x.Version));
}
