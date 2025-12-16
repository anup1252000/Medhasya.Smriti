using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Infrastructure.Persistence;

namespace Medhasya.Smriti.Infrastructure.Repositories;

/// <summary>
/// Generic base repository providing common CRUD operations for all entities.
/// Implements the Repository pattern with memory caching support for improved performance.
/// </summary>
/// <typeparam name="T">The entity type managed by this repository.</typeparam>
public abstract class GenericRepository<T> : IRepository<T> where T : class
{
    protected readonly ApplicationDbContext _context;
    protected readonly DbSet<T> _dbSet;
    protected readonly IMemoryCache _cache;
    /// <summary>Default cache duration for cached items: 30 minutes.</summary>
    protected static readonly TimeSpan DefaultCacheDuration = TimeSpan.FromMinutes(30);

    /// <summary>
    /// Initializes a new instance of the GenericRepository class.
    /// </summary>
    /// <param name="context">The Entity Framework DbContext for database operations.</param>
    /// <param name="cache">The IMemoryCache for caching frequently accessed data.</param>
    /// <exception cref="ArgumentNullException">Thrown if context or cache is null.</exception>
    protected GenericRepository(ApplicationDbContext context, IMemoryCache cache)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _cache = cache ?? throw new ArgumentNullException(nameof(cache));
        _dbSet = context.Set<T>();
    }

    /// <summary>
    /// Retrieves an entity by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the entity.</param>
    /// <returns>The entity if found; otherwise, null.</returns>
    public virtual async Task<T?> GetByIdAsync(Guid id)
    {
        return await _dbSet.FindAsync(id);
    }

    /// <summary>
    /// Retrieves all entities from the database.
    /// </summary>
    /// <returns>A read-only list of all entities.</returns>
    public virtual async Task<IReadOnlyList<T>> GetAllAsync()
    {
        return await _dbSet.ToListAsync();
    }

    /// <summary>
    /// Adds a new entity to the database and persists the changes.
    /// </summary>
    /// <param name="entity">The entity to add.</param>
    /// <returns>The added entity.</returns>
    public virtual async Task<T> AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    /// <summary>
    /// Updates an existing entity and persists the changes to the database.
    /// </summary>
    /// <param name="entity">The entity with updated values.</param>
    public virtual async Task UpdateAsync(T entity)
    {
        // Mark the entity as modified and save changes
        _context.Entry(entity).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Deletes an entity from the database and persists the changes.
    /// </summary>
    /// <param name="entity">The entity to delete.</param>
    public virtual async Task DeleteAsync(T entity)
    {
        _dbSet.Remove(entity);
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Checks if an entity exists by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the entity.</param>
    /// <returns>True if the entity exists; otherwise, false.</returns>
    public virtual async Task<bool> ExistsAsync(Guid id)
    {
        return await _dbSet.FindAsync(id) != null;
    }

    /// <summary>
    /// Generates a cache key from a prefix and key value.
    /// </summary>
    /// <param name="prefix">The cache key prefix (usually the entity type name).</param>
    /// <param name="key">The specific key value (usually the entity ID).</param>
    /// <returns>A formatted cache key string.</returns>
    protected static string GetCacheKey<TKey>(string prefix, TKey key) => $"{prefix}_{key}";

    /// <summary>
    /// Retrieves all cache keys that start with the specified prefix.
    /// This is used for cache invalidation strategies.
    /// </summary>
    /// <param name="prefix">The prefix to search for in cache keys.</param>
    /// <returns>An enumerable of cache keys matching the prefix.</returns>
    protected IEnumerable<string> GetCacheKeysStartingWith(string prefix)
    {
        // Attempt to access internal MemoryCache entries collection via reflection
        // This allows us to enumerate and invalidate cache entries by prefix
        if (_cache is MemoryCache memoryCache)
        {
            var field = typeof(MemoryCache).GetProperty("EntriesCollection", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var collection = field?.GetValue(memoryCache) as dynamic;

            if (collection != null)
            {
                var keys = new List<string>();
                foreach (var item in collection)
                {
                    var methodInfo = item.GetType().GetProperty("Key");
                    var key = methodInfo?.GetValue(item) as string;
                    // Add keys that match the prefix
                    if (key?.StartsWith(prefix) == true)
                    {
                        keys.Add(key);
                    }
                }
                return keys;
            }
        }
        return Array.Empty<string>();
    }
}
