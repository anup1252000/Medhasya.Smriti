using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;
using Medhasya.Smriti.Domain.SignalR.Messages;

namespace Medhasya.Smriti.Api.Hubs;

public class ReactionHub : Hub
{
    private readonly ILogger<ReactionHub> _logger;

    public ReactionHub(ILogger<ReactionHub> logger)
    {
        _logger = logger;
    }

    public override async Task OnConnectedAsync()
    {
 await Groups.AddToGroupAsync(Context.ConnectionId, "reactions-global");
      await base.OnConnectedAsync();
    }

    /// <summary>
    /// Broadcast reaction update to all users
    /// </summary>
    public async Task BroadcastReactionAsync(ReactionUpdate reactionUpdate)
    {
  await Clients.Group("reactions-global").SendAsync("ReceiveReaction", reactionUpdate);
        _logger.LogInformation("Reaction broadcasted for post {PostId}", reactionUpdate.PostId);
    }

    /// <summary>
    /// Broadcast engagement update
    /// </summary>
    public async Task BroadcastEngagementAsync(Guid postId, int likesCount, int commentsCount)
    {
        await Clients.Group("reactions-global")
    .SendAsync("EngagementUpdated", new { postId, likesCount, commentsCount });
    }
}
