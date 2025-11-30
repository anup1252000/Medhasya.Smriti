using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;
using Medhasya.Smriti.Domain.SignalR.Messages;

namespace Medhasya.Smriti.Api.Hubs;

public class FeedHub : Hub
{
  private readonly ILogger<FeedHub> _logger;

    public FeedHub(ILogger<FeedHub> logger)
    {
    _logger = logger;
    }

    public override async Task OnConnectedAsync()
    {
        var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!string.IsNullOrEmpty(userId))
      {
  await Groups.AddToGroupAsync(Context.ConnectionId, "feed-global");
     await Groups.AddToGroupAsync(Context.ConnectionId, $"user-feed-{userId}");
            _logger.LogInformation("User {UserId} connected to feed", userId);
        }

        await base.OnConnectedAsync();
    }

    /// <summary>
    /// Broadcast new post to all users
    /// </summary>
    public async Task BroadcastNewPostAsync(FeedUpdate feedUpdate)
    {
        await Clients.Group("feed-global").SendAsync("ReceiveNewPost", feedUpdate);
    }

    /// <summary>
    /// Broadcast post update to all users
    /// </summary>
    public async Task BroadcastPostUpdateAsync(FeedUpdate feedUpdate)
    {
        await Clients.Group("feed-global").SendAsync("ReceivePostUpdate", feedUpdate);
    }

    /// <summary>
    /// Broadcast post deletion
    /// </summary>
    public async Task BroadcastPostDeleteAsync(Guid postId)
    {
  await Clients.Group("feed-global").SendAsync("ReceivePostDelete", postId);
 }
}
