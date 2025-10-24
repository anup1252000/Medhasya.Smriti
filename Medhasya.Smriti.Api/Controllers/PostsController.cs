using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Medhasya.Smriti.Application.Posts.Commands;
using Medhasya.Smriti.Application.Posts.Models;
using Medhasya.Smriti.Application.Posts.Queries;

namespace Medhasya.Smriti.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PostsController : ControllerBase
{
    private readonly IMediator _mediator;

    public PostsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(PostDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PostDto>> GetById(Guid id)
    {
        var currentUserId = GetCurrentUserId();
        var query = new GetPostByIdQuery { Id = id, CurrentUserId = currentUserId };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("feed")]
    [ProducesResponseType(typeof(IReadOnlyList<PostDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PostDto>>> GetFeed([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var currentUserId = GetCurrentUserId();
        var query = new GetUserFeedQuery { UserId = currentUserId, Page = page, PageSize = pageSize };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Guid>> Create([FromBody] CreatePostCommand command)
    {
        var currentUserId = GetCurrentUserId();
        command = command with { UserId = currentUserId };
        var postId = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = postId }, postId);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePostCommand command)
    {
        var currentUserId = GetCurrentUserId();
        command = command with { Id = id, UserId = currentUserId };
        await _mediator.Send(command);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var currentUserId = GetCurrentUserId();
        var command = new DeletePostCommand { Id = id, UserId = currentUserId };
        await _mediator.Send(command);
        return NoContent();
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "sub")
            ?? throw new UnauthorizedAccessException("User is not authenticated");

        return Guid.Parse(userIdClaim.Value);
    }
}