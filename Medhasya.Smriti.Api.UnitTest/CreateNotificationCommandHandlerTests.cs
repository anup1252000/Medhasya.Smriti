using Moq;
using Xunit;
using Medhasya.Smriti.Application.Notifications.Commands;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Domain.Entities;

namespace Medhasya.Smriti.Api.UnitTest;

public class CreateNotificationCommandHandlerTests
{
    private readonly Mock<INotificationRepository> _notificationRepositoryMock;
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly CreateNotificationCommandHandler _handler;

    public CreateNotificationCommandHandlerTests()
    {
        _notificationRepositoryMock = new Mock<INotificationRepository>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _handler = new CreateNotificationCommandHandler(_notificationRepositoryMock.Object, _userRepositoryMock.Object);
    }

  [Fact]
    public async Task Handle_WithValidCommand_CreatesNotificationSuccessfully()
    {
        // Arrange
        var senderId = Guid.NewGuid();
        var receiverId = Guid.NewGuid();
  var command = new CreateNotificationCommand
        {
       SenderId = senderId,
 ReceiverId = receiverId,
Type = "Like",
        Title = "Post Liked",
   Message = "Your post was liked",
Data = "{\"postId\": \"123\"}"
        };

        var senderUser = new User { Id = senderId, Email = "sender@test.com", FirstName = "John", LastName = "Doe" };
  var receiverUser = new User { Id = receiverId, Email = "receiver@test.com", FirstName = "Jane", LastName = "Smith" };

 _userRepositoryMock.Setup(r => r.GetByIdAsync(senderId))
  .ReturnsAsync(senderUser);
        _userRepositoryMock.Setup(r => r.GetByIdAsync(receiverId))
            .ReturnsAsync(receiverUser);

        _notificationRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Notification>()))
            .ReturnsAsync((Notification n) => n);

    // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotEqual(Guid.Empty, result);
        _notificationRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Notification>()), Times.Once);
        _userRepositoryMock.Verify(r => r.GetByIdAsync(senderId), Times.Once);
        _userRepositoryMock.Verify(r => r.GetByIdAsync(receiverId), Times.Once);
    }

    [Fact]
    public async Task Handle_WithInvalidSenderId_ThrowsKeyNotFoundException()
    {
     // Arrange
        var senderId = Guid.NewGuid();
        var receiverId = Guid.NewGuid();
    var command = new CreateNotificationCommand
        {
            SenderId = senderId,
   ReceiverId = receiverId,
       Type = "Like"
  };

  _userRepositoryMock.Setup(r => r.GetByIdAsync(senderId))
            .ReturnsAsync((User)null!);

     // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _handler.Handle(command, CancellationToken.None));
    }

  [Fact]
    public async Task Handle_WithInvalidReceiverId_ThrowsKeyNotFoundException()
    {
   // Arrange
        var senderId = Guid.NewGuid();
  var receiverId = Guid.NewGuid();
        var command = new CreateNotificationCommand
        {
       SenderId = senderId,
            ReceiverId = receiverId,
  Type = "Like"
   };

        var senderUser = new User { Id = senderId, Email = "sender@test.com", FirstName = "John", LastName = "Doe" };

        _userRepositoryMock.Setup(r => r.GetByIdAsync(senderId))
    .ReturnsAsync(senderUser);
        _userRepositoryMock.Setup(r => r.GetByIdAsync(receiverId))
    .ReturnsAsync((User)null!);

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
         _handler.Handle(command, CancellationToken.None));
    }

  [Fact]
    public async Task Handle_SetsNotificationProperties_Correctly()
    {
        // Arrange
        var senderId = Guid.NewGuid();
    var receiverId = Guid.NewGuid();
        var relatedEntityId = Guid.NewGuid();
        var command = new CreateNotificationCommand
     {
            SenderId = senderId,
 ReceiverId = receiverId,
Type = "Comment",
      Title = "New Comment",
            Message = "Someone commented on your post",
            Data = "{\"commentId\": \"123\"}",
      RelatedEntityId = relatedEntityId
        };

     var senderUser = new User { Id = senderId, Email = "sender@test.com", FirstName = "John", LastName = "Doe" };
   var receiverUser = new User { Id = receiverId, Email = "receiver@test.com", FirstName = "Jane", LastName = "Smith" };

        Notification? capturedNotification = null;

 _userRepositoryMock.Setup(r => r.GetByIdAsync(senderId)).ReturnsAsync(senderUser);
     _userRepositoryMock.Setup(r => r.GetByIdAsync(receiverId)).ReturnsAsync(receiverUser);
_notificationRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Notification>()))
            .Callback<Notification>(n => capturedNotification = n)
            .ReturnsAsync((Notification n) => n);

   // Act
   await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotNull(capturedNotification);
        Assert.Equal(senderId, capturedNotification.SenderId);
        Assert.Equal(receiverId, capturedNotification.ReceiverId);
        Assert.Equal("Comment", capturedNotification.Type);
        Assert.Equal("New Comment", capturedNotification.Title);
        Assert.Equal("Someone commented on your post", capturedNotification.Message);
        Assert.Equal("{\"commentId\": \"123\"}", capturedNotification.Data);
        Assert.Equal(relatedEntityId, capturedNotification.RelatedEntityId);
        Assert.False(capturedNotification.IsRead);
    }
}
