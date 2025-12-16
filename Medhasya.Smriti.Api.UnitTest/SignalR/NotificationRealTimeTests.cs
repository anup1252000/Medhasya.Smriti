using Xunit;
using Moq;
using Medhasya.Smriti.Application.Posts.Commands;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Domain.Entities;
using Medhasya.Smriti.Domain.SignalR.Messages;
using Medhasya.Smriti.Application.Services;
using Microsoft.Extensions.Logging;

namespace Medhasya.Smriti.Api.UnitTest.SignalR;

/// <summary>
/// Unit tests for real-time notification broadcasting
/// </summary>
public class NotificationRealTimeTests
{
  private readonly Mock<IPostRepository> _postRepositoryMock;
    private readonly Mock<IRepository<Like>> _likeRepositoryMock;
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<INotificationBroadcastService> _notificationServiceMock;
    private readonly Mock<ILogger<LikePostCommandHandler>> _loggerMock;
private readonly LikePostCommandHandler _handler;

    public NotificationRealTimeTests()
    {
        _postRepositoryMock = new Mock<IPostRepository>();
        _likeRepositoryMock = new Mock<IRepository<Like>>();
        _userRepositoryMock = new Mock<IUserRepository>();
     _notificationServiceMock = new Mock<INotificationBroadcastService>();
        _loggerMock = new Mock<ILogger<LikePostCommandHandler>>();

    _handler = new LikePostCommandHandler(
         _postRepositoryMock.Object,
            _likeRepositoryMock.Object,
            _userRepositoryMock.Object,
      _notificationServiceMock.Object,
_loggerMock.Object);
    }

    [Fact]
    public async Task LikePost_ShouldBroadcastNotification()
{
        // Arrange
        var userId = Guid.NewGuid();
        var postAuthorId = Guid.NewGuid();
        var postId = Guid.NewGuid();

 var post = new Post
        {
       Id = postId,
   UserId = postAuthorId,
   Content = "Test post content"
        };

        var user = new User
        {
  Id = userId,
     FirstName = "John",
    LastName = "Doe"
        };

        _postRepositoryMock.Setup(r => r.GetByIdAsync(postId)).ReturnsAsync(post);
   _userRepositoryMock.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync(user);
  _likeRepositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Like>());
    _likeRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Like>()))
            .ReturnsAsync(new Like { Id = Guid.NewGuid(), PostId = postId, UserId = userId });

var command = new LikePostCommand { PostId = postId, UserId = userId };

        // Act
    await _handler.Handle(command, CancellationToken.None);

        // Assert
        _notificationServiceMock.Verify(
            s => s.SendNotificationToUserAsync(
                It.Is<string>(u => u == postAuthorId.ToString()),
    It.IsAny<NotificationMessage>()),
        Times.Once);
    }

    [Fact]
    public async Task LikePost_ShouldNotBroadcastNotificationToSelfLike()
    {
        // Arrange
   var userId = Guid.NewGuid();
        var postId = Guid.NewGuid();

        var post = new Post
        {
            Id = postId,
        UserId = userId,
 Content = "Test post content"
        };

        var user = new User
        {
        Id = userId,
FirstName = "John",
            LastName = "Doe"
   };

        _postRepositoryMock.Setup(r => r.GetByIdAsync(postId)).ReturnsAsync(post);
     _userRepositoryMock.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync(user);
_likeRepositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Like>());
        _likeRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Like>()))
        .ReturnsAsync(new Like { Id = Guid.NewGuid(), PostId = postId, UserId = userId });

        var command = new LikePostCommand { PostId = postId, UserId = userId };

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _notificationServiceMock.Verify(
 s => s.SendNotificationToUserAsync(It.IsAny<string>(), It.IsAny<NotificationMessage>()),
       Times.Never);
    }

    [Fact]
    public async Task LikePost_NotificationShouldContainCorrectData()
    {
        // Arrange
  var userId = Guid.NewGuid();
        var postAuthorId = Guid.NewGuid();
     var postId = Guid.NewGuid();

 var post = new Post
     {
        Id = postId,
       UserId = postAuthorId,
     Content = "Test post content that is longer to test substring"
        };

        var user = new User
 {
            Id = userId,
         FirstName = "John",
        LastName = "Doe"
   };

        _postRepositoryMock.Setup(r => r.GetByIdAsync(postId)).ReturnsAsync(post);
    _userRepositoryMock.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync(user);
        _likeRepositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Like>());
        _likeRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Like>()))
     .ReturnsAsync(new Like { Id = Guid.NewGuid(), PostId = postId, UserId = userId });

    var command = new LikePostCommand { PostId = postId, UserId = userId };

        // Act
      await _handler.Handle(command, CancellationToken.None);

      // Assert
_notificationServiceMock.Verify(
      s => s.SendNotificationToUserAsync(
It.Is<string>(u => u == postAuthorId.ToString()),
       It.Is<NotificationMessage>(n =>
       n.Type == "Like" &&
        n.Title.Contains("John") &&
        n.RelatedEntityId == postId)),
          Times.Once);
    }

    [Fact]
    public async Task LikePost_ShouldContinueIfNotificationBroadcastFails()
    {
   // Arrange
        var userId = Guid.NewGuid();
   var postAuthorId = Guid.NewGuid();
  var postId = Guid.NewGuid();

        var post = new Post
        {
            Id = postId,
  UserId = postAuthorId,
   Content = "Test post content"
        };

        var user = new User
        {
 Id = userId,
          FirstName = "John",
            LastName = "Doe"
        };

        _postRepositoryMock.Setup(r => r.GetByIdAsync(postId)).ReturnsAsync(post);
        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync(user);
        _likeRepositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Like>());
        _likeRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Like>()))
         .ReturnsAsync(new Like { Id = Guid.NewGuid(), PostId = postId, UserId = userId });

        // Notification service throws exception
        _notificationServiceMock.Setup(s => s.SendNotificationToUserAsync(It.IsAny<string>(), It.IsAny<NotificationMessage>()))
         .ThrowsAsync(new InvalidOperationException("Notification broadcast failed"));

    var command = new LikePostCommand { PostId = postId, UserId = userId };

        // Act & Assert - should not throw
        var result = await _handler.Handle(command, CancellationToken.None);
        Assert.NotEqual(Guid.Empty, result);
    }

    [Fact]
    public async Task LikePost_ShouldThrowIfPostDoesNotExist()
    {
        // Arrange
        var userId = Guid.NewGuid();
     var postId = Guid.NewGuid();

        _postRepositoryMock.Setup(r => r.GetByIdAsync(postId)).ReturnsAsync((Post?)null);

        var command = new LikePostCommand { PostId = postId, UserId = userId };

// Act & Assert
  await Assert.ThrowsAsync<KeyNotFoundException>(() => _handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task LikePost_ShouldThrowIfUserDoesNotExist()
    {
      // Arrange
        var userId = Guid.NewGuid();
        var postId = Guid.NewGuid();

        var post = new Post { Id = postId, UserId = Guid.NewGuid() };

      _postRepositoryMock.Setup(r => r.GetByIdAsync(postId)).ReturnsAsync(post);
        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync((User?)null);

        var command = new LikePostCommand { PostId = postId, UserId = userId };

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => _handler.Handle(command, CancellationToken.None));
    }
}
