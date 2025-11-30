using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;
using Medhasya.Smriti.Domain.SignalR.Messages;

namespace Medhasya.Smriti.Api.Hubs;

public class PresenceHub : Hub
{
    private readonly ILogger<PresenceHub> _logger;

    public PresenceHub(ILogger<PresenceHub> logger)
    {
    _logger = logger;
    }

    public override async Task OnConnectedAsync()
    {
 var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
 var userName = Context.User?.FindFirst(ClaimTypes.Name)?.Value ?? "Anonymous";

        if (!string.IsNullOrEmpty(userId))
        {
          await Groups.AddToGroupAsync(Context.ConnectionId, "presence-all");

       var presenceUpdate = new PresenceUpdate
            {
       UserId = Guid.Parse(userId),
       UserName = userName,
IsOnline = true,
   LastSeen = DateTime.UtcNow,
       CurrentActivity = "Online"
            };

            await Clients.Group("presence-all").SendAsync("UserOnline", presenceUpdate);
        _logger.LogInformation("User {UserId} came online", userId);
        }

        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var userName = Context.User?.FindFirst(ClaimTypes.Name)?.Value ?? "Anonymous";

        if (!string.IsNullOrEmpty(userId))
        {
       var presenceUpdate = new PresenceUpdate
            {
        UserId = Guid.Parse(userId),
    UserName = userName,
           IsOnline = false,
        LastSeen = DateTime.UtcNow
  };

    await Clients.Group("presence-all").SendAsync("UserOffline", presenceUpdate);
            _logger.LogInformation("User {UserId} went offline", userId);
        }

        await base.OnDisconnectedAsync(exception);
    }

    /// <summary>
    /// Update user presence status
    /// </summary>
    public async Task UpdatePresenceAsync(PresenceUpdate presenceUpdate)
    {
        await Clients.Group("presence-all").SendAsync("PresenceUpdated", presenceUpdate);
    }
}
