using Microsoft.EntityFrameworkCore;
using ToDoTaskAPI.Common;
using ToDoTaskAPI.Models;

namespace ToDoTaskAPI.Services;

/// <summary>
/// Todo 一覧クエリに検索・フィルター・ソート・ページネーションを適用するヘルパー
/// </summary>
public static class TodoQueryHelper
{
    public static IQueryable<Todo> ApplyFilters(IQueryable<Todo> query, TodoQueryParameters parameters)
    {
        // タイトル部分一致検索
        if (!string.IsNullOrWhiteSpace(parameters.Search))
        {
            var search = parameters.Search.Trim();
            query = query.Where(t => t.Title.Contains(search));
        }

        // 完了状態フィルター
        if (parameters.IsCompleted.HasValue)
        {
            query = query.Where(t => t.IsCompleted == parameters.IsCompleted.Value);
        }

        return query;
    }

    public static IQueryable<Todo> ApplySorting(IQueryable<Todo> query, TodoQueryParameters parameters)
    {
        var isDescending = parameters.SortDirection.Equals("desc", StringComparison.OrdinalIgnoreCase);

        return parameters.SortBy.ToLowerInvariant() switch
        {
            "duedate" => isDescending
                ? query.OrderByDescending(t => t.DueDate).ThenByDescending(t => t.CreatedAt)
                : query.OrderBy(t => t.DueDate).ThenBy(t => t.CreatedAt),
            _ => isDescending
                ? query.OrderByDescending(t => t.CreatedAt)
                : query.OrderBy(t => t.CreatedAt)
        };
    }

    public static async Task<PagedResult<TDestination>> ToPagedResultAsync<TSource, TDestination>(
        IQueryable<TSource> query,
        int pageNumber,
        int pageSize,
        Func<IEnumerable<TSource>, IEnumerable<TDestination>> map,
        CancellationToken cancellationToken)
    {
        // ページ番号・サイズの下限を保証
        pageNumber = pageNumber < 1 ? 1 : pageNumber;
        pageSize = pageSize < 1 ? 10 : Math.Min(pageSize, 100);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        return new PagedResult<TDestination>
        {
            Items = map(items),
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = totalPages
        };
    }
}
