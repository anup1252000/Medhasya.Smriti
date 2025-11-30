using Medhasya.Smriti.Application.Repositories;
using Microsoft.Extensions.Logging;

namespace Medhasya.Smriti.Application.Services;

/// <summary>
/// Service for tracking and broadcasting real-time engagement metrics
/// </summary>
public interface IEngagementTrackingService
{
    Task<int> GetPostLikeCountAsync(Guid postId);
    Task<int> GetPostCommentCountAsync(Guid postId);
    Task<int> GetPostShareCountAsync(Guid postId);
    Task<(int Likes, int Comments, int Shares)> GetPostEngagementAsync(Guid postId);
    Task IncrementLikeCountAsync(Guid postId);
    Task DecrementLikeCountAsync(Guid postId);
    Task IncrementCommentCountAsync(Guid postId);
    Task DecrementCommentCountAsync(Guid postId);
  Task IncrementShareCountAsync(Guid postId);
}

/// <summary>
/// Implementation of engagement tracking service
/// </summary>
public class EngagementTrackingService : IEngagementTrackingService
{
    private readonly IPostRepository _postRepository;
    private readonly IRepository<Domain.Entities.Like> _likeRepository;
    private readonly ICommentRepository _commentRepository;
    private readonly IEngagementBroadcastService _engagementService;
    private readonly ILogger<EngagementTrackingService> _logger;

    public EngagementTrackingService(
        IPostRepository postRepository,
        IRepository<Domain.Entities.Like> likeRepository,
        ICommentRepository commentRepository,
        IEngagementBroadcastService engagementService,
        ILogger<EngagementTrackingService> logger)
    {
        _postRepository = postRepository;
        _likeRepository = likeRepository;
        _commentRepository = commentRepository;
        _engagementService = engagementService;
    _logger = logger;
    }

    public async Task<int> GetPostLikeCountAsync(Guid postId)
    {
        try
        {
        var post = await _postRepository.GetByIdAsync(postId);
      return post?.Likes?.Count ?? 0;
    }
        catch (Exception ex)
  {
     _logger.LogError(ex, "Error getting like count for post {PostId}", postId);
            return 0;
        }
    }

    public async Task<int> GetPostCommentCountAsync(Guid postId)
    {
        try
        {
    return await _commentRepository.GetCommentCountAsync(postId);
        }
catch (Exception ex)
        {
   _logger.LogError(ex, "Error getting comment count for post {PostId}", postId);
       return 0;
   }
    }

    public async Task<int> GetPostShareCountAsync(Guid postId)
    {
        try
        {
  var post = await _postRepository.GetByIdAsync(postId);
    return post?.ShareCount ?? 0;
        }
        catch (Exception ex)
        {
   _logger.LogError(ex, "Error getting share count for post {PostId}", postId);
        return 0;
        }
    }

    public async Task<(int Likes, int Comments, int Shares)> GetPostEngagementAsync(Guid postId)
    {
     var likes = await GetPostLikeCountAsync(postId);
        var comments = await GetPostCommentCountAsync(postId);
   var shares = await GetPostShareCountAsync(postId);
   return (likes, comments, shares);
    }

    public async Task IncrementLikeCountAsync(Guid postId)
    {
        try
        {
       var post = await _postRepository.GetByIdAsync(postId);
        if (post != null)
            {
   var likeCount = await GetPostLikeCountAsync(postId);
     await _engagementService.BroadcastLikeCountUpdateAsync(postId, likeCount + 1);
                _logger.LogInformation("Like count incremented for post {PostId}", postId);
         }
        }
        catch (Exception ex)
      {
 _logger.LogError(ex, "Error incrementing like count for post {PostId}", postId);
        }
    }

    public async Task DecrementLikeCountAsync(Guid postId)
    {
        try
        {
            var post = await _postRepository.GetByIdAsync(postId);
            if (post != null)
     {
          var likeCount = await GetPostLikeCountAsync(postId);
     await _engagementService.BroadcastLikeCountUpdateAsync(postId, Math.Max(0, likeCount - 1));
     _logger.LogInformation("Like count decremented for post {PostId}", postId);
         }
        }
      catch (Exception ex)
        {
            _logger.LogError(ex, "Error decrementing like count for post {PostId}", postId);
        }
    }

    public async Task IncrementCommentCountAsync(Guid postId)
    {
        try
        {
        var post = await _postRepository.GetByIdAsync(postId);
            if (post != null)
         {
       var commentCount = await GetPostCommentCountAsync(postId);
      await _engagementService.BroadcastCommentCountUpdateAsync(postId, commentCount + 1);
           _logger.LogInformation("Comment count incremented for post {PostId}", postId);
 }
        }
   catch (Exception ex)
        {
        _logger.LogError(ex, "Error incrementing comment count for post {PostId}", postId);
        }
    }

    public async Task DecrementCommentCountAsync(Guid postId)
    {
        try
        {
            var post = await _postRepository.GetByIdAsync(postId);
  if (post != null)
   {
      var commentCount = await GetPostCommentCountAsync(postId);
     await _engagementService.BroadcastCommentCountUpdateAsync(postId, Math.Max(0, commentCount - 1));
        _logger.LogInformation("Comment count decremented for post {PostId}", postId);
            }
      }
        catch (Exception ex)
   {
        _logger.LogError(ex, "Error decrementing comment count for post {PostId}", postId);
    }
    }

    public async Task IncrementShareCountAsync(Guid postId)
    {
        try
 {
  var post = await _postRepository.GetByIdAsync(postId);
            if (post != null)
       {
             var shareCount = await GetPostShareCountAsync(postId);
    var (likes, comments, _) = await GetPostEngagementAsync(postId);
        await _engagementService.BroadcastEngagementMetricsAsync(postId, likes, comments, shareCount + 1);
     _logger.LogInformation("Share count incremented for post {PostId}", postId);
            }
        }
        catch (Exception ex)
        {
     _logger.LogError(ex, "Error incrementing share count for post {PostId}", postId);
   }
    }
}
