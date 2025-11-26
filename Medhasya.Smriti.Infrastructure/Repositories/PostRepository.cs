using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Domain.Entities;
using Medhasya.Smriti.Infrastructure.Persistence;

namespace Medhasya.Smriti.Infrastructure.Repositories;

/// <summary>
/// Repository for managing Post entities with optimized querying and caching.
/// Implements eager loading of related entities and cache invalidation strategies.
/// </summary>
public class PostRepository : GenericRepository<Post>, IPostRepository
{
    private const string CacheKeyPrefix = "Post_";
    /// <summary>Cache duration for post data: 5 minutes. Shorter than default to keep feed fresh.</summary>
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(5);

    /// <summary>
    /// Initializes a new instance of the PostRepository.
    /// </summary>
    /// <param name="context">The Entity Framework DbContext.</param>
    /// <param name="cache">The memory cache for storing post data.</param>
    public PostRepository(ApplicationDbContext context, IMemoryCache cache) 
        : base(context, cache)
    {
    }

    /// <summary>
    /// Retrieves a post by ID with caching.
    /// </summary>
    /// <param name="id">The post ID.</param>
    /// <returns>The post if found; otherwise, null.</returns>
    /// <exception cref="ArgumentException">Thrown if ID is empty.</exception>
    public override async Task<Post?> GetByIdAsync(Guid id)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Id cannot be empty", nameof(id));

        var cacheKey = $"{CacheKeyPrefix}{id}";
        // Use cache-aside pattern with automatic expiration
        return await _cache.GetOrCreateAsync(cacheKey, async entry =>
        {
            entry.SetAbsoluteExpiration(CacheDuration);
            entry.SetPriority(CacheItemPriority.High);
  
            return await _dbSet
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);
        });
    }

    /// <summary>
    /// Retrieves a post with all related details (user, comments, likes).
    /// Includes eager loading of comments and likes with their associated users.
    /// </summary>
    /// <param name="id">The post ID.</param>
    /// <returns>The post with all details if found; otherwise, null.</returns>
    /// <exception cref="ArgumentException">Thrown if ID is empty.</exception>
    public async Task<Post?> GetByIdWithDetailsAsync(Guid id)
    {
        if (id == Guid.Empty)
          throw new ArgumentException("Id cannot be empty", nameof(id));

        var cacheKey = $"{CacheKeyPrefix}Details_{id}";
        // Cache posts with details for performance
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
                .AsSplitQuery()  // Use separate queries to avoid N+1 problem
                .FirstOrDefaultAsync(p => p.Id == id);
        });
    }

    /// <summary>
    /// Retrieves posts created by a specific user with pagination.
    /// </summary>
    /// <param name="userId">The user ID.</param>
    /// <param name="page">The page number (1-based).</param>
    /// <param name="pageSize">The number of posts per page.</param>
    /// <returns>A paginated list of posts by the user.</returns>
    /// <exception cref="ArgumentException">Thrown if userId is empty.</exception>
    public async Task<IReadOnlyList<Post>> GetByUserIdAsync(Guid userId, int page = 1, int pageSize = 10)
    {
      if (userId == Guid.Empty)
        throw new ArgumentException("UserId cannot be empty", nameof(userId));

        // Validate and normalize pagination parameters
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
          // Include limited number of recent comments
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

    /// <summary>
 /// Retrieves the user's feed - posts from the user and their connections.
 /// </summary>
    /// <param name="userId">The current user ID.</param>
    /// <param name="page">The page number (1-based).</param>
    /// <param name="pageSize">The number of posts per page.</param>
/// <returns>A paginated list of posts for the feed.</returns>
    /// <exception cref="ArgumentException">Thrown if userId is empty.</exception>
    public async Task<IReadOnlyList<Post>> GetFeedForUserAsync(Guid userId, int page = 1, int pageSize = 10)
{
      if (userId == Guid.Empty)
      throw new ArgumentException("UserId cannot be empty", nameof(userId));

        // Validate and normalize pagination parameters
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;

        var cacheKey = $"{CacheKeyPrefix}Feed_{userId}_Page_{page}_Size_{pageSize}";
        // Use shorter cache duration for feed to show fresh content
        return await _cache.GetOrCreateAsync(cacheKey, async entry =>
    {
            entry.SetAbsoluteExpiration(TimeSpan.FromMinutes(2));
          entry.SetPriority(CacheItemPriority.Normal);

      // Get posts from the user and their accepted connections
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

    /// <summary>
    /// Searches posts by content and user names.
 /// </summary>
    /// <param name="searchTerm">The search term to find in post content or author names.</param>
    /// <param name="page">The page number (1-based).</param>
    /// <param name="pageSize">The number of results per page.</param>
    /// <returns>A paginated list of posts matching the search term.</returns>
    public async Task<IReadOnlyList<Post>> SearchAsync(string searchTerm, int page = 1, int pageSize = 10)
    {
   // Return empty if search term is empty or whitespace
    if (string.IsNullOrWhiteSpace(searchTerm))
          return Array.Empty<Post>();

      // Validate and normalize pagination parameters
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;

        // Normalize search term to lowercase for case-insensitive search
        searchTerm = searchTerm.ToLower();
    
        // Search in post content and user names using SQL LIKE pattern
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

    /// <summary>
    /// Adds a new post with transaction support and cache invalidation.
    /// </summary>
    /// <param name="entity">The post to add.</param>
    /// <returns>The added post.</returns>
    /// <exception cref="ArgumentNullException">Thrown if entity is null.</exception>
    public override async Task<Post> AddAsync(Post entity)
    {
        if (entity == null)
            throw new ArgumentNullException(nameof(entity));

 // Use database transaction for consistency
        await using var transaction = await _context.Database.BeginTransactionAsync();
 try
        {
       // Set creation timestamp
          entity.CreatedAt = DateTime.UtcNow;
     await _dbSet.AddAsync(entity);
      await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            
          // Invalidate user's posts cache after adding
    await InvalidateUserPostsCacheAsync(entity.UserId);
     return entity;
    }
        catch
   {
      // Rollback on failure
            await transaction.RollbackAsync();
          throw;
      }
    }

    /// <summary>
    /// Updates an existing post with transaction support and cache invalidation.
    /// </summary>
    /// <param name="entity">The post with updated values.</param>
    /// <exception cref="ArgumentNullException">Thrown if entity is null.</exception>
    /// <exception cref="KeyNotFoundException">Thrown if the post is not found.</exception>
    public override async Task UpdateAsync(Post entity)
    {
        if (entity == null)
            throw new ArgumentNullException(nameof(entity));

        var existingPost = await _dbSet.FindAsync(entity.Id)
   ?? throw new KeyNotFoundException($"Post with ID {entity.Id} not found");

        // Use database transaction for consistency
        await using var transaction = await _context.Database.BeginTransactionAsync();
  try
        {
        // Update only the mutable properties
     existingPost.Content = entity.Content;
      existingPost.MediaUrl = entity.MediaUrl;
            existingPost.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
       await transaction.CommitAsync();
      
            // Invalidate post cache after updating
            await InvalidatePostCacheAsync(entity);
        }
        catch
        {
            // Rollback on failure
       await transaction.RollbackAsync();
            throw;
        }
    }

    /// <summary>
    /// Deletes a post with transaction support and cache invalidation.
    /// </summary>
  /// <param name="entity">The post to delete.</param>
    /// <exception cref="ArgumentNullException">Thrown if entity is null.</exception>
    public override async Task DeleteAsync(Post entity)
    {
        if (entity == null)
            throw new ArgumentNullException(nameof(entity));

        // Use database transaction for consistency
   await using var transaction = await _context.Database.BeginTransactionAsync();
        try
     {
            _dbSet.Remove(entity);
  await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            
    // Invalidate post cache after deletion
         await InvalidatePostCacheAsync(entity);
        }
 catch
      {
         // Rollback on failure
        await transaction.RollbackAsync();
            throw;
        }
    }

    /// <summary>
    /// Invalidates cache entries for a specific post and connected users' feeds.
    /// Ensures cache consistency across the system.
    /// </summary>
    /// <param name="post">The post that was modified.</param>
    private async Task InvalidatePostCacheAsync(Post post)
    {
        // Remove cached entries for this specific post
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

        // Also invalidate feed cache for connected users since their feed may include this post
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

    /// <summary>
    /// Invalidates all cache entries related to a user's posts and their connected users' feeds.
    /// Used after creating or modifying a user's post.
    /// </summary>
    /// <param name="userId">The user whose posts cache should be invalidated.</param>
    private async Task InvalidateUserPostsCacheAsync(Guid userId)
    {
        // Find and remove all cached posts by this user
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
