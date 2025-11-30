using MediatR;
using Moq;
using Xunit;
using Medhasya.Smriti.Application.Notifications.Commands;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Domain.Entities;

namespace Medhasya.Smriti.Api.UnitTest;

public class MarkAsReadCommandHandlerTests
{
    private readonly Mock<INotificationRepository> _notificationRepositoryMock;
    private readonly MarkAsReadCommandHandler _handler;

    public MarkAsReadCommandHandlerTests()
    {
        _notificationRepositoryMock = new Mock<INotificationRepository>();
        _handler = new MarkAsReadCommandHandler(_notificationRepositoryMock.Object);
  }

    [Fact]
    public async Task Handle_WithValidCommand_MarksNotificationAsRead()
    {
        // Arrange
      var notificationId = Guid.NewGuid();
   var userId = Guid.NewGuid();
        var senderId = Guid.NewGuid();

        var notification = new Notification
        {
Id = notificationId,
 SenderId = senderId,
 ReceiverId = userId,
  Type = "Like",
        Title = "Post Liked",
          Message = "Your post was liked",
         IsRead = false,
     CreatedAt = DateTime.UtcNow
        };

     var command = new MarkAsReadCommand
        {
            NotificationId = notificationId,
   UserId = userId
        };

        _notificationRepositoryMock.Setup(r => r.GetByIdAsync(notificationId))
        .ReturnsAsync(notification);

        _notificationRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Notification>()))
            .Returns(Task.CompletedTask);

       // Act
        var result = await _handler.Handle(command, CancellationToken.None);

     // Assert
        Assert.Equal(Unit.Value, result);
        Assert.True(notification.IsRead);
        _notificationRepositoryMock.Verify(r => r.UpdateAsync(notification), Times.Once);
    }

  [Fact]
   public async Task Handle_WithNonExistentNotification_ThrowsKeyNotFoundException()
    {
    // Arrange
        var notificationId = Guid.NewGuid();
       var userId = Guid.NewGuid();

        var command = new MarkAsReadCommand
        {
      NotificationId = notificationId,
       UserId = userId
    };

       _notificationRepositoryMock.Setup(r => r.GetByIdAsync(notificationId))
         .ReturnsAsync((Notification)null!);

      // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
    _handler.Handle(command, CancellationToken.None));
   }

    [Fact]
   public async Task Handle_WithUnauthorizedUser_ThrowsUnauthorizedAccessException()
    {
    // Arrange
 var notificationId = Guid.NewGuid();
      var userId = Guid.NewGuid();
      var otherUserId = Guid.NewGuid();
    var senderId = Guid.NewGuid();

      var notification = new Notification
       {
  Id = notificationId,
   SenderId = senderId,
       ReceiverId = otherUserId, // Different user
 Type = "Like",
      IsRead = false
       };

     var command = new MarkAsReadCommand
   {
     NotificationId = notificationId,
UserId = userId
    };

    _notificationRepositoryMock.Setup(r => r.GetByIdAsync(notificationId))
   .ReturnsAsync(notification);

      // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
      _handler.Handle(command, CancellationToken.None));
    }

  [Fact]
    public async Task Handle_SetsReadAtTimestamp()
   {
       // Arrange
 var notificationId = Guid.NewGuid();
        var userId = Guid.NewGuid();
       var senderId = Guid.NewGuid();
        var beforeTime = DateTime.UtcNow;

      var notification = new Notification
       {
          Id = notificationId,
    SenderId = senderId,
        ReceiverId = userId,
     Type = "Like",
     IsRead = false,
            CreatedAt = DateTime.UtcNow.AddMinutes(-5),
 ReadAt = null
      };

        var command = new MarkAsReadCommand
        {
   NotificationId = notificationId,
       UserId = userId
     };

  _notificationRepositoryMock.Setup(r => r.GetByIdAsync(notificationId))
  .ReturnsAsync(notification);

    _notificationRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Notification>()))
  .Callback<Notification>(n =>
      {
  Assert.NotNull(n.ReadAt);
          Assert.True(n.ReadAt >= beforeTime);
            })
   .Returns(Task.CompletedTask);

      // Act
     await _handler.Handle(command, CancellationToken.None);

       // Assert
  _notificationRepositoryMock.Verify(r => r.UpdateAsync(notification), Times.Once);
    }
}
