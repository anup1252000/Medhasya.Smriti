using MediatR;
using Microsoft.AspNetCore.Mvc;
using Medhasya.Smriti.Application.Notifications.Commands;
using Medhasya.Smriti.Application.Notifications.Models;
using Medhasya.Smriti.Application.Notifications.Queries;

namespace Medhasya.Smriti.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificationsController : ControllerBase
{
    private readonly IMediator _mediator;

    public NotificationsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Gets all notifications for the current user.
    /// </summary>
    [HttpGet("{userId}")]
    [Produces("application/json")]
    [ProducesResponseType(typeof(IReadOnlyList<NotificationDto>), StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<NotificationDto>>> GetNotifications(
        Guid userId,
     [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] bool unreadOnly = false)
    {
        var query = new GetUserNotificationsQuery
        {
         UserId = userId,
  Page = page,
     PageSize = pageSize,
      UnreadOnly = unreadOnly
      };

   var notifications = await _mediator.Send(query);
        return Ok(notifications);
    }

    /// <summary>
    /// Gets unread notification count.
 /// </summary>
    [HttpGet("{userId}/unread-count")]
    [Produces("application/json")]
    [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
  public async Task<ActionResult<int>> GetUnreadCount(Guid userId)
    {
        var query = new GetUnreadCountQuery { UserId = userId };
        var count = await _mediator.Send(query);
        return Ok(count);
    }

    /// <summary>
    /// Marks a notification as read.
    /// </summary>
    [HttpPut("{notificationId}/read")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> MarkAsRead(Guid notificationId, [FromQuery] Guid userId)
  {
        var command = new MarkAsReadCommand
       {
    NotificationId = notificationId,
            UserId = userId
      };

        await _mediator.Send(command);
      return NoContent();
    }

    /// <summary>
    /// Marks all notifications as read.
    /// </summary>
    [HttpPut("mark-all-read")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
  public async Task<IActionResult> MarkAllAsRead([FromQuery] Guid userId)
    {
     var command = new MarkAllAsReadCommand { UserId = userId };
        await _mediator.Send(command);
   return NoContent();
    }

    /// <summary>
    /// Deletes a notification.
    /// </summary>
    [HttpDelete("{notificationId}")]
  [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
   [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> DeleteNotification(Guid notificationId, [FromQuery] Guid userId)
    {
        var command = new DeleteNotificationCommand
        {
 NotificationId = notificationId,
      UserId = userId
        };

    await _mediator.Send(command);
        return NoContent();
    }
}
