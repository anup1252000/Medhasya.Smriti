using Medhasya.Smriti.Application.Services;
using Medhasya.Smriti.Domain.SignalR.Messages;
using Medhasya.Smriti.Api.Hubs;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;

namespace Medhasya.Smriti.Api.Services;

/// <summary>
/// Implementation of presence broadcast service using SignalR
/// </summary>
public class PresenceBroadcastService : IPresenceBroadcastService
{
    private readonly IHubContext<PresenceHub> _hubContext;
    private readonly ILogger<PresenceBroadcastService> _logger;

    public PresenceBroadcastService(
 IHubContext<PresenceHub> hubContext,
        ILogger<PresenceBroadcastService> logger)
    {
        _hubContext = hubContext;
        _logger = logger;
    }

    public async Task BroadcastUserOnlineAsync(string userId, PresenceUpdate presenceUpdate)
    {
        try
        {
     await _hubContext.Clients.Group("presence-global")
      .SendAsync("UserOnline", presenceUpdate);
            _logger.LogInformation("User {UserId} online status broadcasted", userId);
  }
        catch (Exception ex)
        {
    _logger.LogError(ex, "Error broadcasting user online status for {UserId}", userId);
            throw;
        }
    }

    public async Task BroadcastUserOfflineAsync(string userId, PresenceUpdate presenceUpdate)
    {
 try
        {
         await _hubContext.Clients.Group("presence-global")
  .SendAsync("UserOffline", presenceUpdate);
       _logger.LogInformation("User {UserId} offline status broadcasted", userId);
        }
    catch (Exception ex)
        {
      _logger.LogError(ex, "Error broadcasting user offline status for {UserId}", userId);
     throw;
        }
    }

    public async Task BroadcastUserActivityAsync(string userId, string activity)
    {
   try
        {
            await _hubContext.Clients.Group("presence-global")
            .SendAsync("UserActivityUpdated", new { UserId = userId, Activity = activity, Timestamp = DateTime.UtcNow });
    _logger.LogInformation("User {UserId} activity broadcasted: {Activity}", userId, activity);
        }
      catch (Exception ex)
        {
  _logger.LogError(ex, "Error broadcasting user activity for {UserId}", userId);
throw;
        }
    }

    public async Task BroadcastLastSeenAsync(string userId, DateTime lastSeen)
    {
        try
    {
     await _hubContext.Clients.Group("presence-global")
        .SendAsync("UserLastSeenUpdated", new { UserId = userId, LastSeen = lastSeen });
      _logger.LogInformation("User {UserId} last seen broadcasted", userId);
        }
        catch (Exception ex)
        {
   _logger.LogError(ex, "Error broadcasting last seen for {UserId}", userId);
     throw;
        }
    }
}

/// <summary>
/// Implementation of engagement broadcast service using SignalR
/// </summary>
public class EngagementBroadcastService : IEngagementBroadcastService
{
    private readonly IHubContext<ReactionHub> _hubContext;
    private readonly ILogger<EngagementBroadcastService> _logger;

    public EngagementBroadcastService(
        IHubContext<ReactionHub> hubContext,
        ILogger<EngagementBroadcastService> logger)
    {
        _hubContext = hubContext;
        _logger = logger;
    }

    public async Task BroadcastLikeCountUpdateAsync(Guid postId, int likeCount)
    {
        try
        {
            await _hubContext.Clients.Group("engagement-global")
           .SendAsync("LikeCountUpdated", new { PostId = postId, LikeCount = likeCount, UpdatedAt = DateTime.UtcNow });
         _logger.LogInformation("Like count broadcasted for post {PostId}: {LikeCount}", postId, likeCount);
     }
        catch (Exception ex)
        {
         _logger.LogError(ex, "Error broadcasting like count for post {PostId}", postId);
            throw;
   }
    }

    public async Task BroadcastCommentCountUpdateAsync(Guid postId, int commentCount)
    {
     try
        {
  await _hubContext.Clients.Group("engagement-global")
    .SendAsync("CommentCountUpdated", new { PostId = postId, CommentCount = commentCount, UpdatedAt = DateTime.UtcNow });
_logger.LogInformation("Comment count broadcasted for post {PostId}: {CommentCount}", postId, commentCount);
 }
        catch (Exception ex)
     {
        _logger.LogError(ex, "Error broadcasting comment count for post {PostId}", postId);
 throw;
    }
    }

    public async Task BroadcastReactionAsync(Guid postId, string reactionType, int count)
    {
        try
        {
        await _hubContext.Clients.Group("engagement-global")
      .SendAsync("ReactionUpdated", new { PostId = postId, ReactionType = reactionType, Count = count, UpdatedAt = DateTime.UtcNow });
            _logger.LogInformation("Reaction broadcasted for post {PostId}: {ReactionType}={Count}", postId, reactionType, count);
        }
        catch (Exception ex)
        {
   _logger.LogError(ex, "Error broadcasting reaction for post {PostId}", postId);
       throw;
  }
    }

    public async Task BroadcastEngagementMetricsAsync(Guid postId, int likes, int comments, int shares)
    {
        try
        {
      await _hubContext.Clients.Group("engagement-global")
            .SendAsync("EngagementMetricsUpdated", new { PostId = postId, Likes = likes, Comments = comments, Shares = shares, UpdatedAt = DateTime.UtcNow });
        _logger.LogInformation("Engagement metrics broadcasted for post {PostId}", postId);
        }
        catch (Exception ex)
        {
          _logger.LogError(ex, "Error broadcasting engagement metrics for post {PostId}", postId);
          throw;
        }
    }
}
