using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Domain.Entities;
using Medhasya.Smriti.Infrastructure.Persistence;

namespace Medhasya.Smriti.Infrastructure.Repositories;

/// <summary>
/// Repository for managing Like entities.
/// Provides CRUD operations for post likes with caching support.
/// </summary>
public class LikeRepository : GenericRepository<Like>, ILikeRepository
{
    /// <summary>
    /// Initializes a new instance of the LikeRepository.
    /// </summary>
    /// <param name="context">The Entity Framework DbContext.</param>
    /// <param name="cache">The memory cache for storing like data.</param>
    public LikeRepository(ApplicationDbContext context, IMemoryCache cache) 
        : base(context, cache) { }

    /// <summary>
    /// Gets all likes for a specific post with user information
    /// </summary>
    public async Task<IReadOnlyList<Like>> GetLikesForPostAsync(Guid postId)
    {
        return await _dbSet
            .Where(l => l.PostId == postId)
            .Include(l => l.User)
            .OrderByDescending(l => l.CreatedAt)
            .AsNoTracking()
            .ToListAsync();
    }

    /// <summary>
    /// Gets like count for a post
    /// </summary>
    public async Task<int> GetLikeCountAsync(Guid postId)
    {
        return await _dbSet.CountAsync(l => l.PostId == postId);
    }

    /// <summary>
    /// Checks if a user has liked a post
    /// </summary>
    public async Task<bool> HasUserLikedPostAsync(Guid postId, Guid userId)
    {
        return await _dbSet.AnyAsync(l => l.PostId == postId && l.UserId == userId);
    }

    /// <summary>
    /// Gets a specific like by post and user
    /// </summary>
    public async Task<Like?> GetLikeAsync(Guid postId, Guid userId)
    {
        return await _dbSet.FirstOrDefaultAsync(l => l.PostId == postId && l.UserId == userId);
    }
}
