using MediatR;
using Microsoft.AspNetCore.Mvc;
using Medhasya.Smriti.Application.Follows.Commands;
using Medhasya.Smriti.Application.Follows.Models;
using Medhasya.Smriti.Application.Follows.Queries;

namespace Medhasya.Smriti.Api.Controllers;

/// <summary>
/// API controller for managing follow relationships between users.
/// Follows are unidirectional - User A can follow User B without reciprocal follow.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json", "application/x-msgpack")]
public class FollowsController : ControllerBase
{
   private readonly IMediator _mediator;

 /// <summary>
    /// Initializes the FollowsController with required dependencies.
  /// </summary>
    public FollowsController(IMediator mediator)
   {
   _mediator = mediator;
   }

    /// <summary>
   /// Follow a user.
    /// Creates a unidirectional follow relationship.
    /// </summary>
   /// <param name="followingId">User ID to follow.</param>
    /// <param name="followerId">Follower's user ID.</param>
    /// <returns>The created follow relationship ID.</returns>
    [HttpPost("{followingId}")]
   [Produces("application/json", "application/x-msgpack")]
[ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
  [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ResponseCache(Duration = 0, NoStore = true)]
    public async Task<ActionResult<Guid>> FollowUser(Guid followingId, [FromQuery] Guid followerId)
   {
    if (followingId == Guid.Empty || followerId == Guid.Empty)
        {
   return BadRequest("Invalid follower or following ID");
  }

      var command = new FollowUserCommand
      {
   FollowerId = followerId,
    FollowingId = followingId
     };

    var result = await _mediator.Send(command);
      return CreatedAtAction(nameof(FollowUser), new { followingId }, result);
    }

    /// <summary>
   /// Unfollow a user.
 /// Removes the follow relationship (soft delete).
 /// </summary>
  [HttpDelete("{followingId}")]
  [Produces("application/json", "application/x-msgpack")]
  [ProducesResponseType(StatusCodes.Status204NoContent)]
[ProducesResponseType(StatusCodes.Status404NotFound)]
    [ResponseCache(Duration = 0, NoStore = true)]
    public async Task<IActionResult> UnfollowUser(Guid followingId, [FromQuery] Guid followerId)
   {
    if (followingId == Guid.Empty || followerId == Guid.Empty)
  {
      return BadRequest("Invalid follower or following ID");
        }

var command = new UnfollowUserCommand
        {
 FollowerId = followerId,
         FollowingId = followingId
        };

  await _mediator.Send(command);
    return NoContent();
  }

    /// <summary>
   /// Get user followers.
  /// Returns paginated list of users following the specified user.
  /// </summary>
    [HttpGet("followers/{userId}")]
  [Produces("application/json", "application/x-msgpack")]
    [ProducesResponseType(typeof(IReadOnlyList<FollowDto>), StatusCodes.Status200OK)]
 [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ResponseCache(Duration = 120, VaryByQueryKeys = ["page", "pageSize"])]
    public async Task<ActionResult<IReadOnlyList<FollowDto>>> GetFollowers(
     Guid userId,
    [FromQuery] int page = 1,
  [FromQuery] int pageSize = 20)
   {
      if (userId == Guid.Empty)
   {
     return BadRequest("Invalid user ID");
  }

      if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > 100) pageSize = 20;

   var query = new GetUserFollowersQuery
{
        UserId = userId,
      Page = page,
       PageSize = pageSize
    };

  var followers = await _mediator.Send(query);
      return Ok(followers);
 }

 /// <summary>
  /// Get users that this user is following.
   /// Returns paginated list of users being followed.
   /// </summary>
    [HttpGet("following/{userId}")]
  [Produces("application/json", "application/x-msgpack")]
  [ProducesResponseType(typeof(IReadOnlyList<FollowDto>), StatusCodes.Status200OK)]
   [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ResponseCache(Duration = 120, VaryByQueryKeys = ["page", "pageSize"])]
    public async Task<ActionResult<IReadOnlyList<FollowDto>>> GetFollowing(
       Guid userId,
 [FromQuery] int page = 1,
  [FromQuery] int pageSize = 20)
 {
     if (userId == Guid.Empty)
   {
     return BadRequest("Invalid user ID");
  }

      if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > 100) pageSize = 20;

     var query = new GetUserFollowingQuery
   {
     UserId = userId,
   Page = page,
         PageSize = pageSize
       };

 var following = await _mediator.Send(query);
   return Ok(following);
   }

    /// <summary>
/// Check if follower is following user.
  /// </summary>
    [HttpGet("is-following/{followingId}")]
 [Produces("application/json", "application/x-msgpack")]
  [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    [ResponseCache(Duration = 120, VaryByQueryKeys = ["followerId"])]
    public async Task<ActionResult<bool>> IsFollowing(Guid followingId, [FromQuery] Guid followerId)
{
        if (followingId == Guid.Empty || followerId == Guid.Empty)
        {
   return BadRequest("Invalid IDs");
      }

        var query = new IsFollowingQuery
    {
    FollowerId = followerId,
            FollowingId = followingId
       };

       var result = await _mediator.Send(query);
     return Ok(result);
}

    /// <summary>
   /// Get follower and following counts for a user.
    /// </summary>
    [HttpGet("count/{userId}")]
  [Produces("application/json", "application/x-msgpack")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
 [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ResponseCache(Duration = 60)]
    public async Task<ActionResult<object>> GetCounts(Guid userId)
  {
 if (userId == Guid.Empty)
   {
     return BadRequest("Invalid user ID");
  }

       var followerCountQuery = new GetFollowerCountQuery { UserId = userId };
   var followingCountQuery = new GetFollowingCountQuery { UserId = userId };

  var followerCount = await _mediator.Send(followerCountQuery);
      var followingCount = await _mediator.Send(followingCountQuery);

        return Ok(new { followerCount, followingCount });
   }
}
