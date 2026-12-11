using Microsoft.EntityFrameworkCore;

namespace App.Shared.Web;

/** Todo listado paginado devuelve esto. La consulta tiene que llegar ya filtrada y ordenada. */
public sealed record PageResponse<T>(IReadOnlyList<T> Items, int Page, int Size, int TotalItems, int TotalPages)
{
    private const int MaxSize = 100;

    public static async Task<PageResponse<T>> FromAsync<TEntity>(IQueryable<TEntity> query, int page, int size, Func<TEntity, T> map)
    {
        var safePage = Math.Max(page, 0);
        var safeSize = Math.Clamp(size, 1, MaxSize);
        var total = await query.CountAsync();
        var items = await query.Skip(safePage * safeSize).Take(safeSize).ToListAsync();
        return new PageResponse<T>(items.Select(map).ToList(), safePage, safeSize, total, (int)Math.Ceiling(total / (double)safeSize));
    }
}
