using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Medhasya.Smriti.Application.Users.Commands;
using Medhasya.Smriti.Application.Users.Queries;
using Medhasya.Smriti.Domain.Entities;
using System.Security.Claims;

namespace Medhasya.Smriti.Api.Controllers;

/// <summary>
/// API endpoints for managing users with Azure B2C authentication.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json", "application/x-msgpack")]
//[Authorize]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IHttpContextAccessor _httpContextAccessor;

    /// <summary>
    /// Initializes a new instance of the <see cref="UsersController"/> class.
    /// </summary>
    /// <param name="mediator">The mediator instance.</param>
    /// <param name="httpContextAccessor">The HTTP context accessor for retrieving user claims.</param>
    public UsersController(IMediator mediator, IHttpContextAccessor httpContextAccessor)
    {
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
    }

    /// <summary>
    /// Gets a user by their unique identifier.
    /// </summary>
    /// <param name="id">The user's unique identifier.</param>
    /// <returns>The user if found; otherwise, NotFound.</returns>
    /// <response code="200">Returns the user.</response>
    /// <response code="404">If the user is not found.</response>
    /// <response code="400">If the ID is invalid.</response>
    [HttpGet("{id}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(User), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetById(Guid id)
    {
        if (id == Guid.Empty)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid ID",
                Detail = "User ID cannot be empty",
                Status = StatusCodes.Status400BadRequest
            });
        }

        var user = await _mediator.Send(new GetUserByIdQuery(id));
        if (user == null)
        {
            return NotFound(new ProblemDetails
            {
                Title = "User not found",
                Detail = $"User with ID {id} does not exist",
                Status = StatusCodes.Status404NotFound
            });
        }

        return Ok(user);
    }

    /// <summary>
    /// Gets the current authenticated user's profile.
    /// Requires Azure B2C authentication.
    /// </summary>
    /// <returns>The current user's profile.</returns>
    /// <response code="200">Returns the user profile.</response>
    /// <response code="401">If the user is not authenticated.</response>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(User), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetCurrentUser()
    {
        var userId = GetCurrentUserId();
        var user = await _mediator.Send(new GetUserByIdQuery(userId));

        if (user == null)
        {
            return NotFound(new ProblemDetails
            {
                Title = "User not found",
                Detail = "Current user profile not found",
                Status = StatusCodes.Status404NotFound
            });
        }

        return Ok(user);
    }

    /// <summary>
    /// Creates a new user from Azure B2C claims.
    /// </summary>
    /// <param name="command">The user creation command.</param>
    /// <returns>The created user.</returns>
    /// <response code="201">Returns the newly created user.</response>
    /// <response code="422">If the validation fails.</response>
    /// <response code="400">If a user with the same email already exists.</response>
    /// <response code="401">If the user is not authenticated.</response>
    [HttpPost]
    //[Authorize]
    [ProducesResponseType(typeof(User), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Create([FromBody] CreateUserCommand command)
    {
        if (!ModelState.IsValid)
        {
            return UnprocessableEntity(ModelState);
        }

        try
        {
            var user = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Creation failed",
                Detail = ex.Message,
                Status = StatusCodes.Status400BadRequest
            });
        }
    }

    /// <summary>
    /// Updates an existing user.
    /// Only the user themselves can update their profile.
    /// Requires Azure B2C authentication.
    /// </summary>
    /// <param name="id">The ID of the user to update.</param>
    /// <param name="command">The user update command.</param>
    /// <returns>The updated user.</returns>
    /// <response code="200">Returns the updated user.</response>
    /// <response code="404">If the user is not found.</response>
    /// <response code="422">If the validation fails.</response>
    /// <response code="400">If a user with the same email already exists or if the IDs don't match.</response>
    /// <response code="401">If the user is not authenticated.</response>
    /// <response code="403">If the user is trying to update another user's profile.</response>
    [HttpPut("{id}")]
    [Authorize]
    [ProducesResponseType(typeof(User), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateUserCommand command)
    {
        // Verify user is updating their own profile
        var currentUserId = GetCurrentUserId();
        if (id != currentUserId)
        {
            return Forbid("You can only update your own profile");
        }

        if (id != command.Id)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid request",
                Detail = "The ID in the URL must match the ID in the request body",
                Status = StatusCodes.Status400BadRequest
            });
        }

        if (!ModelState.IsValid)
        {
            return UnprocessableEntity(ModelState);
        }

        try
        {
            var user = await _mediator.Send(command);
            return Ok(user);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Update failed",
                Detail = ex.Message,
                Status = StatusCodes.Status400BadRequest
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ProblemDetails
            {
                Title = "User not found",
                Detail = ex.Message,
                Status = StatusCodes.Status404NotFound
            });
        }
    }

    /// <summary>
    /// Extracts the current user's ID from Azure B2C claims.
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
    /// Gets the current user's email from Azure B2C claims.
    /// </summary>
    /// <returns>The email address of the authenticated user.</returns>
    private string GetCurrentUserEmail()
    {
        return User.FindFirst(ClaimTypes.Email)?.Value
            ?? User.FindFirst("emails")?.Value
            ?? throw new UnauthorizedAccessException("Email not found in claims");
    }
}
