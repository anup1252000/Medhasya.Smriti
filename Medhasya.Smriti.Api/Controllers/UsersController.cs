using MediatR;
using Microsoft.AspNetCore.Mvc;
using Medhasya.Smriti.Application.Users.Queries;
using Medhasya.Smriti.Application.Users.Commands;
using Medhasya.Smriti.Domain.Entities;

namespace Medhasya.Smriti.Api.Controllers;

/// <summary>
/// API endpoints for managing users.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json", "application/x-msgpack")]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;
    /// <summary>
    /// Initializes a new instance of the <see cref="UsersController"/> class.
    /// </summary>
    /// <param name="mediator">The mediator instance.</param>
    public UsersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Gets a user by their unique identifier.
    /// </summary>
    /// <param name="id">The user's unique identifier.</param>
    /// <returns>The user if found; otherwise, NotFound.</returns>
    /// <response code="200">Returns the user.</response>
    /// <response code="404">If the user is not found.</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(User), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var user = await _mediator.Send(new GetUserByIdQuery(id));
        if (user == null) return NotFound();
        return Ok(user);
    }

    /// <summary>
    /// Creates a new user.
    /// </summary>
    /// <param name="command">The user creation command.</param>
    /// <returns>The created user.</returns>
    /// <response code="201">Returns the newly created user.</response>
    /// <response code="400">If the request is invalid.</response>
    [HttpPost]
    [Consumes("application/json", "application/x-msgpack")]
    [ProducesResponseType(typeof(User), 201)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Create([FromBody] CreateUserCommand command)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { Error = string.Join(", ", ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)) });
        }

        try
        {
            var user = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
        }
        catch (Exception ex)
        {
            return BadRequest(new { Error = ex.Message });
        }
    }

    /// <summary>
    /// Updates an existing user.
    /// </summary>
    /// <param name="id">The ID of the user to update.</param>
    /// <param name="command">The user update command.</param>
    /// <returns>The updated user.</returns>
    /// <response code="200">Returns the updated user.</response>
    /// <response code="400">If the request is invalid.</response>
    /// <response code="404">If the user is not found.</response>
    [HttpPut("{id}")]
    [Consumes("application/json", "application/x-msgpack")]
    [ProducesResponseType(typeof(User), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateUserCommand command)
    {
        if (id != command.Id)
        {
            return BadRequest(new { Error = "ID in URL must match ID in request body" });
        }

        if (!ModelState.IsValid)
        {
            return BadRequest(new { Error = string.Join(", ", ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)) });
        }

        try
        {
            var user = await _mediator.Send(command);
            return Ok(user);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { Error = ex.Message });
        }
        catch (Exception ex)
        {
            return BadRequest(new { Error = ex.Message });
        }
    }
}
