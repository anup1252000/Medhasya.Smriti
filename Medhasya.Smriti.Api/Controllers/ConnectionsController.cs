using MediatR;
using Microsoft.AspNetCore.Mvc;
using Medhasya.Smriti.Application.Connections.Commands;
using Medhasya.Smriti.Application.Connections.Models;
using Medhasya.Smriti.Application.Connections.Queries;

namespace Medhasya.Smriti.Api.Controllers;

/// <summary>
/// API controller for managing user connections (LinkedIn-style).
/// Handles connection requests, acceptances, and suggestions using graph database.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ConnectionsController : ControllerBase
{
    private readonly IMediator _mediator;

    /// <summary>
  /// Initializes a new instance of the ConnectionsController class.
    /// </summary>
    /// <param name="mediator">The MediatR mediator for sending commands and queries.</param>
    public ConnectionsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Sends a connection request to another user.
    /// </summary>
    /// <param name="receiverId">The user ID to send the connection request to</param>
    /// <param name="requesterId">The user ID sending the request (optional)</param>
    /// <returns>The created connection ID</returns>
    /// <response code="201">Connection request sent successfully</response>
    /// <response code="400">If request is invalid</response>
    /// <response code="404">If user not found</response>
    [HttpPost("request/{receiverId}")]
    [Produces("application/json", "application/x-msgpack")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Guid>> SendConnectionRequest(Guid receiverId, [FromQuery] Guid? requesterId = null)
    {
        // Use provided requesterId or generate a guest ID
        var userId = requesterId ?? Guid.NewGuid();

        if (userId == receiverId)
          return BadRequest("Cannot send connection request to yourself");

        var command = new SendConnectionRequestCommand
        {
      RequesterId = userId,
ReceiverId = receiverId
        };

        var connectionId = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetConnection), new { connectionId }, connectionId);
    }

    /// <summary>
    /// Gets a specific connection by ID.
    /// </summary>
    /// <param name="connectionId">The connection ID</param>
    /// <returns>The connection details</returns>
    /// <response code="200">Returns the connection</response>
    /// <response code="404">If connection not found</response>
    [HttpGet("{connectionId}")]
    [Produces("application/json", "application/x-msgpack")]
    [ProducesResponseType(typeof(ConnectionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetConnection(Guid connectionId)
    {
        try
    {
       var query = new GetConnectionByIdQuery { ConnectionId = connectionId };
     var connection = await _mediator.Send(query);
            
            if (connection == null)
        return NotFound(new { message = $"Connection {connectionId} not found" });
        
            return Ok(connection);
        }
        catch (KeyNotFoundException ex)
        {
   return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Gets all connections for a user.
    /// </summary>
 /// <param name="userId">The user ID to get connections for</param>
    /// <param name="status">Optional: filter by connection status (Pending, Accepted, Declined)</param>
    /// <returns>List of connections</returns>
    /// <response code="200">Returns user's connections</response>
    /// <response code="404">If user not found</response>
    [HttpGet("user/{userId}")]
    [Produces("application/json", "application/x-msgpack")]
    [ProducesResponseType(typeof(IReadOnlyList<ConnectionDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<ConnectionDto>>> GetUserConnections(Guid userId, [FromQuery] string? status = null)
    {
  var query = new GetUserConnectionsQuery { UserId = userId, Status = status };
      var connections = await _mediator.Send(query);
        return Ok(connections);
    }

    /// <summary>
    /// Accepts a pending connection request.
    /// </summary>
    /// <param name="connectionId">The connection ID to accept</param>
    /// <param name="userId">The user ID accepting the request</param>
    /// <returns>No content</returns>
    /// <response code="204">Connection accepted successfully</response>
    /// <response code="403">If user is not the connection receiver</response>
    /// <response code="404">If connection not found</response>
    [HttpPut("{connectionId}/accept")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AcceptConnection(Guid connectionId, [FromQuery] Guid userId)
    {
   var command = new AcceptConnectionRequestCommand
    {
            ConnectionId = connectionId,
      UserId = userId
        };

    await _mediator.Send(command);
        return NoContent();
    }

    /// <summary>
    /// Declines a pending connection request.
    /// </summary>
    /// <param name="connectionId">The connection ID to decline</param>
    /// <param name="userId">The user ID declining the request</param>
  /// <returns>No content</returns>
    /// <response code="204">Connection declined successfully</response>
    /// <response code="403">If user is not the connection receiver</response>
    /// <response code="404">If connection not found</response>
    [HttpPut("{connectionId}/decline")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeclineConnection(Guid connectionId, [FromQuery] Guid userId)
    {
    var command = new DeclineConnectionRequestCommand
      {
        ConnectionId = connectionId,
            UserId = userId
        };

      await _mediator.Send(command);
        return NoContent();
    }

    /// <summary>
    /// Removes an existing connection.
    /// </summary>
    /// <param name="connectionId">The connection ID to remove</param>
    /// <param name="userId">The user ID removing the connection</param>
    /// <returns>No content</returns>
/// <response code="204">Connection removed successfully</response>
    /// <response code="403">If user is not a participant in the connection</response>
    /// <response code="404">If connection not found</response>
    [HttpDelete("{connectionId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveConnection(Guid connectionId, [FromQuery] Guid userId)
    {
        var command = new RemoveConnectionCommand
        {
            ConnectionId = connectionId,
       UserId = userId
    };

        await _mediator.Send(command);
    return NoContent();
    }

 /// <summary>
  /// Checks the connection status between two users.
    /// </summary>
    /// <param name="userId1">First user ID</param>
 /// <param name="userId2">Second user ID</param>
    /// <returns>Connection status or null if not connected</returns>
    /// <response code="200">Returns connection status</response>
    [HttpGet("status")]
    [Produces("application/json", "application/x-msgpack")]
  [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
    public async Task<ActionResult<string?>> CheckConnectionStatus([FromQuery] Guid userId1, [FromQuery] Guid userId2)
    {
     var query = new CheckConnectionStatusQuery
        {
            UserId1 = userId1,
    UserId2 = userId2
        };

        var status = await _mediator.Send(query);
  return Ok(status);
    }

    /// <summary>
    /// Gets connection recommendations (suggested people to connect with).
    /// </summary>
    /// <param name="userId">The user ID to get recommendations for</param>
    /// <param name="limit">Maximum number of recommendations (default 10)</param>
    /// <returns>List of recommended connections</returns>
    /// <response code="200">Returns recommended connections</response>
    [HttpGet("{userId}/recommendations")]
    [Produces("application/json", "application/x-msgpack")]
    [ProducesResponseType(typeof(IReadOnlyList<ConnectionRecommendationDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ConnectionRecommendationDto>>> GetRecommendations(Guid userId, [FromQuery] int limit = 10)
    {
           var query = new GetRecommendedConnectionsQuery { UserId = userId, Limit = limit };
        var recommendations = await _mediator.Send(query);
        return Ok(recommendations);
    }

    /// <summary>
    /// Gets pending connection requests for a user.
    /// </summary>
    /// <param name="userId">The user ID to get pending requests for</param>
    /// <returns>List of pending requests</returns>
    /// <response code="200">Returns pending requests</response>
    [HttpGet("{userId}/pending-requests")]
    [Produces("application/json", "application/x-msgpack")]
    [ProducesResponseType(typeof(IReadOnlyList<PendingConnectionRequestDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PendingConnectionRequestDto>>> GetPendingRequests(Guid userId)
    {
        try
        {
            var query = new GetPendingConnectionRequestsQuery { UserId = userId };
 var pendingRequests = await _mediator.Send(query);
            return Ok(pendingRequests);
        }
      catch (Exception ex)
      {
            return StatusCode(StatusCodes.Status500InternalServerError, 
         new { message = "Error retrieving pending requests", error = ex.Message });
   }
    }

 /// <summary>
    /// Gets connection statistics for a user.
    /// </summary>
    /// <param name="userId">The user ID to get statistics for</param>
    /// <returns>Connection counts by status</returns>
    /// <response code="200">Returns connection statistics</response>
    [HttpGet("{userId}/statistics")]
    [Produces("application/json", "application/x-msgpack")]
    [ProducesResponseType(StatusCodes.Status200OK)]
  public async Task<IActionResult> GetConnectionStatistics(Guid userId)
    {
        var connections = await _mediator.Send(new GetUserConnectionsQuery { UserId = userId });

        var stats = new
   {
            total = connections.Count,
     accepted = connections.Count(c => c.Status == "Accepted"),
     pending = connections.Count(c => c.Status == "Pending"),
            declined = connections.Count(c => c.Status == "Declined")
        };

        return Ok(stats);
    }
}
