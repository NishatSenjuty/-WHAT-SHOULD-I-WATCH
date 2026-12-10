namespace WhatShouldIWatch.Application.Common;

/// <summary>Envelope for every successful API response.</summary>
public sealed record ApiResponse<T>(bool Success, T? Data, string? Message = null, PaginationInfo? Pagination = null)
{
    public static ApiResponse<T> Ok(T data, string? message = null) => new(true, data, message);

    public static ApiResponse<IReadOnlyList<TItem>> Paged<TItem>(PagedResult<TItem> page) =>
        new(true, page.Items, null, new PaginationInfo(page.Page, page.PageSize, page.TotalItems, page.TotalPages));
}

public sealed record PaginationInfo(int Page, int PageSize, int TotalItems, int TotalPages);

public sealed record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalItems)
{
    public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling(TotalItems / (double)PageSize);
}

/// <summary>Paging input shared by list endpoints.</summary>
public sealed record PageRequest(int Page = 1, int PageSize = 20)
{
    public const int MaxPageSize = 100;
    public int Skip => (Page - 1) * PageSize;
}
