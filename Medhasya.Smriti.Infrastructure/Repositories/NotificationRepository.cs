using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Domain.Entities;
using Medhasya.Smriti.Infrastructure.Persistence;

namespace Medhasya.Smriti.Infrastructure.Repositories;

public class NotificationRepository : GenericRepository<Notification>, INotificationRepository
{
    private const string CacheKeyPrefix = "Notification_";

    public NotificationRepository(ApplicationDbContext context, IMemoryCache cache)
        : base(context, cache)
    {
    }

  public async Task<IReadOnlyList<Notification>> GetUserNotificationsAsync(
  Guid userId,
        bool unreadOnly = false,
        int page = 1,
     int pageSize = 20)
    {
var cacheKey = $"{CacheKeyPrefix}User_{userId}_Unread_{unreadOnly}_Page_{page}";

   return await _cache.GetOrCreateAsync(cacheKey, async entry =>
    {
   entry.SetAbsoluteExpiration(TimeSpan.FromMinutes(5));

         var query = _dbSet
       .Where(n => n.ReceiverId == userId);

         if (unreadOnly)
            query = query.Where(n => !n.IsRead);

   return await query
   .OrderByDescending(n => n.CreatedAt)
            .Skip((page - 1) * pageSize)
    .Take(pageSize)
         .ToListAsync();
     });
    }

    public async Task<int> GetUnreadCountAsync(Guid userId)
    {
  var cacheKey = $"{CacheKeyPrefix}UnreadCount_{userId}";

   return await _cache.GetOrCreateAsync(cacheKey, async entry =>
        {
         entry.SetAbsoluteExpiration(TimeSpan.FromMinutes(1));

  return await _dbSet
  .Where(n => n.ReceiverId == userId && !n.IsRead)
    .CountAsync();
    });
    }

    public async Task MarkAllAsReadAsync(Guid userId)
    {
    var strategy = _context.Database.CreateExecutionStrategy();
 await strategy.ExecuteAsync(async () =>
        {
 var notifications = await _dbSet
        .Where(n => n.ReceiverId == userId && !n.IsRead)
   .ToListAsync();

    foreach (var notification in notifications)
           {
       notification.IsRead = true;
        notification.ReadAt = DateTime.UtcNow;
  }

      await _context.SaveChangesAsync();
       await InvalidateUserNotificationCacheAsync(userId);
    return (object?)null;
        });
    }

    public async Task DeleteAllUserNotificationsAsync(Guid userId)
    {
        var strategy = _context.Database.CreateExecutionStrategy();
  await strategy.ExecuteAsync(async () =>
      {
        var notifications = await _dbSet
           .Where(n => n.ReceiverId == userId)
         .ToListAsync();

           _dbSet.RemoveRange(notifications);
   await _context.SaveChangesAsync();
     await InvalidateUserNotificationCacheAsync(userId);
        return (object?)null;
     });
    }

   private async Task InvalidateUserNotificationCacheAsync(Guid userId)
    {
        var keys = new[]
{
           $"{CacheKeyPrefix}User_{userId}",
      $"{CacheKeyPrefix}UnreadCount_{userId}"
        };

     foreach (var key in keys)
  {
          _cache.Remove(key);
       }

      await Task.CompletedTask;
    }
}
