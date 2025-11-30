using Medhasya.Smriti.Application.Services;
using Medhasya.Smriti.Domain.SignalR.Messages;
using Medhasya.Smriti.Api.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace Medhasya.Smriti.Api.Services;

/// <summary>
/// Implementation of notification broadcast service using SignalR
/// </summary>
public class NotificationBroadcastService : INotificationBroadcastService
{
    private readonly IHubContext<NotificationHub> _hubContext;
    private readonly ILogger<NotificationBroadcastService> _logger;

    public NotificationBroadcastService(
  IHubContext<NotificationHub> hubContext,
   ILogger<NotificationBroadcastService> logger)
    {
  _hubContext = hubContext;
     _logger = logger;
    }

    public async Task SendNotificationToUserAsync(string userId, NotificationMessage notification)
{
        try
        {
 await _hubContext.Clients.Group($"user-{userId}")
            .SendAsync("ReceiveNotification", notification);
            _logger.LogInformation("Notification sent to user {UserId}", userId);
        }
  catch (Exception ex)
  {
  _logger.LogError(ex, "Error sending notification to user {UserId}", userId);
        throw;
    }
    }

    public async Task BroadcastNotificationAsync(NotificationMessage notification)
    {
        try
     {
     await _hubContext.Clients.All.SendAsync("ReceiveNotification", notification);
     _logger.LogInformation("Notification broadcasted to all users");
        }
        catch (Exception ex)
        {
  _logger.LogError(ex, "Error broadcasting notification");
            throw;
        }
    }
}

/// <summary>
/// Implementation of feed broadcast service using SignalR
/// </summary>
public class FeedBroadcastService : IFeedBroadcastService
{
    private readonly IHubContext<FeedHub> _hubContext;
    private readonly ILogger<FeedBroadcastService> _logger;

    public FeedBroadcastService(
        IHubContext<FeedHub> hubContext,
    ILogger<FeedBroadcastService> logger)
    {
      _hubContext = hubContext;
        _logger = logger;
    }

    public async Task BroadcastNewPostAsync(FeedUpdate feedUpdate)
    {
        try
        {
    await _hubContext.Clients.Group("feed-global")
         .SendAsync("ReceiveNewPost", feedUpdate);
            _logger.LogInformation("New post broadcasted for user {UserId}", feedUpdate.UserId);
        }
        catch (Exception ex)
    {
        _logger.LogError(ex, "Error broadcasting new post");
            throw;
        }
    }

    public async Task BroadcastPostUpdateAsync(FeedUpdate feedUpdate)
    {
        try
  {
            await _hubContext.Clients.Group("feed-global")
          .SendAsync("ReceivePostUpdate", feedUpdate);
       _logger.LogInformation("Post update broadcasted for post {PostId}", feedUpdate.PostId);
        }
catch (Exception ex)
        {
    _logger.LogError(ex, "Error broadcasting post update");
            throw;
      }
    }

    public async Task BroadcastPostDeleteAsync(Guid postId)
    {
        try
        {
            await _hubContext.Clients.Group("feed-global")
    .SendAsync("ReceivePostDelete", postId);
            _logger.LogInformation("Post delete broadcasted for post {PostId}", postId);
}
        catch (Exception ex)
        {
        _logger.LogError(ex, "Error broadcasting post delete");
            throw;
        }
  }

    public async Task BroadcastEngagementAsync(Guid postId, int likesCount, int commentsCount)
 {
        try
        {
            await _hubContext.Clients.Group("feed-global")
     .SendAsync("EngagementUpdated", new
         {
      PostId = postId,
    LikesCount = likesCount,
         CommentsCount = commentsCount,
UpdatedAt = DateTime.UtcNow
         });
            _logger.LogInformation("Engagement broadcasted for post {PostId}", postId);
        }
    catch (Exception ex)
        {
   _logger.LogError(ex, "Error broadcasting engagement");
   throw;
        }
    }
}
