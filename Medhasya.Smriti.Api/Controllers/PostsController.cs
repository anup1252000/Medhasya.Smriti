using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Medhasya.Smriti.Application.Posts.Commands;
using Medhasya.Smriti.Application.Posts.Models;
using Medhasya.Smriti.Application.Posts.Queries;
using MessagePack;
using System.Security.Claims;

namespace Medhasya.Smriti.Api.Controllers;

/// <summary>
/// API controller for managing posts.
/// Handles HTTP requests for creating, reading, updating, and deleting posts,
/// as well as retrieving user feeds. Uses the CQRS pattern via MediatR.
/// Requires Azure B2C authentication for write operations.
/// </summary>
[ApiController]
[Route("api/[controller]")]
//[Authorize]
public class PostsController : ControllerBase
{
  private readonly IMediator _mediator;
    private readonly IHttpContextAccessor _httpContextAccessor;

  /// <summary>
    /// Initializes a new instance of the PostsController class.
    /// </summary>
  /// <param name="mediator">The MediatR mediator for sending commands and queries.</param>
    /// <param name="httpContextAccessor">The HTTP context accessor for retrieving user claims.</param>
    public PostsController(IMediator mediator, IHttpContextAccessor httpContextAccessor)
    {
        _mediator = mediator;
        _httpContextAccessor = httpContextAccessor;
    }

    /// <summary>
    /// Retrieves a single post by its ID with associated metadata.
    /// </summary>
    /// <param name="id">The unique identifier of the post to retrieve.</param>
    /// <returns>A PostDto containing the post details including user info, comments, and likes.</returns>
    /// <response code="200">Returns the requested post.</response>
    /// <response code="404">If the post is not found.</response>
    [HttpGet("{id}")]
    [AllowAnonymous]
    [Produces("application/json", "application/x-msgpack")]
  [ProducesResponseType(typeof(PostDto), StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PostDto>> GetById(Guid id)
    {
 var currentUserId = GetCurrentUserIdOrNull();
    var query = new GetPostByIdQuery { Id = id, CurrentUserId = currentUserId };
     var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Retrieves the user feed - posts from all users paginated.
  /// </summary>
    /// <param name="page">The page number (1-based). Defaults to 1.</param>
    /// <param name="pageSize">The number of posts per page. Defaults to 10.</param>
    /// <returns>A paginated list of posts for the current user's feed.</returns>
    /// <response code="200">Returns the user's feed with posts.</response>
  [HttpGet("feed")]
    [AllowAnonymous]
    [Produces("application/json", "application/x-msgpack")]
  [ProducesResponseType(typeof(IReadOnlyList<PostDto>), StatusCodes.Status200OK)]
  public async Task<ActionResult<IReadOnlyList<PostDto>>> GetFeed([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
      var currentUserId = GetCurrentUserIdOrNull() ?? Guid.Parse("d64da27f-fedc-4117-9e4e-8d0df36a7770");
    var query = new GetUserFeedQuery { UserId = currentUserId, Page = page, PageSize = pageSize };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
 /// Creates a new post for the current user.
    /// Requires Azure B2C authentication.
    /// </summary>
    /// <param name="command">The post creation command containing content and media URL.</param>
    /// <returns>The ID of the newly created post.</returns>
    /// <response code="201">Returns the ID of the created post.</response>
    /// <response code="400">If the request is invalid.</response>
    /// <response code="401">If the user is not authenticated.</response>
    [HttpPost]
    [Authorize]
    [Consumes("application/json", "application/x-msgpack")]
    [Produces("application/json", "application/x-msgpack")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<Guid>> Create([FromBody] CreatePostCommand command)
    {
        var currentUserId = GetCurrentUserId();
        command = command with { UserId = currentUserId };
        var postId = await _mediator.Send(command);
   return CreatedAtAction(nameof(GetById), new { id = postId }, postId);
    }

    /// <summary>
    /// Updates an existing post. Only the post creator can update their own posts.
    /// Requires Azure B2C authentication.
    /// </summary>
    /// <param name="id">The unique identifier of the post to update.</param>
    /// <param name="command">The post update command containing new content and media URL.</param>
    /// <returns>No content if successful.</returns>
 /// <response code="204">Post successfully updated.</response>
    /// <response code="404">If the post is not found.</response>
    /// <response code="403">If the current user is not authorized to update this post.</response>
    /// <response code="401">If the user is not authenticated.</response>
    [HttpPut("{id}")]
    [Authorize]
    [Consumes("application/json", "application/x-msgpack")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
[ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePostCommand command)
    {
        var currentUserId = GetCurrentUserId();
        command = command with { Id = id, UserId = currentUserId };
        await _mediator.Send(command);
      return NoContent();
    }

    /// <summary>
 /// Deletes a post. Only the post creator can delete their own posts.
    /// Requires Azure B2C authentication.
    /// </summary>
    /// <param name="id">The unique identifier of the post to delete.</param>
    /// <returns>No content if successful.</returns>
    /// <response code="204">Post successfully deleted.</response>
    /// <response code="404">If the post is not found.</response>
    /// <response code="403">If the current user is not authorized to delete this post.</response>
    /// <response code="401">If the user is not authenticated.</response>
  [HttpDelete("{id}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
 [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Delete(Guid id)
 {
        var currentUserId = GetCurrentUserId();
    var command = new DeletePostCommand { Id = id, UserId = currentUserId };
        await _mediator.Send(command);
        return NoContent();
    }

    /// <summary>
    /// Extracts the current user's ID from Azure B2C claims.
    /// This method requires the user to be authenticated.
    /// </summary>
    /// <returns>The GUID of the authenticated user.</returns>
    /// <exception cref="UnauthorizedAccessException">Thrown if the user is not authenticated or the object ID claim is missing.</exception>
    private Guid GetCurrentUserId()
    {
        var objectIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)
            ?? User.FindFirst("http://schemas.microsoft.com/identity/claims/objectidentifier")
?? throw new UnauthorizedAccessException("User is not authenticated");

        if (!Guid.TryParse(objectIdClaim.Value, out var userId))
        {
     throw new UnauthorizedAccessException("Invalid user ID format");
        }

        return userId;
    }

    /// <summary>
    /// Extracts the current user's ID from Azure B2C claims, or returns null if not authenticated.
    /// This method is used for read operations where authentication is optional.
/// </summary>
    /// <returns>The GUID of the authenticated user, or null if not authenticated.</returns>
    private Guid? GetCurrentUserIdOrNull()
    {
        if (!User.Identity?.IsAuthenticated ?? false)
        {
   return null;
        }

        var objectIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)
            ?? User.FindFirst("http://schemas.microsoft.com/identity/claims/objectidentifier");

        if (objectIdClaim == null || !Guid.TryParse(objectIdClaim.Value, out var userId))
        {
      return null;
        }

        return userId;
    }

    /// <summary>
    /// Gets the current user's email from Azure B2C claims.
  /// </summary>
    /// <returns>The email address of the authenticated user.</returns>
    private string GetCurrentUserEmail()
    {
        return User.FindFirst(ClaimTypes.Email)?.Value
            ?? User.FindFirst("emails")?.Value
            ?? throw new UnauthorizedAccessException("Email not found in claims");
    }

    /// <summary>
    /// Likes a post for the current user.
    /// Requires Azure B2C authentication.
    /// </summary>
    /// <param name="postId">The unique identifier of the post to like.</param>
    /// <returns>The ID of the created like.</returns>
    /// <response code="200">Post successfully liked. Returns the like ID.</response>
    /// <response code="404">If the post is not found.</response>
    /// <response code="400">If the user has already liked the post.</response>
    /// <response code="401">If the user is not authenticated.</response>
    [HttpPost("{postId}/like")]
    [Authorize]
    [Produces("application/json", "application/x-msgpack")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<Guid>> LikePost(Guid postId)
    {
        var currentUserId = GetCurrentUserId();
        var command = new LikePostCommand { PostId = postId, UserId = currentUserId };
        var likeId = await _mediator.Send(command);
        return Ok(likeId);
    }

    /// <summary>
    /// Unlikes a post for the current user.
    /// Requires Azure B2C authentication.
    /// </summary>
    /// <param name="postId">The unique identifier of the post to unlike.</param>
    /// <returns>No content if successful.</returns>
    /// <response code="204">Post successfully unliked.</response>
    /// <response code="404">If the post is not found or the user hasn't liked it.</response>
    /// <response code="401">If the user is not authenticated.</response>
    [HttpDelete("{postId}/like")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UnlikePost(Guid postId)
    {
        var currentUserId = GetCurrentUserId();
   var command = new UnlikePostCommand { PostId = postId, UserId = currentUserId };
        await _mediator.Send(command);
return NoContent();
 }

    /// <summary>
    /// Gets the count of likes on a specific post.
    /// Does not require authentication.
    /// </summary>
    /// <param name="postId">The unique identifier of the post.</param>
    /// <returns>The number of likes on the post.</returns>
    /// <response code="200">Returns the like count.</response>
    /// <response code="404">If the post is not found.</response>
    [HttpGet("{postId}/likes/count")]
    [AllowAnonymous]
    [Produces("application/json", "application/x-msgpack")]
    [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
 public async Task<ActionResult<int>> GetLikeCount(Guid postId)
    {
        var query = new GetPostLikeCountQuery { PostId = postId };
 var count = await _mediator.Send(query);
        return Ok(count);
    }

  /// <summary>
    /// Checks if the current user has liked a specific post.
  /// Requires Azure B2C authentication.
    /// </summary>
    /// <param name="postId">The unique identifier of the post.</param>
    /// <returns>True if the user has liked the post; otherwise, false.</returns>
    /// <response code="200">Returns whether the user has liked the post.</response>
    /// <response code="404">If the post is not found.</response>
    /// <response code="401">If the user is not authenticated.</response>
    [HttpGet("{postId}/likes/is-liked")]
    [Authorize]
    [Produces("application/json", "application/x-msgpack")]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<bool>> IsLikedByCurrentUser(Guid postId)
    {
   var currentUserId = GetCurrentUserId();
        var query = new IsPostLikedByUserQuery { PostId = postId, UserId = currentUserId };
  var isLiked = await _mediator.Send(query);
        return Ok(isLiked);
    }
}