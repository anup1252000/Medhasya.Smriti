using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace Medhasya.Smriti.Api.Hubs;

/// <summary>
/// SignalR Hub for real-time typing indicators
/// </summary>
public class TypingIndicatorHub : Hub
{
    private readonly ILogger<TypingIndicatorHub> _logger;

    public TypingIndicatorHub(ILogger<TypingIndicatorHub> logger)
  {
        _logger = logger;
    }

  /// <summary>
    /// Notify other users that this user is typing on a post
    /// </summary>
    public async Task NotifyTyping(string postId, string userName)
    {
    try
        {
       _logger.LogInformation("User {UserName} started typing on post {PostId}", userName, postId);
       
            // Broadcast to all except sender
            await Clients.Others.SendAsync("UserTyping", new
       {
    PostId = postId,
   UserName = userName,
             Timestamp = DateTime.UtcNow
  });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error notifying typing for post {PostId}", postId);
        }
    }

/// <summary>
  /// Notify other users that this user stopped typing
    /// </summary>
    public async Task NotifyStoppedTyping(string postId, string userName)
    {
        try
        {
            _logger.LogInformation("User {UserName} stopped typing on post {PostId}", userName, postId);
            
            // Broadcast to all except sender
     await Clients.Others.SendAsync("UserStoppedTyping", new
     {
         PostId = postId,
          UserName = userName,
      Timestamp = DateTime.UtcNow
     });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error notifying stop typing for post {PostId}", postId);
        }
}

    /// <summary>
    /// Join a typing group for a specific post
    /// </summary>
    public async Task JoinPostTypingGroup(string postId)
    {
        try
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"typing-{postId}");
            _logger.LogInformation("Connection {ConnectionId} joined typing group for post {PostId}", Context.ConnectionId, postId);
        }
        catch (Exception ex)
        {
      _logger.LogError(ex, "Error joining typing group for post {PostId}", postId);
        }
    }

    /// <summary>
    /// Leave a typing group for a specific post
    /// </summary>
    public async Task LeavePostTypingGroup(string postId)
    {
        try
        {
       await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"typing-{postId}");
        _logger.LogInformation("Connection {ConnectionId} left typing group for post {PostId}", Context.ConnectionId, postId);
        }
        catch (Exception ex)
        {
          _logger.LogError(ex, "Error leaving typing group for post {PostId}", postId);
        }
    }

    /// <summary>
    /// Notify typing in a specific post's group
    /// </summary>
    public async Task NotifyTypingInGroup(string postId, string userName)
    {
        try
        {
            await Clients.Group($"typing-{postId}").SendAsync("UserTypingInComment", new
         {
  PostId = postId,
     UserName = userName,
         Timestamp = DateTime.UtcNow
            });
  }
        catch (Exception ex)
        {
    _logger.LogError(ex, "Error notifying typing in group for post {PostId}", postId);
        }
    }

    public override async Task OnConnectedAsync()
    {
        var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        _logger.LogInformation("User {UserId} connected to TypingIndicatorHub", userId);
    await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        _logger.LogInformation("User {UserId} disconnected from TypingIndicatorHub", userId);
        await base.OnDisconnectedAsync(exception);
    }
}
