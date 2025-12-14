using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Medhasya.Smriti.Web.Models.Dtos;
using Medhasya.Smriti.Web.Services;
using System.Security.Claims;

namespace Medhasya.Smriti.Web.Pages.Feed;

/// <summary>
/// Feed page model for displaying user feed with posts, likes, and comments
/// </summary>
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
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Error loading feed");
            ErrorMessage = "Failed to load feed. Please try again.";
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex, "Invalid argument loading feed");
            ErrorMessage = ex.Message;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error loading feed");
            ErrorMessage = "An unexpected error occurred while loading the feed.";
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
    /// POST handler - Create a new post with optional image
    /// </summary>
    public async Task OnPostCreateAsync(string content, IFormFile? image)
    {
        try
        {
            // Get current user ID from authentication claims
            var userIdClaim = User.FindFirst("sub") ?? User.FindFirst(ClaimTypes.NameIdentifier);
            
            if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
            {
                _logger.LogWarning("Unable to get current user ID from claims for post creation");
                ErrorMessage = "User not authenticated. Please log in.";
                await OnGetAsync();
                return;
            }

            CurrentUserId = userId;

            // Allow empty content if there's an image
            if (string.IsNullOrWhiteSpace(content) && image == null)
            {
                ErrorMessage = "Post content or image is required.";
                await OnGetAsync();
                return;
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
                    await OnGetAsync();
                    return;
                }
                
                if (image.Length > 5 * 1024 * 1024) // 5MB limit
                {
                    ErrorMessage = "Image size must be less than 5MB";
                    await OnGetAsync();
                    return;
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

            // Reload feed after creating post
            await OnGetAsync();
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex, "Validation error creating post");
            ErrorMessage = ex.Message;
            await OnGetAsync();
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Error creating post");
            ErrorMessage = "Failed to create post. Please try again.";
            await OnGetAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error creating post");
            ErrorMessage = "An unexpected error occurred while creating the post.";
            await OnGetAsync();
        }
    }

    /// <summary>
    /// POST handler - Like a post (via AJAX)
    /// </summary>
    public async Task<IActionResult> OnPostLikeAsync(Guid postId)
    {
        try
        {
            _logger.LogInformation("Liking post: {PostId}", postId);
      await _feedService.LikePostAsync(postId);
       
            // Return like count
            var likeCount = await _feedService.GetPostLikeCountAsync(postId);
            return new JsonResult(new { success = true, likeCount });
        }
        catch (Exception ex)
        {
      _logger.LogError(ex, "Error liking post {PostId}", postId);
     return new JsonResult(new { success = false, message = "Failed to like post" });
   }
    }

    /// <summary>
    /// POST handler - Unlike a post
    /// </summary>
    public async Task<IActionResult> OnPostUnlikeAsync(Guid postId)
    {
        try
  {
   _logger.LogInformation("Unliking post: {PostId}", postId);
         await _feedService.UnlikePostAsync(postId);
  
          var likeCount = await _feedService.GetPostLikeCountAsync(postId);
            return new JsonResult(new { success = true, likeCount });
    }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error unliking post {PostId}", postId);
            return new JsonResult(new { success = false, message = "Failed to unlike post" });
        }
    }

    /// <summary>
  /// POST handler - Add comment to post
    /// </summary>
    public async Task<IActionResult> OnPostCommentAsync(Guid postId, string content)
    {
     try
     {
if (string.IsNullOrWhiteSpace(content))
     {
      return new JsonResult(new { success = false, message = "Comment cannot be empty" });
    }

       _logger.LogInformation("Adding comment to post: {PostId}", postId);
         var comment = await _feedService.CreateCommentAsync(postId, content);

            _logger.LogInformation("Comment created: {CommentId}", comment.Id);
    return new JsonResult(new { 
                success = true, 
         comment = new {
       id = comment.Id,
     author = comment.User.FullName,
   content = comment.Content,
        createdAt = comment.CreatedAt
            }
         });
      }
     catch (ArgumentException ex)
        {
    _logger.LogWarning(ex, "Invalid comment data");
    return new JsonResult(new { success = false, message = ex.Message });
        }
        catch (Exception ex)
   {
        _logger.LogError(ex, "Error adding comment to post {PostId}", postId);
            return new JsonResult(new { success = false, message = "Failed to add comment" });
        }
    }

    /// <summary>
 /// POST handler - Delete a post
    /// </summary>
  public async Task<IActionResult> OnPostDeleteAsync(Guid postId)
    {
        try
        {
     _logger.LogInformation("Deleting post: {PostId}", postId);
            await _feedService.DeletePostAsync(postId);
   
            _logger.LogInformation("Post deleted: {PostId}", postId);
            return new JsonResult(new { success = true });
        }
  catch (Exception ex)
        {
     _logger.LogError(ex, "Error deleting post {PostId}", postId);
     return new JsonResult(new { success = false, message = "Failed to delete post" });
    }
    }

    /// <summary>
    /// POST handler - Update a post
    /// </summary>
    public async Task<IActionResult> OnPostUpdateAsync(Guid postId, string content)
    {
    try
 {
            if (string.IsNullOrWhiteSpace(content))
{
                return new JsonResult(new { success = false, message = "Post content cannot be empty" });
         }

     _logger.LogInformation("Updating post: {PostId}", postId);
         var post = await _feedService.UpdatePostAsync(postId, content);
      
            _logger.LogInformation("Post updated: {PostId}", postId);
       return new JsonResult(new { success = true, post });
        }
        catch (ArgumentException ex)
        {
         _logger.LogWarning(ex, "Invalid post data");
         return new JsonResult(new { success = false, message = ex.Message });
      }
        catch (Exception ex)
      {
            _logger.LogError(ex, "Error updating post {PostId}", postId);
       return new JsonResult(new { success = false, message = "Failed to update post" });
        }
    }
}
