using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Domain.Entities;
using Medhasya.Smriti.Infrastructure.Persistence;

namespace Medhasya.Smriti.Infrastructure.Repositories;

public class FollowRepository : GenericRepository<Follow>, IFollowRepository
{
    private const string CacheKeyPrefix = "Follow_";

    public FollowRepository(ApplicationDbContext context, IMemoryCache cache)
        : base(context, cache)
    {
    }

    public async Task<Follow?> GetFollowAsync(Guid followerId, Guid followingId)
    {
  var cacheKey = $"{CacheKeyPrefix}{followerId}_{followingId}";
        
      return await _cache.GetOrCreateAsync(cacheKey, async entry =>
        {
entry.SetAbsoluteExpiration(TimeSpan.FromMinutes(5));
            
 return await _dbSet
    .FirstOrDefaultAsync(f => f.FollowerId == followerId && f.FollowingId == followingId);
});
    }

    public async Task<IReadOnlyList<Follow>> GetUserFollowersAsync(Guid userId, int page = 1, int pageSize = 20)
    {
        var cacheKey = $"{CacheKeyPrefix}Followers_{userId}_Page_{page}";

        return await _cache.GetOrCreateAsync(cacheKey, async entry =>
        {
            entry.SetAbsoluteExpiration(TimeSpan.FromMinutes(5));

 return await _dbSet
      .Where(f => f.FollowingId == userId && f.IsActive)
    .Include(f => f.Follower)
   .OrderByDescending(f => f.CreatedAt)
      .Skip((page - 1) * pageSize)
                .Take(pageSize)
     .ToListAsync();
        });
    }

    public async Task<IReadOnlyList<Follow>> GetUserFollowingAsync(Guid userId, int page = 1, int pageSize = 20)
    {
        var cacheKey = $"{CacheKeyPrefix}Following_{userId}_Page_{page}";

 return await _cache.GetOrCreateAsync(cacheKey, async entry =>
     {
          entry.SetAbsoluteExpiration(TimeSpan.FromMinutes(5));

     return await _dbSet
                .Where(f => f.FollowerId == userId && f.IsActive)
        .Include(f => f.Following)
       .OrderByDescending(f => f.CreatedAt)
        .Skip((page - 1) * pageSize)
         .Take(pageSize)
.ToListAsync();
        });
    }

    public async Task<int> GetFollowerCountAsync(Guid userId)
    {
      var cacheKey = $"{CacheKeyPrefix}FollowerCount_{userId}";

        return await _cache.GetOrCreateAsync(cacheKey, async entry =>
      {
   entry.SetAbsoluteExpiration(TimeSpan.FromMinutes(5));

      return await _dbSet
    .Where(f => f.FollowingId == userId && f.IsActive)
                .CountAsync();
        });
    }

    public async Task<int> GetFollowingCountAsync(Guid userId)
    {
        var cacheKey = $"{CacheKeyPrefix}FollowingCount_{userId}";

        return await _cache.GetOrCreateAsync(cacheKey, async entry =>
        {
   entry.SetAbsoluteExpiration(TimeSpan.FromMinutes(5));

   return await _dbSet
       .Where(f => f.FollowerId == userId && f.IsActive)
                .CountAsync();
   });
  }

    public async Task<bool> IsFollowingAsync(Guid followerId, Guid followingId)
    {
        var follow = await GetFollowAsync(followerId, followingId);
        return follow != null && follow.IsActive;
    }
}
