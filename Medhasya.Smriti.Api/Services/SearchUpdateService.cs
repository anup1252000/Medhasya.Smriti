using Microsoft.AspNetCore.SignalR;

namespace Medhasya.Smriti.Api.Services;

/// <summary>
/// Implementation of search update service for real-time search updates
/// </summary>
public class SearchUpdateService : ISearchUpdateService
{
    private readonly IHubContext<Hubs.SearchHub> _hubContext;
    private readonly ILogger<SearchUpdateService> _logger;

    public SearchUpdateService(
        IHubContext<Hubs.SearchHub> hubContext,
      ILogger<SearchUpdateService> logger)
    {
    _hubContext = hubContext;
     _logger = logger;
    }

    public async Task BroadcastTrendingTopicsAsync(IEnumerable<string> topics)
    {
        try
    {
            await _hubContext.Clients.Group("trending-topics")
     .SendAsync("TrendingTopicsUpdated", new
       {
     Topics = topics,
 UpdatedAt = DateTime.UtcNow
       });

   _logger.LogInformation("Trending topics broadcasted to {TopicCount} topics", topics.Count());
        }
    catch (Exception ex)
        {
   _logger.LogError(ex, "Error broadcasting trending topics");
 }
    }

    public async Task BroadcastTrendingHashtagsAsync(IEnumerable<string> hashtags)
    {
        try
        {
await _hubContext.Clients.Group("trending-hashtags")
       .SendAsync("TrendingHashtagsUpdated", new
          {
     Hashtags = hashtags,
             UpdatedAt = DateTime.UtcNow
           });

  _logger.LogInformation("Trending hashtags broadcasted to {HashtagCount} hashtags", hashtags.Count());
        }
    catch (Exception ex)
     {
 _logger.LogError(ex, "Error broadcasting trending hashtags");
        }
    }

    public async Task BroadcastNewMatchingPostAsync(string searchQuery, object post)
    {
        try
 {
         var groupName = $"search-{searchQuery.ToLower().Replace(" ", "-")}";
 
      await _hubContext.Clients.Group(groupName)
          .SendAsync("NewMatchingPost", new
  {
           SearchQuery = searchQuery,
     Post = post,
   FoundAt = DateTime.UtcNow
                });

     _logger.LogInformation("New matching post broadcasted for query: {SearchQuery}", searchQuery);
        }
   catch (Exception ex)
  {
      _logger.LogError(ex, "Error broadcasting new matching post for query: {SearchQuery}", searchQuery);
        }
    }

    public async Task BroadcastSearchResultsUpdateAsync(string searchQuery, int resultCount)
    {
        try
        {
            var groupName = $"search-{searchQuery.ToLower().Replace(" ", "-")}";
            
await _hubContext.Clients.Group(groupName)
      .SendAsync("SearchResultsUpdated", new
       {
   SearchQuery = searchQuery,
ResultCount = resultCount,
        UpdatedAt = DateTime.UtcNow
 });

     _logger.LogInformation("Search results updated for query: {SearchQuery}, count: {ResultCount}", searchQuery, resultCount);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error broadcasting search results update for query: {SearchQuery}", searchQuery);
        }
    }
}
