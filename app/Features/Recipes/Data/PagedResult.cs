namespace Cooklog.Features.Recipes.Data;

public interface IPaged
{
  int PageNumber { get; }
  int PageSize { get; }
  long TotalCount { get; }
  int TotalPages { get; }
}

public sealed record PagedResult<TItem>(
  IReadOnlyList<TItem> Items, int PageNumber, int PageSize, long TotalCount) : IPaged
{
  public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
  // public int Offset => (PageNumber - 1) * PageSize;
}

public static class PagedExtensions
{
  public static int? Prev(this IPaged p) => p.PageNumber > 1 ? p.PageNumber - 1 : null;
  public static int? Next(this IPaged p) => p.PageNumber < p.TotalPages ? p.PageNumber + 1 : null;
}
