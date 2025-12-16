using Medhasya.Smriti.Web.Models.Dtos;
using System.IO;
using Microsoft.Extensions.Caching.Memory;

namespace Medhasya.Smriti.Web.Services;

/// <summary>
/// Interface for Feed-related business logic
/// </summary>
public interface IFeedService
{
    Task<IEnumerable<PostDto>> GetFeedAsync(int pageNumber = 1, int pageSize = 20, Guid? userId = null);
    Task<PostDto> GetPostAsync(Guid postId);
    Task<PostDto> CreatePostAsync(string content, Guid userId);
    Task<PostDto> CreatePostWithImageAsync(string content, Guid userId, Stream imageStream, string fileName);
    Task<PostDto> UpdatePostAsync(Guid postId, string content);
    Task DeletePostAsync(Guid postId);
    Task<Guid> LikePostAsync(Guid postId, Guid userId);
    Task UnlikePostAsync(Guid postId, Guid userId);
    Task<int> GetPostLikeCountAsync(Guid postId);
    Task<bool> IsPostLikedByUserAsync(Guid postId, Guid userId);
    Task<IEnumerable<UserDto>> GetPostLikesAsync(Guid postId);
    Task<IEnumerable<CommentDto>> GetPostCommentsAsync(Guid postId);
    Task<CommentDto> CreateCommentAsync(Guid postId, string content, Guid userId);
    Task<CommentDto> UpdateCommentAsync(Guid commentId, string content);
    Task DeleteCommentAsync(Guid commentId);
}

/// <summary>
/// Service for managing feed operations
/// Provides business logic for posts and comments
/// </summary>
public class FeedService : IFeedService
{
    private readonly IApiClient _apiClient;
    private readonly IBlobStorageService _blobStorageService;
    private readonly ILogger<FeedService> _logger;
    private readonly IMemoryCache _memoryCache;
    private const string FEED_CACHE_PREFIX = "feed_";
    private const int FEED_CACHE_DURATION_MINUTES = 5;

    public FeedService(
        IApiClient apiClient, 
        IBlobStorageService blobStorageService,
        ILogger<FeedService> logger, 
        IMemoryCache memoryCache)
    {
        _apiClient = apiClient ?? throw new ArgumentNullException(nameof(apiClient));
        _blobStorageService = blobStorageService ?? throw new ArgumentNullException(nameof(blobStorageService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _memoryCache = memoryCache ?? throw new ArgumentNullException(nameof(memoryCache));
    }

    public async Task<IEnumerable<PostDto>> GetFeedAsync(int pageNumber = 1, int pageSize = 20, Guid? userId = null)
    {
        try
        {
            if (userId == null || userId == Guid.Empty)
                throw new ArgumentException("UserId is required to fetch feed", nameof(userId));

            // Create cache key for this user's feed page
            var cacheKey = $"{FEED_CACHE_PREFIX}{userId}_page{pageNumber}";

            // Try to get from cache first (cache-first approach)
            if (_memoryCache.TryGetValue(cacheKey, out IEnumerable<PostDto> cachedFeed))
            {
                _logger.LogInformation("Feed served from cache: page {PageNumber}, size {PageSize}", pageNumber, pageSize);
                return cachedFeed;
            }

            // Cache miss - fetch from API
            _logger.LogInformation("Fetching feed from API: page {PageNumber}, size {PageSize}", pageNumber, pageSize);
            var feed = await _apiClient.GetFeedAsync(pageNumber, pageSize, userId);
            _logger.LogInformation("Successfully fetched {Count} posts", feed.Count());

            // Cache the result for 5 minutes
            var cacheOptions = new MemoryCacheEntryOptions()
                .SetAbsoluteExpiration(TimeSpan.FromMinutes(FEED_CACHE_DURATION_MINUTES))
                .SetSlidingExpiration(TimeSpan.FromMinutes(1));

            _memoryCache.Set(cacheKey, feed, cacheOptions);
            _logger.LogInformation("Feed cached with key: {CacheKey}", cacheKey);

            return feed;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching feed");
            throw;
        }
    }

    public async Task<PostDto> GetPostAsync(Guid postId)
    {
        try
        {
            _logger.LogInformation("Fetching post: {PostId}", postId);
            var post = await _apiClient.GetPostAsync(postId);
            return post;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching post {PostId}", postId);
            throw;
        }
    }

    public async Task<PostDto> CreatePostAsync(string content, Guid userId)
    {
        try
        {
            if (userId == Guid.Empty)
                throw new ArgumentException("UserId is required to create a post", nameof(userId));

            if (string.IsNullOrWhiteSpace(content))
                throw new ArgumentException("Post content cannot be empty", nameof(content));

            if (content.Length > 5000)
                throw new ArgumentException("Post content cannot exceed 5000 characters", nameof(content));

            _logger.LogInformation("Creating new post for user {UserId}", userId);
            var post = await _apiClient.CreatePostAsync(content, userId);
            _logger.LogInformation("Successfully created post: {PostId}", post.Id);
            
            // Invalidate feed cache for this user
            InvalidateFeedCache(userId);
            
            return post;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating post");
            throw;
        }
    }

    public async Task<PostDto> CreatePostWithImageAsync(string content, Guid userId, Stream imageStream, string fileName)
    {
        try
        {
            if (userId == Guid.Empty)
                throw new ArgumentException("UserId is required to create a post", nameof(userId));

            if (imageStream == null || imageStream.Length == 0)
                throw new ArgumentException("Image stream cannot be empty", nameof(imageStream));

            // Allow empty content when image is provided
            if (string.IsNullOrWhiteSpace(content))
                content = "";

            if (content.Length > 5000)
                throw new ArgumentException("Post content cannot exceed 5000 characters", nameof(content));

            _logger.LogInformation("Creating new post with image for user {UserId}", userId);
            
            // Step 1: Upload image to Azure Blob Storage
            _logger.LogInformation("Uploading image to Azure Blob Storage: {FileName}", fileName);
            var mediaUrl = await _blobStorageService.UploadImageAsync(imageStream, fileName, userId);
            _logger.LogInformation("Image uploaded successfully to: {MediaUrl}", mediaUrl);
            
            // Step 2: Create post with the media URL
            var post = await _apiClient.CreatePostWithMediaUrlAsync(content, userId, mediaUrl);
            _logger.LogInformation("Successfully created post with image: {PostId}", post.Id);
            
            // Invalidate feed cache for this user
            InvalidateFeedCache(userId);
            
            return post;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating post with image");
            throw;
        }
    }

    public async Task<PostDto> UpdatePostAsync(Guid postId, string content)
    {
        try
        {
            if (postId == Guid.Empty)
                throw new ArgumentException("Invalid post ID", nameof(postId));

            if (string.IsNullOrWhiteSpace(content))
                throw new ArgumentException("Post content cannot be empty", nameof(content));

            _logger.LogInformation($"Updating post: {postId}");
            var post = await _apiClient.UpdatePostAsync(postId, content);
            _logger.LogInformation($"Successfully updated post: {postId}");
            
            return post;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error updating post {postId}");
            throw;
        }
    }

    public async Task DeletePostAsync(Guid postId)
    {
        try
        {
            if (postId == Guid.Empty)
                throw new ArgumentException("Invalid post ID", nameof(postId));

            _logger.LogInformation($"Deleting post: {postId}");
            await _apiClient.DeletePostAsync(postId);
            _logger.LogInformation($"Successfully deleted post: {postId}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error deleting post {postId}");
            throw;
        }
    }

    public async Task<Guid> LikePostAsync(Guid postId, Guid userId)
    {
        try
        {
            if (postId == Guid.Empty)
                throw new ArgumentException("Invalid post ID", nameof(postId));

            _logger.LogInformation($"Liking post: {postId}");
            var likeId = await _apiClient.LikePostAsync(postId, userId);
            _logger.LogInformation($"Successfully liked post: {postId}");
            return likeId;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error liking post {postId}");
            throw;
        }
    }

    public async Task UnlikePostAsync(Guid postId, Guid userId)
    {
        try
        {
            if (postId == Guid.Empty)
                throw new ArgumentException("Invalid post ID", nameof(postId));

            _logger.LogInformation($"Unliking post: {postId}");
            await _apiClient.UnlikePostAsync(postId, userId);
            _logger.LogInformation($"Successfully unliked post: {postId}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error unliking post {postId}");
            throw;
        }
    }

    public async Task<int> GetPostLikeCountAsync(Guid postId)
    {
        try
        {
            _logger.LogInformation($"Getting like count for post: {postId}");
            return await _apiClient.GetPostLikeCountAsync(postId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error getting like count for post {postId}");
            throw;
        }
    }

    public async Task<bool> IsPostLikedByUserAsync(Guid postId, Guid userId)
    {
        try
        {
            return await _apiClient.IsPostLikedByUserAsync(postId, userId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error checking if post {postId} is liked");
            throw;
        }
    }

    public async Task<IEnumerable<UserDto>> GetPostLikesAsync(Guid postId)
    {
        try
        {
            if (postId == Guid.Empty)
                throw new ArgumentException("Invalid post ID", nameof(postId));

            _logger.LogInformation("Fetching likes for post: {PostId}", postId);
            var users = await _apiClient.GetPostLikesAsync(postId);
            _logger.LogInformation("Successfully fetched {Count} likes", users.Count());
            return users;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching likes for post {PostId}", postId);
            throw;
        }
    }

    public async Task<IEnumerable<CommentDto>> GetPostCommentsAsync(Guid postId)
    {
        try
        {
            _logger.LogInformation($"Fetching comments for post: {postId}");
            var comments = await _apiClient.GetPostCommentsAsync(postId);
            _logger.LogInformation($"Successfully fetched {comments.Count()} comments");
            return comments;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error fetching comments for post {postId}");
            throw;
        }
    }

    public async Task<CommentDto> CreateCommentAsync(Guid postId, string content, Guid userId)
    {
        try
        {
            if (postId == Guid.Empty)
                throw new ArgumentException("Invalid post ID", nameof(postId));

            if (userId == Guid.Empty)
                throw new ArgumentException("Invalid user ID", nameof(userId));

            if (string.IsNullOrWhiteSpace(content))
                throw new ArgumentException("Comment content cannot be empty", nameof(content));

            if (content.Length > 1000)
                throw new ArgumentException("Comment cannot exceed 1000 characters", nameof(content));

            _logger.LogInformation("Creating comment for post: {PostId} by user: {UserId}", postId, userId);
            var comment = await _apiClient.CreateCommentAsync(postId, content, userId);
            _logger.LogInformation("Successfully created comment: {CommentId}", comment.Id);
            
            return comment;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating comment for post {PostId}", postId);
            throw;
        }
    }

    public async Task<CommentDto> UpdateCommentAsync(Guid commentId, string content)
    {
        try
        {
            if (commentId == Guid.Empty)
                throw new ArgumentException("Invalid comment ID", nameof(commentId));

            if (string.IsNullOrWhiteSpace(content))
                throw new ArgumentException("Comment content cannot be empty", nameof(content));

            _logger.LogInformation($"Updating comment: {commentId}");
            var comment = await _apiClient.UpdateCommentAsync(commentId, content);
            _logger.LogInformation($"Successfully updated comment: {commentId}");
            
            return comment;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error updating comment {commentId}");
            throw;
        }
    }

    public async Task DeleteCommentAsync(Guid commentId)
    {
        try
        {
            if (commentId == Guid.Empty)
                throw new ArgumentException("Invalid comment ID", nameof(commentId));

            _logger.LogInformation($"Deleting comment: {commentId}");
            await _apiClient.DeleteCommentAsync(commentId);
            _logger.LogInformation($"Successfully deleted comment: {commentId}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error deleting comment {commentId}");
            throw;
        }
    }

    /// <summary>
    /// Invalidates feed cache for a specific user - called when new posts are created
    /// </summary>
    private void InvalidateFeedCache(Guid userId)
    {
        try
        {
            // Remove cache for all pages of this user's feed
            for (int page = 1; page <= 10; page++)
            {
                var cacheKey = $"{FEED_CACHE_PREFIX}{userId}_page{page}";
                _memoryCache.Remove(cacheKey);
                _logger.LogInformation($"Invalidated feed cache: {cacheKey}");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error invalidating feed cache");
        }
    }
}
