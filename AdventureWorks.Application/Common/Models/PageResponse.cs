namespace AdventureWorks.Application.Common.Models;

public sealed record PagedResponse<T>(IReadOnlyList<T> Items,int? NextLastSeenId,bool HasNextPage);

public sealed record PagedResponse<T, TCursor>(
    IReadOnlyList<T> Items,
    TCursor? NextCursor,
    bool HasNextPage) where TCursor : struct;
