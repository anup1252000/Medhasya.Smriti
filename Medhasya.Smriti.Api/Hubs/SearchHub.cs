using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace Medhasya.Smriti.Api.Hubs;

/// <summary>
/// SignalR Hub for real-time search updates
/// </summary>
public class SearchHub : Hub
{
    private readonly ILogger<SearchHub> _logger;

    public SearchHub(ILogger<SearchHub> logger)
    {
 _logger = logger;
    }

    /// <summary>
    /// Subscribe to trending topics updates
    /// </summary>
    public async Task SubscribeToTrendingTopics()
    {
     try
      {
    await Groups.AddToGroupAsync(Context.ConnectionId, "trending-topics");
 _logger.LogInformation("User subscribed to trending topics");
   }
        catch (Exception ex)
   {
          _logger.LogError(ex, "Error subscribing to trending topics");
        }
    }

    /// <summary>
    /// Unsubscribe from trending topics updates
    /// </summary>
    public async Task UnsubscribeFromTrendingTopics()
  {
        try
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, "trending-topics");
        _logger.LogInformation("User unsubscribed from trending topics");
 }
        catch (Exception ex)
     {
    _logger.LogError(ex, "Error unsubscribing from trending topics");
        }
    }

    /// <summary>
    /// Subscribe to trending hashtags updates
    /// </summary>
    public async Task SubscribeToTrendingHashtags()
{
        try
        {
         await Groups.AddToGroupAsync(Context.ConnectionId, "trending-hashtags");
    _logger.LogInformation("User subscribed to trending hashtags");
        }
catch (Exception ex)
        {
 _logger.LogError(ex, "Error subscribing to trending hashtags");
        }
    }

 /// <summary>
    /// Unsubscribe from trending hashtags updates
    /// </summary>
    public async Task UnsubscribeFromTrendingHashtags()
    {
        try
 {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, "trending-hashtags");
       _logger.LogInformation("User unsubscribed from trending hashtags");
        }
 catch (Exception ex)
        {
  _logger.LogError(ex, "Error unsubscribing from trending hashtags");
      }
    }

    /// <summary>
    /// Subscribe to search query updates
    /// </summary>
    public async Task SubscribeToSearchQuery(string query)
    {
        try
        {
      var groupName = $"search-{query.ToLower().Replace(" ", "-")}";
  await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
       _logger.LogInformation("User subscribed to search query: {Query}", query);
        }
        catch (Exception ex)
     {
            _logger.LogError(ex, "Error subscribing to search query: {Query}", query);
        }
    }

    /// <summary>
    /// Unsubscribe from search query updates
    /// </summary>
    public async Task UnsubscribeFromSearchQuery(string query)
    {
        try
    {
    var groupName = $"search-{query.ToLower().Replace(" ", "-")}";
          await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
 _logger.LogInformation("User unsubscribed from search query: {Query}", query);
  }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error unsubscribing from search query: {Query}", query);
        }
    }

    public override async Task OnConnectedAsync()
    {
    var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        _logger.LogInformation("User {UserId} connected to SearchHub", userId);
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
   var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        _logger.LogInformation("User {UserId} disconnected from SearchHub", userId);
        await base.OnDisconnectedAsync(exception);
    }
}
