using Microsoft.AspNetCore.SignalR;
using Medhasya.Smriti.Api.Hubs;
using Medhasya.Smriti.Domain.SignalR.Messages;

namespace Medhasya.Smriti.Api.Services;

/// <summary>
/// Composite service for all SignalR real-time messaging
/// </summary>
public class SignalRService : ISignalRNotificationService, ISignalRFeedService, ISignalRPresenceService, ISignalRReactionService
{
    private readonly IHubContext<NotificationHub> _notificationHubContext;
    private readonly IHubContext<FeedHub> _feedHubContext;
    private readonly IHubContext<PresenceHub> _presenceHubContext;
    private readonly IHubContext<ReactionHub> _reactionHubContext;
    private readonly ILogger<SignalRService> _logger;

    public SignalRService(
      IHubContext<NotificationHub> notificationHubContext,
        IHubContext<FeedHub> feedHubContext,
IHubContext<PresenceHub> presenceHubContext,
    IHubContext<ReactionHub> reactionHubContext,
        ILogger<SignalRService> logger)
    {
        _notificationHubContext = notificationHubContext;
        _feedHubContext = feedHubContext;
        _presenceHubContext = presenceHubContext;
        _reactionHubContext = reactionHubContext;
    _logger = logger;
    }

    #region Notification Service Methods

    public async Task SendNotificationToUserAsync(string userId, NotificationMessage notification)
    {
        try
        {
            await _notificationHubContext.Clients.Group($"user-{userId}")
                .SendAsync("ReceiveNotification", notification);
            _logger.LogInformation("Notification {NotificationId} sent to user {UserId}", notification.Id, userId);
        }
   catch (Exception ex)
        {
        _logger.LogError(ex, "Error sending notification {NotificationId} to user {UserId}", notification.Id, userId);
        throw;
        }
    }

    public async Task BroadcastNotificationAsync(NotificationMessage notification)
    {
        try
 {
  await _notificationHubContext.Clients.All.SendAsync("ReceiveNotification", notification);
            _logger.LogInformation("Notification {NotificationId} broadcasted to all users", notification.Id);
        }
        catch (Exception ex)
    {
     _logger.LogError(ex, "Error broadcasting notification {NotificationId}", notification.Id);
            throw;
        }
    }

    public async Task QueueOfflineNotificationAsync(string userId, NotificationMessage notification)
    {
        _logger.LogInformation("Notification {NotificationId} queued for offline user {UserId}", notification.Id, userId);
        await Task.CompletedTask;
    }

    public async Task<IEnumerable<NotificationMessage>> GetPendingNotificationsAsync(string userId)
    {
  _logger.LogInformation("Retrieving pending notifications for user {UserId}", userId);
        await Task.CompletedTask;
        return Enumerable.Empty<NotificationMessage>();
    }

    public async Task MarkAsReadAsync(Guid notificationId)
    {
   try
        {
      await _notificationHubContext.Clients.All.SendAsync("NotificationRead", notificationId);
            _logger.LogInformation("Notification {NotificationId} marked as read", notificationId);
        }
        catch (Exception ex)
        {
    _logger.LogError(ex, "Error marking notification {NotificationId} as read", notificationId);
   throw;
     }
    }

    #endregion

    #region Feed Service Methods

    public async Task BroadcastNewPostAsync(FeedUpdate feedUpdate)
    {
   try
        {
  await _feedHubContext.Clients.Group("feed-global").SendAsync("ReceiveNewPost", feedUpdate);
 _logger.LogInformation("New post {PostId} broadcasted to feed", feedUpdate.PostId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error broadcasting new post {PostId}", feedUpdate.PostId);
         throw;
        }
    }

    public async Task BroadcastPostUpdateAsync(FeedUpdate feedUpdate)
    {
        try
        {
         await _feedHubContext.Clients.Group("feed-global").SendAsync("ReceivePostUpdate", feedUpdate);
            _logger.LogInformation("Post {PostId} update broadcasted", feedUpdate.PostId);
        }
        catch (Exception ex)
        {
  _logger.LogError(ex, "Error broadcasting post update {PostId}", feedUpdate.PostId);
          throw;
        }
    }

    public async Task BroadcastPostDeleteAsync(Guid postId)
    {
    try
        {
       await _feedHubContext.Clients.Group("feed-global").SendAsync("ReceivePostDelete", postId);
            _logger.LogInformation("Post {PostId} deletion broadcasted", postId);
   }
        catch (Exception ex)
        {
        _logger.LogError(ex, "Error broadcasting post deletion {PostId}", postId);
         throw;
        }
    }

    async Task ISignalRFeedService.BroadcastEngagementAsync(Guid postId, int likesCount, int commentsCount)
    {
        try
{
          await _feedHubContext.Clients.Group("feed-global")
   .SendAsync("EngagementUpdated", new { postId, likesCount, commentsCount });
            _logger.LogInformation("Engagement update for post {PostId}: {LikesCount} likes, {CommentsCount} comments", 
    postId, likesCount, commentsCount);
        }
     catch (Exception ex)
        {
         _logger.LogError(ex, "Error broadcasting engagement for post {PostId}", postId);
   throw;
        }
    }

    #endregion

    #region Presence Service Methods

    public async Task BroadcastUserOnlineAsync(PresenceUpdate presenceUpdate)
    {
        try
    {
            await _presenceHubContext.Clients.Group("presence-all").SendAsync("UserOnline", presenceUpdate);
       _logger.LogInformation("User {UserId} ({UserName}) came online", presenceUpdate.UserId, presenceUpdate.UserName);
        }
        catch (Exception ex)
        {
 _logger.LogError(ex, "Error broadcasting user online for {UserId}", presenceUpdate.UserId);
     throw;
        }
 }

    public async Task BroadcastUserOfflineAsync(PresenceUpdate presenceUpdate)
    {
        try
        {
            await _presenceHubContext.Clients.Group("presence-all").SendAsync("UserOffline", presenceUpdate);
            _logger.LogInformation("User {UserId} ({UserName}) went offline", presenceUpdate.UserId, presenceUpdate.UserName);
    }
        catch (Exception ex)
   {
        _logger.LogError(ex, "Error broadcasting user offline for {UserId}", presenceUpdate.UserId);
    throw;
      }
    }

    public async Task UpdatePresenceAsync(PresenceUpdate presenceUpdate)
    {
    try
        {
      await _presenceHubContext.Clients.Group("presence-all").SendAsync("PresenceUpdated", presenceUpdate);
 _logger.LogInformation("Presence updated for user {UserId}", presenceUpdate.UserId);
 }
        catch (Exception ex)
        {
  _logger.LogError(ex, "Error updating presence for {UserId}", presenceUpdate.UserId);
        throw;
        }
    }

    public async Task<IEnumerable<PresenceUpdate>> GetOnlineUsersAsync()
    {
   _logger.LogInformation("Retrieving online users list");
        await Task.CompletedTask;
        return Enumerable.Empty<PresenceUpdate>();
    }

    #endregion

    #region Reaction Service Methods

    public async Task BroadcastReactionAsync(ReactionUpdate reactionUpdate)
    {
      try
        {
            await _reactionHubContext.Clients.Group("reactions-global").SendAsync("ReceiveReaction", reactionUpdate);
            _logger.LogInformation("Reaction {ReactionType} broadcasted for post {PostId} by user {UserId}", 
          reactionUpdate.ReactionType, reactionUpdate.PostId, reactionUpdate.UserId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error broadcasting reaction for post {PostId}", reactionUpdate.PostId);
    throw;
        }
    }

    async Task ISignalRReactionService.BroadcastEngagementAsync(Guid postId, int likesCount, int commentsCount)
    {
        try
        {
     await _reactionHubContext.Clients.Group("reactions-global")
  .SendAsync("EngagementUpdated", new { postId, likesCount, commentsCount });
   _logger.LogInformation("Engagement update for post {PostId}: {LikesCount} likes, {CommentsCount} comments", 
        postId, likesCount, commentsCount);
        }
        catch (Exception ex)
{
         _logger.LogError(ex, "Error broadcasting engagement for post {PostId}", postId);
            throw;
 }
    }

    public async Task BroadcastLiveEngagementAsync(Guid postId, int newLikesCount)
    {
        try
        {
            await _reactionHubContext.Clients.Group("reactions-global")
      .SendAsync("LiveLikesCountUpdated", new { postId, newLikesCount });
      _logger.LogInformation("Live engagement updated for post {PostId}: {NewLikesCount} likes", postId, newLikesCount);
   }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error broadcasting live engagement for post {PostId}", postId);
   throw;
        }
    }

    #endregion
}
