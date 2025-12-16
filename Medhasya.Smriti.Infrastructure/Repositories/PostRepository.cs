using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Application.Search.Filters;
using Medhasya.Smriti.Application.Search.Models;
using Medhasya.Smriti.Domain.Entities;
using Medhasya.Smriti.Infrastructure.Persistence;

namespace Medhasya.Smriti.Infrastructure.Repositories;

/// <summary>
/// Repository for managing Post entities with optimized querying and caching.
/// Implements eager loading of related entities and cache invalidation strategies.
/// </summary>
public partial class PostRepository : GenericRepository<Post>, IPostRepository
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
    /// </summary>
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
           .Include(p => p.Comments.OrderByDescending(c => c.CreatedAt))
.Include(p => p.Likes)
         .AsNoTracking()
          .FirstOrDefaultAsync(p => p.Id == id);
        });
    }

    /// <summary>
    /// Retrieves posts created by a specific user with pagination.
    /// </summary>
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
.Include(p => p.Comments.Take(5))
           .Include(p => p.Likes)
      .OrderByDescending(p => p.CreatedAt)
          .Skip((page - 1) * pageSize)
                .Take(pageSize)
       .AsNoTracking()
       .ToListAsync();
        });
    }

    /// <summary>
    /// Retrieves the user's feed - posts from the user and their connections.
    /// OPTIMIZED: Pre-fetch connection IDs to avoid complex subqueries
    /// </summary>
    public async Task<IReadOnlyList<Post>> GetFeedForUserAsync(Guid userId, int page = 1, int pageSize = 10)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("UserId cannot be empty", nameof(userId));

        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;

        var cacheKey = $"{CacheKeyPrefix}Feed_{userId}_Page_{page}_Size_{pageSize}";
        return await _cache.GetOrCreateAsync(cacheKey, async entry =>
        {
            entry.SetAbsoluteExpiration(TimeSpan.FromMinutes(2));
            entry.SetPriority(CacheItemPriority.Normal);

            // Step 1: Get connected user IDs (much faster than subquery)
            var connectedUserIds = await _context.Set<Connection>()
                .Where(c => (c.RequesterId == userId || c.ReceiverId == userId) 
                    && c.Status == ConnectionStatus.Accepted)
                .Select(c => c.RequesterId == userId ? c.ReceiverId : c.RequesterId)
                .Distinct()
                .ToListAsync();

            // Add current user to the list
            connectedUserIds.Add(userId);

            // Step 2: Get posts from these users (simple IN clause - very fast)
            return await _dbSet
                .Where(p => connectedUserIds.Contains(p.UserId))
                .Include(p => p.User)
                .Include(p => p.Comments.Take(3))  // Reduced from 5 to 3 for performance
                .Include(p => p.Likes)
                .AsSplitQuery()
                .OrderByDescending(p => p.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .AsNoTracking()
                .ToListAsync();
        });
    }

    /// <summary>
    /// Searches posts by content and user names.
    /// </summary>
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
       .Include(p => p.Comments.Take(5))
 .Include(p => p.Likes)
            .OrderByDescending(p => p.CreatedAt)
       .Skip((page - 1) * pageSize)
 .Take(pageSize)
     .AsNoTracking()
            .ToListAsync();
    }

    /// <summary>
    /// Adds a new post with transaction support and cache invalidation.
    /// </summary>
    public override async Task<Post> AddAsync(Post entity)
    {
        if (entity == null)
    throw new ArgumentNullException(nameof(entity));

        var strategy = _context.Database.CreateExecutionStrategy();
        return await strategy.ExecuteAsync(async () =>
        {
    entity.CreatedAt = DateTime.UtcNow;
            await _dbSet.AddAsync(entity);
          await _context.SaveChangesAsync();
          await InvalidateUserPostsCacheAsync(entity.UserId);
          return entity;
        });
    }

    /// <summary>
    /// Updates an existing post with transaction support and cache invalidation.
    /// </summary>
    public override async Task UpdateAsync(Post entity)
    {
        if (entity == null)
            throw new ArgumentNullException(nameof(entity));

        var existingPost = await _dbSet.FindAsync(entity.Id)
            ?? throw new KeyNotFoundException($"Post with ID {entity.Id} not found");

        var strategy = _context.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
        {
 existingPost.Content = entity.Content;
    existingPost.MediaUrl = entity.MediaUrl;
            existingPost.UpdatedAt = DateTime.UtcNow;
  await _context.SaveChangesAsync();
        await InvalidatePostCacheAsync(entity);
            return (object?)null;
        });
    }

    /// <summary>
    /// Deletes a post with transaction support and cache invalidation.
    /// </summary>
    public override async Task DeleteAsync(Post entity)
    {
        if (entity == null)
            throw new ArgumentNullException(nameof(entity));

        var strategy = _context.Database.CreateExecutionStrategy();
  await strategy.ExecuteAsync(async () =>
     {
            _dbSet.Remove(entity);
await _context.SaveChangesAsync();
       await InvalidatePostCacheAsync(entity);
            return (object?)null;
   });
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

        await Task.CompletedTask;
    }

    private async Task InvalidateUserPostsCacheAsync(Guid userId)
    {
   _cache.Remove($"{CacheKeyPrefix}User_{userId}");
      await Task.CompletedTask;
    }

    public async Task<(IReadOnlyList<Post> Items, int Total)> SearchPostsAsync(PostSearchFilter filter)
    {
    var query = _dbSet.AsQueryable();

if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
 {
    var searchLower = filter.SearchTerm.ToLower();
query = query.Where(p => EF.Functions.Like(p.Content.ToLower(), $"%{searchLower}%"));
        }

        if (filter.StartDate.HasValue)
    query = query.Where(p => p.CreatedAt >= filter.StartDate.Value);

        if (filter.EndDate.HasValue)
       query = query.Where(p => p.CreatedAt <= filter.EndDate.Value);

        if (filter.MinLikes > 0)
   query = query.Where(p => p.Likes != null && p.Likes.Count >= filter.MinLikes);

        if (filter.MinComments > 0)
      query = query.Where(p => p.Comments != null && p.Comments.Count >= filter.MinComments);

 if (filter.AuthorId.HasValue && filter.AuthorId != Guid.Empty)
query = query.Where(p => p.UserId == filter.AuthorId.Value);

        var total = await query.CountAsync();

        query = filter.SortBy switch
        {
            SearchSortOrder.MostRecent => query.OrderByDescending(p => p.CreatedAt),
     SearchSortOrder.MostLiked => query.OrderByDescending(p => p.Likes != null ? p.Likes.Count : 0),
   SearchSortOrder.MostCommented => query.OrderByDescending(p => p.Comments != null ? p.Comments.Count : 0),
 _ => query.OrderByDescending(p => p.CreatedAt)
        };

        var items = await query
            .AsNoTracking()
 .Include(p => p.User)
            .Include(p => p.Likes)
.Include(p => p.Comments)
   .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return (items.AsReadOnly(), total);
    }

    public async Task<IReadOnlyList<string>> GetHashtagSuggestionsAsync(string searchTerm, int maxResults)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
   return Array.Empty<string>();

        var searchLower = searchTerm.ToLower();
      var posts = await _dbSet
            .AsNoTracking()
            .Select(p => p.Content)
      .Take(1000)
  .ToListAsync();

var hashtags = new HashSet<string>();
        var hashtagPattern = @"#\w+";

        foreach (var content in posts)
      {
            if (string.IsNullOrEmpty(content))
      continue;

            var matches = System.Text.RegularExpressions.Regex.Matches(content, hashtagPattern);
   foreach (System.Text.RegularExpressions.Match match in matches)
       {
      var tag = match.Value.ToLower();
           if (tag.Contains(searchLower))
         hashtags.Add(tag);
      }
        }

   return hashtags.Take(maxResults).ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<(string Hashtag, int Count)>> GetTrendingHashtagsAsync(int limit)
    {
        var posts = await _dbSet
        .AsNoTracking()
  .OrderByDescending(p => p.CreatedAt)
            .Take(5000)
            .Select(p => p.Content)
            .ToListAsync();

        var hashtagCounts = new Dictionary<string, int>();
        var hashtagPattern = @"#\w+";

        foreach (var content in posts)
        {
        if (string.IsNullOrEmpty(content))
      continue;

          var matches = System.Text.RegularExpressions.Regex.Matches(content, hashtagPattern);
            foreach (System.Text.RegularExpressions.Match match in matches)
            {
         var tag = match.Value.ToLower();
          if (hashtagCounts.ContainsKey(tag))
  hashtagCounts[tag]++;
             else
          hashtagCounts[tag] = 1;
  }
        }

        return hashtagCounts
      .OrderByDescending(x => x.Value)
      .Take(limit)
    .Select(x => (x.Key, x.Value))
   .ToList()
  .AsReadOnly();
    }
}
