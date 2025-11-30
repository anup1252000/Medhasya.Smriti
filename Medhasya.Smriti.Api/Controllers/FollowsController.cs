using MediatR;
using Microsoft.AspNetCore.Mvc;
using Medhasya.Smriti.Application.Follows.Commands;
using Medhasya.Smriti.Application.Follows.Models;
using Medhasya.Smriti.Application.Follows.Queries;

namespace Medhasya.Smriti.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FollowsController : ControllerBase
{
   private readonly IMediator _mediator;

 public FollowsController(IMediator mediator)
  {
      _mediator = mediator;
   }

    /// <summary>
  /// Follow a user.
    /// </summary>
 [HttpPost("{followingId}")]
   [Produces("application/json")]
[ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
  [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Guid>> FollowUser(Guid followingId, [FromQuery] Guid followerId)
   {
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
 /// </summary>
  [HttpDelete("{followingId}")]
  [ProducesResponseType(StatusCodes.Status204NoContent)]
[ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UnfollowUser(Guid followingId, [FromQuery] Guid followerId)
   {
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
  /// </summary>
    [HttpGet("followers/{userId}")]
  [Produces("application/json")]
    [ProducesResponseType(typeof(IReadOnlyList<FollowDto>), StatusCodes.Status200OK)]
 [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<FollowDto>>> GetFollowers(
     Guid userId,
    [FromQuery] int page = 1,
  [FromQuery] int pageSize = 20)
   {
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
   /// </summary>
    [HttpGet("following/{userId}")]
  [Produces("application/json")]
  [ProducesResponseType(typeof(IReadOnlyList<FollowDto>), StatusCodes.Status200OK)]
   [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<FollowDto>>> GetFollowing(
       Guid userId,
 [FromQuery] int page = 1,
  [FromQuery] int pageSize = 20)
 {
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
 [Produces("application/json")]
  [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    public async Task<ActionResult<bool>> IsFollowing(Guid followingId, [FromQuery] Guid followerId)
{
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
  [Produces("application/json")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
 [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<object>> GetCounts(Guid userId)
    {
       var followerCountQuery = new GetFollowerCountQuery { UserId = userId };
        var followingCountQuery = new GetFollowingCountQuery { UserId = userId };

  var followerCount = await _mediator.Send(followerCountQuery);
      var followingCount = await _mediator.Send(followingCountQuery);

        return Ok(new { followerCount, followingCount });
   }
}
