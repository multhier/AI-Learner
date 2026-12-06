namespace Sozluk.Core.Paging;

/// <summary>Sayfalanmış liste sonucu.</summary>
public sealed record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount)
{
    public int TotalPages => Math.Max(1, (int)Math.Ceiling(TotalCount / (double)PageSize));

    public static int ClampPage(int page, int totalCount, int pageSize) =>
        Math.Clamp(page, 1, Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize)));
}
