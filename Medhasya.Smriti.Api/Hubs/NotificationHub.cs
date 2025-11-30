using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;
using Medhasya.Smriti.Domain.SignalR.Messages;

namespace Medhasya.Smriti.Api.Hubs;

public class NotificationHub : Hub
{
    private readonly ILogger<NotificationHub> _logger;

    public NotificationHub(ILogger<NotificationHub> logger)
    {
        _logger = logger;
    }

    public override async Task OnConnectedAsync()
    {
        var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    var connectionId = Context.ConnectionId;

      if (!string.IsNullOrEmpty(userId))
        {
  await Groups.AddToGroupAsync(connectionId, $"user-{userId}");
     _logger.LogInformation("User {UserId} connected with connection {ConnectionId}", userId, connectionId);
  }

        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var connectionId = Context.ConnectionId;

        _logger.LogInformation("User {UserId} disconnected from {ConnectionId}. Exception: {Exception}", 
    userId, connectionId, exception?.Message);

        await base.OnDisconnectedAsync(exception);
    }

    /// <summary>
    /// Send a notification to a specific user
    /// </summary>
    public async Task SendNotificationAsync(string userId, NotificationMessage notification)
    {
        await Clients.Group($"user-{userId}")
       .SendAsync("ReceiveNotification", notification);

        _logger.LogInformation("Notification sent to user {UserId}", userId);
    }

    /// <summary>
    /// Broadcast notification to all connected clients
    /// </summary>
    public async Task BroadcastNotificationAsync(NotificationMessage notification)
    {
        await Clients.All.SendAsync("ReceiveNotification", notification);
    }

    /// <summary>
    /// Mark notification as read
    /// </summary>
    public async Task MarkAsReadAsync(Guid notificationId)
    {
     await Clients.Others.SendAsync("NotificationRead", notificationId);
    }
}
