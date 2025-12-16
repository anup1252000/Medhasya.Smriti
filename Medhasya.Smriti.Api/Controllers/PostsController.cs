using MediatR;
using Microsoft.AspNetCore.Mvc;
using Medhasya.Smriti.Application.Posts.Commands;
using Medhasya.Smriti.Application.Posts.Models;
using Medhasya.Smriti.Application.Posts.Queries;
using MessagePack;

namespace Medhasya.Smriti.Api.Controllers;

/// <summary>
/// API controller for managing posts.
/// Handles HTTP requests for creating, reading, updating, and deleting posts,
/// as well as retrieving user feeds. Uses the CQRS pattern via MediatR.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class PostsController : ControllerBase
{
  private readonly IMediator _mediator;

    /// <summary>
    /// Initializes a new instance of the PostsController class.
    /// </summary>
    /// <param name="mediator">The MediatR mediator for sending commands and queries.</param>
    public PostsController(IMediator mediator)
    {
     _mediator = mediator;
    }

    /// <summary>
 /// Retrieves a single post by its ID with associated metadata.
    /// </summary>
    /// <param name="id">The unique identifier of the post to retrieve.</param>
    /// <returns>A PostDto containing the post details including user info, comments, and likes.</returns>
    /// <response code="200">Returns the requested post.</response>
    /// <response code="404">If the post is not found.</response>
    [HttpGet("{id}")]
    [Produces("application/json", "application/x-msgpack")]
    [ProducesResponseType(typeof(PostDto), StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PostDto>> GetById(Guid id, [FromQuery] Guid? currentUserId = null)
    {
 var query = new GetPostByIdQuery { Id = id, CurrentUserId = currentUserId };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Retrieves the user feed - posts from all users paginated.
    /// </summary>
    /// <param name="userId">The user ID to get the feed for</param>
    /// <param name="page">The page number (1-based). Defaults to 1.</param>
/// <param name="pageSize">The number of posts per page. Defaults to 10.</param>
    /// <returns>A paginated list of posts for the user's feed.</returns>
    /// <response code="200">Returns the user's feed with posts.</response>
    [HttpGet("feed/{userId}")]
    [Produces("application/json", "application/x-msgpack")]
    [ProducesResponseType(typeof(IReadOnlyList<PostDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PostDto>>> GetFeed(Guid userId, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
 var query = new GetUserFeedQuery { UserId = userId, Page = page, PageSize = pageSize };
        var result = await _mediator.Send(query);
   return Ok(result);
    }

    /// <summary>
    /// Creates a new post.
    /// </summary>
    /// <param name="userId">The user ID creating the post</param>
    /// <param name="command">The post creation command containing content and media URL.</param>
    /// <returns>The ID of the newly created post.</returns>
    /// <response code="201">Returns the ID of the created post.</response>
    /// <response code="400">If the request is invalid.</response>
    [HttpPost]
    [Consumes("application/json", "application/x-msgpack")]
    [Produces("application/json", "application/x-msgpack")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Guid>> Create([FromQuery] Guid userId, [FromBody] CreatePostCommand command)
    {
      command = command with { UserId = userId };
        var postId = await _mediator.Send(command);
return CreatedAtAction(nameof(GetById), new { id = postId }, postId);
    }

    /// <summary>
 /// Updates an existing post.
    /// </summary>
    /// <param name="id">The unique identifier of the post to update.</param>
  /// <param name="userId">The user ID performing the update</param>
    /// <param name="command">The post update command containing new content and media URL.</param>
    /// <returns>No content if successful.</returns>
    /// <response code="204">Post successfully updated.</response>
    /// <response code="404">If the post is not found.</response>
  /// <response code="403">If the current user is not authorized to update this post.</response>
    [HttpPut("{id}")]
    [Consumes("application/json", "application/x-msgpack")]
[ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
[ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Update(Guid id, [FromQuery] Guid userId, [FromBody] UpdatePostCommand command)
    {
        command = command with { Id = id, UserId = userId };
        await _mediator.Send(command);
   return NoContent();
    }

    /// <summary>
    /// Deletes a post.
    /// </summary>
    /// <param name="id">The unique identifier of the post to delete.</param>
    /// <param name="userId">The user ID performing the deletion</param>
    /// <returns>No content if successful.</returns>
    /// <response code="204">Post successfully deleted.</response>
    /// <response code="404">If the post is not found.</response>
    /// <response code="403">If the current user is not authorized to delete this post.</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Delete(Guid id, [FromQuery] Guid userId)
    {
        var command = new DeletePostCommand { Id = id, UserId = userId };
 await _mediator.Send(command);
        return NoContent();
    }

    /// <summary>
    /// Likes a post for the specified user.
    /// </summary>
    /// <param name="postId">The unique identifier of the post to like.</param>
    /// <param name="userId">The user ID liking the post</param>
    /// <returns>The ID of the created like.</returns>
  /// <response code="200">Post successfully liked. Returns the like ID.</response>
    /// <response code="404">If the post is not found.</response>
    /// <response code="400">If the user has already liked the post.</response>
  [HttpPost("{postId}/like")]
  [Produces("application/json", "application/x-msgpack")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Guid>> LikePost(Guid postId, [FromQuery] Guid userId)
    {
        var command = new LikePostCommand { PostId = postId, UserId = userId };
        var likeId = await _mediator.Send(command);
   return Ok(likeId);
    }

    /// <summary>
    /// Unlikes a post for the specified user.
    /// </summary>
    /// <param name="postId">The unique identifier of the post to unlike.</param>
    /// <param name="userId">The user ID unliking the post</param>
    /// <returns>No content if successful.</returns>
    /// <response code="204">Post successfully unliked.</response>
    /// <response code="404">If the post is not found or the user hasn't liked it.</response>
    [HttpDelete("{postId}/like")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UnlikePost(Guid postId, [FromQuery] Guid userId)
    {
 var command = new UnlikePostCommand { PostId = postId, UserId = userId };
        await _mediator.Send(command);
     return NoContent();
    }

    /// <summary>
    /// Gets the count of likes on a specific post.
    /// </summary>
    /// <param name="postId">The unique identifier of the post.</param>
    /// <returns>The number of likes on the post.</returns>
    /// <response code="200">Returns the like count.</response>
    /// <response code="404">If the post is not found.</response>
    [HttpGet("{postId}/likes/count")]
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
    /// Gets the list of users who liked a specific post.
    /// </summary>
    /// <param name="postId">The unique identifier of the post.</param>
    /// <returns>List of users who liked the post.</returns>
    /// <response code="200">Returns the list of users who liked the post.</response>
    /// <response code="404">If the post is not found.</response>
    [HttpGet("{postId}/likes")]
    [Produces("application/json", "application/x-msgpack")]
    [ProducesResponseType(typeof(IReadOnlyList<UserLikeDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<UserLikeDto>>> GetLikes(Guid postId)
    {
        var query = new GetPostLikesQuery { PostId = postId };
        var users = await _mediator.Send(query);
        return Ok(users);
    }

    /// <summary>
    /// Checks if a user has liked a specific post.
    /// </summary>
    /// <param name="postId">The unique identifier of the post.</param>
    /// <param name="userId">The user ID to check</param>
    /// <returns>True if the user has liked the post; otherwise, false.</returns>
    /// <response code="200">Returns whether the user has liked the post.</response>
    /// <response code="404">If the post is not found.</response>
    [HttpGet("{postId}/likes/is-liked")]
    [Produces("application/json", "application/x-msgpack")]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<bool>> IsLikedByUser(Guid postId, [FromQuery] Guid userId)
    {
        var query = new IsPostLikedByUserQuery { PostId = postId, UserId = userId };
        var isLiked = await _mediator.Send(query);
        return Ok(isLiked);
    }
}