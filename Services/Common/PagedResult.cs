using Microsoft.EntityFrameworkCore;

namespace SmartClinic.Services.Common;

/// <summary>One page of rows plus the numbers needed to draw the pager.</summary>
public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int Page { get; set; } = 1;
    public int TotalPages { get; set; } = 1;
}

public static class PagingExtensions
{
    // The query must already have OrderBy(...) before you call this
    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
        this IQueryable<T> query, int page, int pageSize)
    {
        var totalCount = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));

        page = Math.Clamp(page, 1, totalPages);   // a bad ?page=999 becomes the last page

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<T> { Items = items, Page = page, TotalPages = totalPages };
    }
}