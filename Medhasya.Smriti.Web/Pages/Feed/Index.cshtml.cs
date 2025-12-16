using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Medhasya.Smriti.Web.Models.Dtos;
using Medhasya.Smriti.Web.Services;
using System.Security.Claims;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Medhasya.Smriti.Web.Pages.Feed;

/// <summary>
/// Request model for Like/Comment operations
/// </summary>
public class PostActionRequest
{
    [JsonPropertyName("postId")]
    public Guid PostId { get; set; }

    [JsonPropertyName("commentContent")]
    public string CommentContent { get; set; }
}

/// <summary>
/// Feed page model for displaying user feed with posts, likes, and comments
/// </summary>
[IgnoreAntiforgeryToken]  // Disable CSRF for AJAX handlers
public class IndexModel : PageModel
{
    private readonly IFeedService _feedService;
    private readonly ILogger<IndexModel> _logger;

    public IEnumerable<PostDto> Posts { get; set; } = new List<PostDto>();
    public int CurrentPage { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public int TotalPosts { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalPosts / PageSize);
    public Guid CurrentUserId { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;

    public IndexModel(IFeedService feedService, ILogger<IndexModel> logger)
    {
        _feedService = feedService ?? throw new ArgumentNullException(nameof(feedService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// GET handler - Load feed on page load
    /// </summary>
    public async Task OnGetAsync(int page = 1)
    {
        try
        {
            _logger.LogInformation("Loading feed for page {Page}", page);
            CurrentPage = page;

            // Prevent caching of dynamic feed content
            Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate, private";
            Response.Headers["Pragma"] = "no-cache";
            Response.Headers["Expires"] = "0";

            // Get current user ID from authentication claims
            var userIdClaim = User.FindFirst("sub") ?? User.FindFirst(ClaimTypes.NameIdentifier);
            
            if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
            {
                _logger.LogWarning("Unable to get current user ID from claims");
                ErrorMessage = "User not authenticated. Please log in.";
                return;
            }

            CurrentUserId = userId;

            // Load feed from service
            var feed = await _feedService.GetFeedAsync(page, PageSize, CurrentUserId);
            Posts = feed;

            _logger.LogInformation("Successfully loaded {Count} posts", feed.Count());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading feed");
            ErrorMessage = "Failed to load feed. Please try again.";
        }
    }

    /// <summary>
    /// GET handler - Get feed as JSON for AJAX refresh
    /// </summary>
    public async Task<IActionResult> OnGetFeedJsonAsync(int page = 1)
    {
        try
        {
            var userIdClaim = User.FindFirst("sub") ?? User.FindFirst(ClaimTypes.NameIdentifier);
            
            if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
            {
                return new JsonResult(new { success = false, message = "User not authenticated" });
            }

            var feed = await _feedService.GetFeedAsync(page, PageSize, userId);
            return new JsonResult(new { success = true, posts = feed });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading feed JSON");
            return new JsonResult(new { success = false, message = "Failed to load feed" });
        }
    }

    /// <summary>
    /// GET handler - Get comments for a post
    /// </summary>
    public async Task<IActionResult> OnGetGetCommentsAsync(Guid postId)
    {
        try
        {
            if (postId == Guid.Empty)
            {
                return new JsonResult(new { success = false, message = "Invalid post ID" });
            }

            _logger.LogInformation("Loading comments for post: {PostId}", postId);
            var comments = await _feedService.GetPostCommentsAsync(postId);
            
            return new JsonResult(new { 
                success = true, 
                comments = comments.Select(c => new {
                    id = c.Id,
                    postId = c.PostId,
                    userId = c.UserId,
                    content = c.Content,
                    createdAt = c.CreatedAt,
                    user = c.User != null ? new {
                        id = c.User.Id,
                        firstName = c.User.FirstName ?? "Unknown",
                        lastName = c.User.LastName ?? "",
                        fullName = c.User.FullName ?? "Unknown User"
                    } : new {
                        id = Guid.Empty,
                        firstName = "Unknown",
                        lastName = "",
                        fullName = "Unknown User"
                    }
                })
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading comments for post {PostId}", postId);
            return new JsonResult(new { success = false, message = "Failed to load comments" });
        }
    }

    /// <summary>
    /// GET handler - Get users who liked a post
    /// </summary>
    public async Task<IActionResult> OnGetGetLikesAsync(Guid postId)
    {
        try
        {
            if (postId == Guid.Empty)
            {
                return new JsonResult(new { success = false, message = "Invalid post ID" });
            }

            _logger.LogInformation("Loading likes for post: {PostId}", postId);
            var likedBy = await _feedService.GetPostLikesAsync(postId);
            
            return new JsonResult(new { 
                success = true, 
                likedBy = likedBy.Select(u => new {
                    userId = u.Id,
                    firstName = u.FirstName ?? "Unknown",
                    lastName = u.LastName ?? "",
                    fullName = u.FullName ?? "Unknown User"
                })
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading likes for post {PostId}", postId);
            return new JsonResult(new { success = false, message = "Failed to load likes" });
        }
    }

    /// <summary>
    /// POST handler - Create a new post with optional image
    /// </summary>
    public async Task<IActionResult> OnPostCreateAsync(string content, IFormFile? image)
    {
        try
        {
            // Get current user ID from authentication claims
            var userIdClaim = User.FindFirst("sub") ?? User.FindFirst(ClaimTypes.NameIdentifier);
            
            if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
            {
                _logger.LogWarning("Unable to get current user ID from claims for post creation");
                ErrorMessage = "User not authenticated. Please log in.";
                return RedirectToPage();
            }

            CurrentUserId = userId;

            // Allow empty content if there's an image
            if (string.IsNullOrWhiteSpace(content) && image == null)
            {
                ErrorMessage = "Post content or image is required.";
                return RedirectToPage();
            }

            _logger.LogInformation("Creating post for user {UserId}", userId);
            
            PostDto newPost;
            
            if (image != null && image.Length > 0)
            {
                // Validate image
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                var extension = Path.GetExtension(image.FileName).ToLowerInvariant();
                
                if (!allowedExtensions.Contains(extension))
                {
                    ErrorMessage = "Invalid image format. Allowed: JPG, PNG, GIF, WebP";
                    return RedirectToPage();
                }
                
                if (image.Length > 5 * 1024 * 1024) // 5MB limit
                {
                    ErrorMessage = "Image size must be less than 5MB";
                    return RedirectToPage();
                }
                
                _logger.LogInformation("Creating post with image: {FileName}", image.FileName);
                using var stream = image.OpenReadStream();
                newPost = await _feedService.CreatePostWithImageAsync(content ?? "", userId, stream, image.FileName);
            }
            else
            {
                newPost = await _feedService.CreatePostAsync(content!, userId);
            }

            _logger.LogInformation("Post created successfully: {PostId}", newPost.Id);

            // Redirect with no-cache query parameter to force fresh page load
            return RedirectToPage(new { nocache = DateTime.UtcNow.Ticks });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating post");
            ErrorMessage = ex.Message;
            return RedirectToPage();
        }
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst("sub") ?? User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim != null && Guid.TryParse(userIdClaim.Value, out var userId))
        {
            return userId;
        }
        return Guid.Empty;
    }

    private async Task<PostActionRequest> ReadJsonBodyAsync()
    {
        Request.EnableBuffering();
        Request.Body.Position = 0;
        using var reader = new StreamReader(Request.Body);
        var body = await reader.ReadToEndAsync();
        
        _logger.LogInformation("Request body: {Body}", body);
        
        if (string.IsNullOrWhiteSpace(body))
            throw new InvalidOperationException("Request body is empty");
        
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        return JsonSerializer.Deserialize<PostActionRequest>(body, options) 
            ?? throw new InvalidOperationException("Failed to deserialize request");
    }

    /// <summary>
    /// POST handler - Like a post (via AJAX)
    /// </summary>
    public async Task<IActionResult> OnPostLikeAsync()
    {
        try
        {
            var request = await ReadJsonBodyAsync();

            if (request.PostId == Guid.Empty)
                return BadRequest(new { success = false, message = "Invalid post ID" });

            var userId = GetCurrentUserId();
            if (userId == Guid.Empty)
                return StatusCode(401, new { success = false, message = "User not authenticated" });

            _logger.LogInformation("Liking post: {PostId} by user {UserId}", request.PostId, userId);
            
            await _feedService.LikePostAsync(request.PostId, userId);
            var likeCount = await _feedService.GetPostLikeCountAsync(request.PostId);
            
            return new JsonResult(new { success = true, likeCount });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error liking post");
            return StatusCode(500, new { success = false, message = ex.Message });
        }
    }

    /// <summary>
    /// POST handler - Unlike a post
    /// </summary>
    public async Task<IActionResult> OnPostUnlikeAsync()
    {
        try
        {
            var request = await ReadJsonBodyAsync();

            if (request.PostId == Guid.Empty)
                return BadRequest(new { success = false, message = "Invalid post ID" });

            var userId = GetCurrentUserId();
            if (userId == Guid.Empty)
                return StatusCode(401, new { success = false, message = "User not authenticated" });

            _logger.LogInformation("Unliking post: {PostId} by user {UserId}", request.PostId, userId);
            
            await _feedService.UnlikePostAsync(request.PostId, userId);
            var likeCount = await _feedService.GetPostLikeCountAsync(request.PostId);
            
            return new JsonResult(new { success = true, likeCount });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error unliking post");
            return StatusCode(500, new { success = false, message = ex.Message });
        }
    }

    /// <summary>
    /// POST handler - Add comment to post
    /// </summary>
    public async Task<IActionResult> OnPostCommentAsync()
    {
        try
        {
            var request = await ReadJsonBodyAsync();

            if (string.IsNullOrWhiteSpace(request.CommentContent))
                return BadRequest(new { success = false, message = "Comment cannot be empty" });

            if (request.PostId == Guid.Empty)
                return BadRequest(new { success = false, message = "Invalid post ID" });

            var userId = GetCurrentUserId();
            if (userId == Guid.Empty)
                return StatusCode(401, new { success = false, message = "User not authenticated" });

            _logger.LogInformation("Adding comment to post: {PostId} by user {UserId}", request.PostId, userId);
            var comment = await _feedService.CreateCommentAsync(request.PostId, request.CommentContent, userId);

            _logger.LogInformation("Comment created: {CommentId}", comment.Id);
            return new JsonResult(new { 
                success = true, 
                comment = new {
                    id = comment.Id,
                    author = comment.User?.FullName ?? "Unknown",
                    content = comment.Content,
                    createdAt = comment.CreatedAt
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding comment");
            return StatusCode(500, new { success = false, message = ex.Message });
        }
    }

    /// <summary>
    /// POST handler - Delete a post
    /// </summary>
    public async Task<IActionResult> OnPostDeleteAsync()
    {
        try
        {
            var request = await ReadJsonBodyAsync();

            if (request.PostId == Guid.Empty)
                return BadRequest(new { success = false, message = "Invalid post ID" });

            var userId = GetCurrentUserId();
            if (userId == Guid.Empty)
                return StatusCode(401, new { success = false, message = "User not authenticated" });

            _logger.LogInformation("Deleting post: {PostId} by user {UserId}", request.PostId, userId);
            await _feedService.DeletePostAsync(request.PostId);
            
            _logger.LogInformation("Post deleted: {PostId}", request.PostId);
            return new JsonResult(new { success = true });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting post");
            return StatusCode(500, new { success = false, message = ex.Message });
        }
    }

    /// <summary>
    /// POST handler - Update a post
    /// </summary>
    public async Task<IActionResult> OnPostUpdateAsync()
    {
        try
        {
            var request = await ReadJsonBodyAsync();

            if (string.IsNullOrWhiteSpace(request.CommentContent))
                return BadRequest(new { success = false, message = "Post content cannot be empty" });

            if (request.PostId == Guid.Empty)
                return BadRequest(new { success = false, message = "Invalid post ID" });

            var userId = GetCurrentUserId();
            if (userId == Guid.Empty)
                return StatusCode(401, new { success = false, message = "User not authenticated" });

            _logger.LogInformation("Updating post: {PostId} by user {UserId}", request.PostId, userId);
            var post = await _feedService.UpdatePostAsync(request.PostId, request.CommentContent);
            
            _logger.LogInformation("Post updated: {PostId}", request.PostId);
            return new JsonResult(new { success = true, post });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating post");
            return StatusCode(500, new { success = false, message = ex.Message });
        }
    }
}
