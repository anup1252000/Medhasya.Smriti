namespace Medhasya.Smriti.Api.Services;

/// <summary>
/// Service interface for broadcasting search updates in real-time
/// </summary>
public interface ISearchUpdateService
{
    /// <summary>
  /// Broadcast trending topics to all subscribed users
    /// </summary>
  Task BroadcastTrendingTopicsAsync(IEnumerable<string> topics);

    /// <summary>
    /// Broadcast trending hashtags to all subscribed users
    /// </summary>
    Task BroadcastTrendingHashtagsAsync(IEnumerable<string> hashtags);

    /// <summary>
    /// Broadcast new post matching a search query
    /// </summary>
    Task BroadcastNewMatchingPostAsync(string searchQuery, object post);

    /// <summary>
    /// Broadcast search results update
    /// </summary>
 Task BroadcastSearchResultsUpdateAsync(string searchQuery, int resultCount);
}
