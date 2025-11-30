using Microsoft.EntityFrameworkCore;

namespace Medhasya.Smriti.Infrastructure.Optimization;

/// <summary>
/// EF Core query optimization extensions for improved performance.
/// </summary>
public static class QueryOptimizationExtensions
{
    /// <summary>
    /// Applies query hints for optimal performance (split queries, no tracking, etc.)
    /// </summary>
    public static IQueryable<T> OptimizeQuery<T>(this IQueryable<T> query) where T : class
    {
        return query
            .AsNoTracking()  // No change tracking overhead
        .AsSplitQuery(); // Avoid cartesian explosion with multiple includes
    }

    /// <summary>
    /// Applies pagination to a query efficiently.
    /// </summary>
    public static IQueryable<T> PaginateQuery<T>(this IQueryable<T> query, int page, int pageSize) where T : class
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 100) pageSize = 100; // Max page size

 return query
          .Skip((page - 1) * pageSize)
            .Take(pageSize);
    }

    /// <summary>
  /// Applies standard sorting (by created date descending).
    /// </summary>
    public static IQueryable<T> OrderByRecent<T>(this IQueryable<T> query) where T : class, IDateEntity
    {
     return query.OrderByDescending(x => x.CreatedAt);
    }

    /// <summary>
    /// Limits query result count.
  /// </summary>
    public static IQueryable<T> LimitResults<T>(this IQueryable<T> query, int limit) where T : class
 {
        return query.Take(Math.Min(limit, 1000)); // Max 1000 results
    }
}

/// <summary>
/// Interface for entities with date tracking.
/// </summary>
public interface IDateEntity
{
    DateTime CreatedAt { get; set; }
}

/// <summary>
/// Database query optimization settings.
/// </summary>
public class QueryOptimizationSettings
{
    public int DefaultPageSize { get; set; } = 20;
 public int MaxPageSize { get; set; } = 100;
    public int MaxResultsLimit { get; set; } = 1000;
    public int QueryTimeoutSeconds { get; set; } = 30;
    public bool EnableQueryTiming { get; set; } = true;
    public bool EnableQueryCaching { get; set; } = true;
    public int CacheDurationMinutes { get; set; } = 5;
}
