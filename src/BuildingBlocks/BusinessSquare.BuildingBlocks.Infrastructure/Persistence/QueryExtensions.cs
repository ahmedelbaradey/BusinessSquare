using BusinessSquare.BuildingBlocks.Application;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.BuildingBlocks.Infrastructure.Persistence;

/// <summary>Paging and search shared by every list query.</summary>
public static class QueryExtensions
{
    public static async Task<PaginatedResult<T>> ToPageAsync<T>(this IQueryable<T> query, IPagedQuery page, CancellationToken ct)
    {
        var total = await query.CountAsync(ct);
        var items = total == 0
            ? []
            : await query.Skip((page.Page - 1) * page.PageSize).Take(page.PageSize).ToListAsync(ct);
        return new PaginatedResult<T>(items, page.Page, page.PageSize, total);
    }

    /// <summary>Pass it to ILike. Without it, PostgreSQL would take the escaping in the pattern as part of the text.</summary>
    public const string LikeEscape = "\\";

    /// <summary>Case-insensitive "contains" pattern with the user's wildcards escaped.</summary>
    public static string ToLikePattern(this string search) =>
        $"%{search.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";
}
