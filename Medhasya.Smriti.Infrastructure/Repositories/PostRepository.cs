using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Domain.Entities;
using Medhasya.Smriti.Infrastructure.Persistence;

namespace Medhasya.Smriti.Infrastructure.Repositories;

public class PostRepository : GenericRepository<Post>, IPostRepository
{
    private const string CacheKeyPrefix = "Post_";
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(5); // Shorter duration for posts

    public PostRepository(ApplicationDbContext context, IMemoryCache cache) 
        : base(context, cache)
    {
    }

    public override async Task<Post?> GetByIdAsync(Guid id)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Id cannot be empty", nameof(id));

        var cacheKey = $"{CacheKeyPrefix}{id}";
        return await _cache.GetOrCreateAsync(cacheKey, async entry =>
        {
            entry.SetAbsoluteExpiration(CacheDuration);
            entry.SetPriority(CacheItemPriority.High);
            
            return await _dbSet
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);
        });
    }

    public async Task<Post?> GetByIdWithDetailsAsync(Guid id)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Id cannot be empty", nameof(id));

        var cacheKey = $"{CacheKeyPrefix}Details_{id}";
        return await _cache.GetOrCreateAsync(cacheKey, async entry =>
        {
            entry.SetAbsoluteExpiration(CacheDuration);
            entry.SetPriority(CacheItemPriority.Normal);
            
            return await _dbSet
                .Include(p => p.User)
                .Include(p => p.Comments
                    .OrderByDescending(c => c.CreatedAt))
                    .ThenInclude(c => c.User)
                .Include(p => p.Likes)
                    .ThenInclude(l => l.User)
                .AsNoTracking()
                .AsSplitQuery()
                .FirstOrDefaultAsync(p => p.Id == id);
        });
    }

    public async Task<IReadOnlyList<Post>> GetByUserIdAsync(Guid userId, int page = 1, int pageSize = 10)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("UserId cannot be empty", nameof(userId));

        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;

        var cacheKey = $"{CacheKeyPrefix}User_{userId}_Page_{page}_Size_{pageSize}";
        return await _cache.GetOrCreateAsync(cacheKey, async entry =>
        {
            entry.SetAbsoluteExpiration(CacheDuration);
            entry.SetPriority(CacheItemPriority.Normal);

            return await _dbSet
                .Where(p => p.UserId == userId)
                .Include(p => p.User)
                .Include(p => p.Comments
                    .OrderByDescending(c => c.CreatedAt)
                    .Take(5))
                    .ThenInclude(c => c.User)
                .Include(p => p.Likes)
                .OrderByDescending(p => p.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .AsNoTracking()
                .AsSplitQuery()
                .ToListAsync();
        });
    }

    public async Task<IReadOnlyList<Post>> GetFeedForUserAsync(Guid userId, int page = 1, int pageSize = 10)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("UserId cannot be empty", nameof(userId));

        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;

        var cacheKey = $"{CacheKeyPrefix}Feed_{userId}_Page_{page}_Size_{pageSize}";
        return await _cache.GetOrCreateAsync(cacheKey, async entry =>
        {
            entry.SetAbsoluteExpiration(TimeSpan.FromMinutes(2)); // Very short cache for feed
            entry.SetPriority(CacheItemPriority.Normal);

            // Get posts from the user and their connections
            return await _dbSet
                .Where(p => p.UserId == userId || 
                    p.User.Connections.Any(c => 
                        (c.RequesterId == userId || c.ReceiverId == userId) && 
                        c.Status == ConnectionStatus.Accepted))
                .Include(p => p.User)
                .Include(p => p.Comments
                    .OrderByDescending(c => c.CreatedAt)
                    .Take(5))
                    .ThenInclude(c => c.User)
                .Include(p => p.Likes)
                .OrderByDescending(p => p.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .AsNoTracking()
                .AsSplitQuery()
                .ToListAsync();
        });
    }

    public async Task<IReadOnlyList<Post>> SearchAsync(string searchTerm, int page = 1, int pageSize = 10)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return Array.Empty<Post>();

        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;

        searchTerm = searchTerm.ToLower();
        return await _dbSet
            .Where(p => 
                EF.Functions.Like(p.Content.ToLower(), $"%{searchTerm}%") ||
                EF.Functions.Like(p.User.FirstName.ToLower(), $"%{searchTerm}%") ||
                EF.Functions.Like(p.User.LastName.ToLower(), $"%{searchTerm}%"))
            .Include(p => p.User)
            .Include(p => p.Comments
                .OrderByDescending(c => c.CreatedAt)
                .Take(5))
                .ThenInclude(c => c.User)
            .Include(p => p.Likes)
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .AsNoTracking()
            .AsSplitQuery()
            .ToListAsync();
    }

    public override async Task<Post> AddAsync(Post entity)
    {
        if (entity == null)
            throw new ArgumentNullException(nameof(entity));

        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            entity.CreatedAt = DateTime.UtcNow;
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            await InvalidateUserPostsCacheAsync(entity.UserId);
            return entity;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public override async Task UpdateAsync(Post entity)
    {
        if (entity == null)
            throw new ArgumentNullException(nameof(entity));

        var existingPost = await _dbSet.FindAsync(entity.Id)
            ?? throw new KeyNotFoundException($"Post with ID {entity.Id} not found");

        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            existingPost.Content = entity.Content;
            existingPost.MediaUrl = entity.MediaUrl;
            existingPost.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            await InvalidatePostCacheAsync(entity);
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public override async Task DeleteAsync(Post entity)
    {
        if (entity == null)
            throw new ArgumentNullException(nameof(entity));

        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            _dbSet.Remove(entity);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            await InvalidatePostCacheAsync(entity);
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    private async Task InvalidatePostCacheAsync(Post post)
    {
        var keysToRemove = new[]
        {
            $"{CacheKeyPrefix}{post.Id}",
            $"{CacheKeyPrefix}Details_{post.Id}",
            $"{CacheKeyPrefix}User_{post.UserId}"
        };

        foreach (var key in keysToRemove)
        {
            _cache.Remove(key);
        }

        // Also invalidate feed cache for connected users
        var connectedUsers = await _context.Connections
            .Where(c => 
                (c.RequesterId == post.UserId || c.ReceiverId == post.UserId) &&
                c.Status == ConnectionStatus.Accepted)
            .Select(c => c.RequesterId == post.UserId ? c.ReceiverId : c.RequesterId)
            .ToListAsync();

        foreach (var userId in connectedUsers)
        {
            _cache.Remove($"{CacheKeyPrefix}Feed_{userId}");
        }

        await Task.CompletedTask;
    }

    private async Task InvalidateUserPostsCacheAsync(Guid userId)
    {
        // Find all cache keys that contain this user's posts and remove them
        var keysToRemove = GetCacheKeysStartingWith($"{CacheKeyPrefix}User_{userId}");
        foreach (var key in keysToRemove)
        {
            _cache.Remove(key);
        }

        // Also invalidate feed cache for connected users
        var connectedUsers = await _context.Connections
            .Where(c => 
                (c.RequesterId == userId || c.ReceiverId == userId) &&
                c.Status == ConnectionStatus.Accepted)
            .Select(c => c.RequesterId == userId ? c.ReceiverId : c.RequesterId)
            .ToListAsync();

        foreach (var connectedUserId in connectedUsers)
        {
            var feedKeys = GetCacheKeysStartingWith($"{CacheKeyPrefix}Feed_{connectedUserId}");
            foreach (var key in feedKeys)
            {
                _cache.Remove(key);
            }
        }
    }
}
