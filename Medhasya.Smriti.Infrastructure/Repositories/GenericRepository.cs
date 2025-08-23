using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Infrastructure.Persistence;

namespace Medhasya.Smriti.Infrastructure.Repositories;

public abstract class GenericRepository<T> : IRepository<T> where T : class
{
    protected readonly ApplicationDbContext _context;
    protected readonly DbSet<T> _dbSet;
    protected readonly IMemoryCache _cache;
    protected static readonly TimeSpan DefaultCacheDuration = TimeSpan.FromMinutes(30);

    protected GenericRepository(ApplicationDbContext context, IMemoryCache cache)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _cache = cache ?? throw new ArgumentNullException(nameof(cache));
        _dbSet = context.Set<T>();
    }

    public virtual async Task<T?> GetByIdAsync(Guid id)
    {
        return await _dbSet.FindAsync(id);
    }

    public virtual async Task<IReadOnlyList<T>> GetAllAsync()
    {
        return await _dbSet.ToListAsync();
    }

    public virtual async Task<T> AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public virtual async Task UpdateAsync(T entity)
    {
        _context.Entry(entity).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public virtual async Task DeleteAsync(T entity)
    {
        _dbSet.Remove(entity);
        await _context.SaveChangesAsync();
    }

    public virtual async Task<bool> ExistsAsync(Guid id)
    {
        return await _dbSet.FindAsync(id) != null;
    }

    protected static string GetCacheKey<TKey>(string prefix, TKey key) => $"{prefix}_{key}";

    protected IEnumerable<string> GetCacheKeysStartingWith(string prefix)
    {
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
