using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using Medhasya.Smriti.Api.Controllers;
using Medhasya.Smriti.Application.Notifications.Commands;
using Medhasya.Smriti.Application.Notifications.Models;
using Medhasya.Smriti.Application.Notifications.Queries;

namespace Medhasya.Smriti.Api.UnitTest;

public class NotificationsControllerTests
{
    private readonly Mock<IMediator> _mediatorMock;
    private readonly NotificationsController _controller;

    public NotificationsControllerTests()
    {
        _mediatorMock = new Mock<IMediator>();
        _controller = new NotificationsController(_mediatorMock.Object);
    }

   [Fact]
    public async Task GetNotifications_WithValidUserId_ReturnsOkWithNotifications()
    {
        // Arrange
        var userId = Guid.NewGuid();
 var notifications = new List<NotificationDto>
      {
       new() { Id = Guid.NewGuid(), UserId = userId, Type = "Like", Title = "Post Liked", Message = "Your post was liked" },
     new() { Id = Guid.NewGuid(), UserId = userId, Type = "Comment", Title = "New Comment", Message = "Someone commented on your post" }
};

   _mediatorMock.Setup(m => m.Send(It.IsAny<GetUserNotificationsQuery>(), default))
    .ReturnsAsync(notifications.AsReadOnly());

  // Act
        var result = await _controller.GetNotifications(userId);

       // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
     var returnedNotifications = Assert.IsAssignableFrom<IReadOnlyList<NotificationDto>>(okResult.Value);
    Assert.Equal(2, returnedNotifications.Count);
   }

    [Fact]
   public async Task GetNotifications_WithUnreadOnly_ReturnsOnlyUnreadNotifications()
    {
     // Arrange
        var userId = Guid.NewGuid();
      var unreadNotifications = new List<NotificationDto>
        {
    new() { Id = Guid.NewGuid(), UserId = userId, Type = "Like", Title = "Post Liked", IsRead = false }
      };

      _mediatorMock.Setup(m => m.Send(It.IsAny<GetUserNotificationsQuery>(), default))
     .ReturnsAsync(unreadNotifications.AsReadOnly());

     // Act
        var result = await _controller.GetNotifications(userId, unreadOnly: true);

     // Assert
    var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedNotifications = Assert.IsAssignableFrom<IReadOnlyList<NotificationDto>>(okResult.Value);
   Assert.Single(returnedNotifications);
    Assert.False(returnedNotifications.First().IsRead);
   }

    [Fact]
    public async Task GetUnreadCount_WithValidUserId_ReturnsUnreadCount()
    {
      // Arrange
        var userId = Guid.NewGuid();
        var unreadCount = 5;

   _mediatorMock.Setup(m => m.Send(It.IsAny<GetUnreadCountQuery>(), default))
.ReturnsAsync(unreadCount);

    // Act
       var result = await _controller.GetUnreadCount(userId);

       // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
     Assert.Equal(unreadCount, (int)okResult.Value!);
    }

   [Fact]
  public async Task MarkAsRead_WithValidNotification_ReturnsNoContent()
    {
  // Arrange
   var notificationId = Guid.NewGuid();
       var userId = Guid.NewGuid();

     _mediatorMock.Setup(m => m.Send(It.IsAny<MarkAsReadCommand>(), default))
            .Returns(Task.FromResult(Unit.Value));

       // Act
    var result = await _controller.MarkAsRead(notificationId, userId);

   // Assert
      Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task MarkAllAsRead_WithValidUserId_ReturnsNoContent()
 {
       // Arrange
  var userId = Guid.NewGuid();

       _mediatorMock.Setup(m => m.Send(It.IsAny<MarkAllAsReadCommand>(), default))
    .Returns(Task.FromResult(Unit.Value));

      // Act
        var result = await _controller.MarkAllAsRead(userId);

  // Assert
        Assert.IsType<NoContentResult>(result);
   }

    [Fact]
    public async Task DeleteNotification_WithValidNotification_ReturnsNoContent()
   {
       // Arrange
        var notificationId = Guid.NewGuid();
     var userId = Guid.NewGuid();

_mediatorMock.Setup(m => m.Send(It.IsAny<DeleteNotificationCommand>(), default))
       .Returns(Task.FromResult(Unit.Value));

      // Act
    var result = await _controller.DeleteNotification(notificationId, userId);

     // Assert
 Assert.IsType<NoContentResult>(result);
   }

    [Fact]
    public async Task GetNotifications_WithPagination_AppliesPaginationParameters()
   {
      // Arrange
        var userId = Guid.NewGuid();
      var page = 2;
     var pageSize = 15;
  var notifications = new List<NotificationDto>();

      _mediatorMock.Setup(m => m.Send(It.IsAny<GetUserNotificationsQuery>(), default))
          .ReturnsAsync(notifications.AsReadOnly());

     // Act
    await _controller.GetNotifications(userId, page, pageSize);

      // Assert
        _mediatorMock.Verify(m => m.Send(
      It.Is<GetUserNotificationsQuery>(q => 
      q.UserId == userId && 
     q.Page == page && 
         q.PageSize == pageSize), 
       default), Times.Once);
   }

  [Fact]
    public async Task MarkAsRead_UnauthorizedUser_ThrowsException()
   {
    // Arrange
       var notificationId = Guid.NewGuid();
    var userId = Guid.NewGuid();

     _mediatorMock.Setup(m => m.Send(It.IsAny<MarkAsReadCommand>(), default))
   .ThrowsAsync(new UnauthorizedAccessException("You cannot mark another user's notification as read"));

      // Act & Assert
      await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
         _controller.MarkAsRead(notificationId, userId));
  }
}
