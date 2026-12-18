namespace Ex13.Models;

/// <summary>Search conditions for the student list.</summary>
public class StudentQuery
{
    /// <summary>Matches student name or student number (contains).</summary>
    public string? Keyword { get; set; }

    /// <summary>null or 0 = all classes.</summary>
    public int? ClassId { get; set; }

    /// <summary>1-based page number.</summary>
    public int PageIndex { get; set; } = 1;

    public int PageSize { get; set; } = 10;
}

/// <summary>One page of results plus the total count needed by a pager.</summary>
public class PagedResult<T>
{
    public PagedResult(IReadOnlyList<T> items, int totalCount, int pageIndex, int pageSize)
    {
        Items = items;
        TotalCount = totalCount;
        PageIndex = pageIndex;
        PageSize = pageSize;
    }

    public IReadOnlyList<T> Items { get; }
    public int TotalCount { get; }
    public int PageIndex { get; }
    public int PageSize { get; }
    public int PageCount => PageSize <= 0 ? 0 : (TotalCount + PageSize - 1) / PageSize;
}
