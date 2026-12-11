using AdventureWorks.Application.Common.Models;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorks.Infrastructure.Common.Extensions;

public static class QueryableExtensions
{
    public static async Task<PagedResponse<TDto>> ToKeysetPageAsync<TDto>(
        this IQueryable<KeysetItem<TDto>> query,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var rawItems = await query
            .Take(pageSize + 1)
            .ToListAsync(cancellationToken);

        bool hasNextPage = rawItems.Count > pageSize;

        if (hasNextPage)
        {
            rawItems.RemoveAt(rawItems.Count - 1);
        }

        var dtos = rawItems.Select(row => row.Item).ToList();
        int? nextLastSeenId = rawItems.Count > 0 ? rawItems[^1].Id : null;

        return new PagedResponse<TDto>(dtos, nextLastSeenId, hasNextPage);
    }
}

public sealed record KeysetItem<T>(int Id, T Item);
