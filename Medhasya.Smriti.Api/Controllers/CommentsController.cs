using MediatR;
using Microsoft.AspNetCore.Mvc;
using Medhasya.Smriti.Application.Posts.Commands;
using Medhasya.Smriti.Application.Posts.Models;
using Medhasya.Smriti.Application.Posts.Queries;

namespace Medhasya.Smriti.Api.Controllers;

/// <summary>
/// API controller for managing comments on posts.
/// Handles HTTP requests for creating, reading, updating, and deleting comments.
/// Comments can be viewed by anyone.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class CommentsController : ControllerBase
{
    private readonly IMediator _mediator;

    /// <summary>
    /// Initializes a new instance of the CommentsController class.
    /// </summary>
    /// <param name="mediator">The MediatR mediator for sending commands and queries.</param>
    public CommentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Retrieves a single comment by its ID.
    /// </summary>
    /// <param name="id">The unique identifier of the comment to retrieve.</param>
    /// <returns>A CommentDto containing the comment details.</returns>
    /// <response code="200">Returns the requested comment.</response>
    /// <response code="404">If the comment is not found.</response>
    [HttpGet("{id}")]
    [Produces("application/json", "application/x-msgpack")]
    [ProducesResponseType(typeof(CommentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CommentDto>> GetById(Guid id)
    {
        var query = new GetCommentByIdQuery { CommentId = id };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Retrieves all comments for a specific post with pagination.
    /// </summary>
    /// <param name="postId">The unique identifier of the post.</param>
    /// <param name="page">The page number (1-based). Defaults to 1.</param>
    /// <param name="pageSize">The number of comments per page. Defaults to 10.</param>
    /// <returns>A paginated list of comments for the post.</returns>
    /// <response code="200">Returns the comments list.</response>
    /// <response code="404">If the post is not found.</response>
    [HttpGet("post/{postId}")]
    [Produces("application/json", "application/x-msgpack")]
    [ProducesResponseType(typeof(IReadOnlyList<CommentDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<CommentDto>>> GetPostComments(Guid postId, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var query = new GetPostCommentsQuery { PostId = postId, Page = page, PageSize = pageSize };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Creates a new comment on a post.
    /// </summary>
    /// <param name="postId">The unique identifier of the post to comment on.</param>
    /// <param name="userId">The user ID creating the comment</param>
    /// <param name="command">The comment creation command containing content.</param>
    /// <returns>The ID of the newly created comment.</returns>
    /// <response code="201">Returns the ID of the created comment.</response>
    /// <response code="400">If the request is invalid.</response>
    /// <response code="404">If the post or user is not found.</response>
    [HttpPost("post/{postId}")]
    [Consumes("application/json", "application/x-msgpack")]
    [Produces("application/json", "application/x-msgpack")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Guid>> Create(Guid postId, [FromQuery] Guid userId, [FromBody] CreateCommentCommand command)
    {
        var createCommand = command with { PostId = postId, UserId = userId };
        var commentId = await _mediator.Send(createCommand);
        return CreatedAtAction(nameof(GetById), new { id = commentId }, commentId);
    }

    /// <summary>
    /// Updates an existing comment.
    /// </summary>
    /// <param name="id">The unique identifier of the comment to update.</param>
    /// <param name="userId">The user ID performing the update</param>
    /// <param name="command">The comment update command containing new content.</param>
    /// <returns>No content if successful.</returns>
    /// <response code="204">Comment successfully updated.</response>
    /// <response code="404">If the comment is not found.</response>
    /// <response code="403">If the user is not the comment creator.</response>
    [HttpPut("{id}")]
    [Consumes("application/json", "application/x-msgpack")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Update(Guid id, [FromQuery] Guid userId, [FromBody] UpdateCommentCommand command)
    {
        var updateCommand = command with { Id = id, UserId = userId };
        await _mediator.Send(updateCommand);
        return NoContent();
    }

    /// <summary>
    /// Deletes a comment.
    /// </summary>
    /// <param name="id">The unique identifier of the comment to delete.</param>
    /// <param name="userId">The user ID performing the deletion</param>
    /// <returns>No content if successful.</returns>
    /// <response code="204">Comment successfully deleted.</response>
    /// <response code="404">If the comment is not found.</response>
    /// <response code="403">If the user is not the comment creator.</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Delete(Guid id, [FromQuery] Guid userId)
    {
        var command = new DeleteCommentCommand { Id = id, UserId = userId };
        await _mediator.Send(command);
        return NoContent();
    }
}
