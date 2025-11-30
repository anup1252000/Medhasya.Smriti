using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Domain.Entities;
using Medhasya.Smriti.Infrastructure.Persistence;

namespace Medhasya.Smriti.Infrastructure.Repositories;

/// <summary>
/// Repository for comment data access operations.
/// Implements caching for frequently accessed comments.
/// </summary>
public class CommentRepository : GenericRepository<Comment>, ICommentRepository
{
    public CommentRepository(ApplicationDbContext context, IMemoryCache cache) 
    : base(context, cache) { }

    /// <summary>
    /// Retrieves all comments for a specific post with pagination.
    /// Comments are ordered by creation date (newest first).
    /// </summary>
    public async Task<IReadOnlyList<Comment>> GetByPostIdAsync(Guid postId, int page = 1, int pageSize = 10)
    {
        var cacheKey = $"comments_post_{postId}_page_{page}_size_{pageSize}";
  
        if (_cache.TryGetValue(cacheKey, out IReadOnlyList<Comment>? cachedComments))
 {
  return cachedComments ?? new List<Comment>().AsReadOnly();
  }

        var skip = (page - 1) * pageSize;
  var comments = await _context.Comments
            .Where(c => c.PostId == postId)
            .Include(c => c.User)
.OrderByDescending(c => c.CreatedAt)
    .Skip(skip)
 .Take(pageSize)
          .ToListAsync();

        var cacheOptions = new MemoryCacheEntryOptions()
     .SetSlidingExpiration(TimeSpan.FromMinutes(5));
        
        _cache.Set(cacheKey, comments.AsReadOnly(), cacheOptions);
      
      return comments.AsReadOnly();
    }

    /// <summary>
    /// Retrieves all comments by a specific user with pagination.
    /// </summary>
    public async Task<IReadOnlyList<Comment>> GetByUserIdAsync(Guid userId, int page = 1, int pageSize = 10)
    {
   var cacheKey = $"comments_user_{userId}_page_{page}_size_{pageSize}";
        
        if (_cache.TryGetValue(cacheKey, out IReadOnlyList<Comment>? cachedComments))
        {
            return cachedComments ?? new List<Comment>().AsReadOnly();
        }

        var skip = (page - 1) * pageSize;
        var comments = await _context.Comments
            .Where(c => c.UserId == userId)
        .Include(c => c.Post)
            .OrderByDescending(c => c.CreatedAt)
            .Skip(skip)
            .Take(pageSize)
            .ToListAsync();

var cacheOptions = new MemoryCacheEntryOptions()
            .SetSlidingExpiration(TimeSpan.FromMinutes(5));
        
        _cache.Set(cacheKey, comments.AsReadOnly(), cacheOptions);
        
      return comments.AsReadOnly();
    }

    /// <summary>
    /// Retrieves a comment with its related user and post information.
    /// </summary>
    public async Task<Comment?> GetByIdWithDetailsAsync(Guid id)
    {
        var cacheKey = $"comment_{id}_details";
    
        if (_cache.TryGetValue(cacheKey, out Comment? cachedComment))
  {
            return cachedComment;
        }

 var comment = await _context.Comments
            .Include(c => c.User)
            .Include(c => c.Post)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (comment != null)
     {
      var cacheOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromMinutes(5));
        
            _cache.Set(cacheKey, comment, cacheOptions);
        }

     return comment;
    }

    /// <summary>
    /// Gets the count of comments for a specific post.
  /// </summary>
    public async Task<int> GetCommentCountAsync(Guid postId)
    {
var cacheKey = $"comment_count_{postId}";
        
   if (_cache.TryGetValue(cacheKey, out int cachedCount))
        {
 return cachedCount;
        }

    var count = await _context.Comments
    .Where(c => c.PostId == postId)
        .CountAsync();

        var cacheOptions = new MemoryCacheEntryOptions()
            .SetSlidingExpiration(TimeSpan.FromMinutes(5));
        
        _cache.Set(cacheKey, count, cacheOptions);
    
        return count;
    }

    /// <summary>
    /// Gets all comments for a specific post without pagination.
    /// Used for getting comment count and full lists.
    /// </summary>
    public async Task<IReadOnlyList<Comment>> GetCommentsByPostIdAsync(Guid postId)
  {
        var cacheKey = $"comments_post_{postId}_all";
        
        if (_cache.TryGetValue(cacheKey, out IReadOnlyList<Comment>? cachedComments))
        {
         return cachedComments ?? new List<Comment>().AsReadOnly();
        }

        var comments = await _context.Comments
   .Where(c => c.PostId == postId)
    .Include(c => c.User)
          .OrderByDescending(c => c.CreatedAt)
  .ToListAsync();

      var cacheOptions = new MemoryCacheEntryOptions()
       .SetSlidingExpiration(TimeSpan.FromMinutes(5));
  
        _cache.Set(cacheKey, comments.AsReadOnly(), cacheOptions);
        
     return comments.AsReadOnly();
    }
}
