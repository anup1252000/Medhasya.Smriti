namespace Medhasya.Smriti.Application.Caching;

/// <summary>
/// OPTIMIZATION: Query result caching interface for application layer.
/// Provides abstraction to avoid Infrastructure dependency in Application layer.
/// </summary>
public interface IQueryCacheService
{
    /// <summary>
    /// Gets a value from cache or executes the query if not cached.
    /// </summary>
    Task<T?> GetOrSetAsync<T>(string cacheKey, Func<Task<T?>> factory, TimeSpan? duration = null) where T : class;

    /// <summary>
    /// Invalidates a cache entry.
    /// </summary>
    void Invalidate(string cacheKey);

    /// <summary>
  /// Invalidates all cache entries matching a pattern.
    /// </summary>
    void InvalidateByPattern(string pattern);
}
