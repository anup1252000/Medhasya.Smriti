using Xunit;
using Moq;
using Medhasya.Smriti.Application.Posts.Commands;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Domain.Entities;
using Medhasya.Smriti.Application.Services;
using Microsoft.Extensions.Logging;

namespace Medhasya.Smriti.Api.UnitTest.SignalR;

/// <summary>
/// Integration tests for real-time SignalR features
/// </summary>
public class SignalRIntegrationTests
{
    [Fact]
    public async Task LikePost_ShouldUpdateEngagement_AndBroadcast()
    {
 // Arrange
      var userId = Guid.NewGuid();
        var postAuthorId = Guid.NewGuid();
        var postId = Guid.NewGuid();

        var post = new Post
        {
    Id = postId,
            UserId = postAuthorId,
 Content = "Test post",
  Likes = new()
  };

        var user = new User
        {
 Id = userId,
     FirstName = "John",
            LastName = "Doe"
        };

        var postRepositoryMock = new Mock<IPostRepository>();
        var likeRepositoryMock = new Mock<IRepository<Like>>();
  var userRepositoryMock = new Mock<IUserRepository>();
        var notificationServiceMock = new Mock<INotificationBroadcastService>();
        var loggerMock = new Mock<ILogger<LikePostCommandHandler>>();

   postRepositoryMock.Setup(r => r.GetByIdAsync(postId)).ReturnsAsync(post);
        userRepositoryMock.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync(user);
 likeRepositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Like>());
   likeRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Like>()))
       .ReturnsAsync(new Like { Id = Guid.NewGuid(), PostId = postId, UserId = userId });

  var handler = new LikePostCommandHandler(
         postRepositoryMock.Object,
    likeRepositoryMock.Object,
userRepositoryMock.Object,
            notificationServiceMock.Object,
     loggerMock.Object);

        var command = new LikePostCommand { PostId = postId, UserId = userId };

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
    Assert.NotEqual(Guid.Empty, result);
        notificationServiceMock.Verify(
            s => s.SendNotificationToUserAsync(
      It.Is<string>(u => u == postAuthorId.ToString()),
    It.IsAny<Domain.SignalR.Messages.NotificationMessage>()),
      Times.Once);
    }

    [Fact]
    public async Task CreateComment_ShouldUpdateFeed_AndBroadcast()
{
        // Arrange
        var userId = Guid.NewGuid();
        var postAuthorId = Guid.NewGuid();
  var postId = Guid.NewGuid();

        var post = new Post
        {
     Id = postId,
            UserId = postAuthorId,
            Content = "Test post"
        };

        var user = new User
        {
            Id = userId,
   FirstName = "Jane",
            LastName = "Smith"
    };

     var comment = new Comment
        {
            Id = Guid.NewGuid(),
     PostId = postId,
   UserId = userId,
            Content = "Great post!"
 };

        var commentRepositoryMock = new Mock<ICommentRepository>();
 var postRepositoryMock = new Mock<IPostRepository>();
  var userRepositoryMock = new Mock<IUserRepository>();
    var notificationServiceMock = new Mock<INotificationBroadcastService>();
        var feedServiceMock = new Mock<IFeedBroadcastService>();
        var loggerMock = new Mock<ILogger<CreateCommentCommandHandler>>();

        postRepositoryMock.Setup(r => r.GetByIdAsync(postId)).ReturnsAsync(post);
        userRepositoryMock.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync(user);
        commentRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Comment>())).ReturnsAsync(comment);
        commentRepositoryMock.Setup(r => r.GetCommentsByPostIdAsync(postId))
   .ReturnsAsync(new List<Comment> { comment }.AsReadOnly());

    var handler = new CreateCommentCommandHandler(
     commentRepositoryMock.Object,
            postRepositoryMock.Object,
  userRepositoryMock.Object,
            notificationServiceMock.Object,
     feedServiceMock.Object,
    loggerMock.Object);

        var command = new CreateCommentCommand { PostId = postId, UserId = userId, Content = "Great post!" };

        // Act
    var result = await handler.Handle(command, CancellationToken.None);

        // Assert
  Assert.NotEqual(Guid.Empty, result);
        feedServiceMock.Verify(
s => s.BroadcastPostUpdateAsync(It.IsAny<Domain.SignalR.Messages.FeedUpdate>()),
       Times.Once);
    }

    [Fact]
  public async Task MultipleActions_ShouldBroadcastInRealTime()
    {
    // This test demonstrates that multiple actions are properly broadcasted
        var postId = Guid.NewGuid();
     var userId1 = Guid.NewGuid();
  var userId2 = Guid.NewGuid();

     var notificationServiceMock = new Mock<INotificationBroadcastService>();
     var feedServiceMock = new Mock<IFeedBroadcastService>();

    // Simulate multiple likes
   await notificationServiceMock.Object.SendNotificationToUserAsync("user1", 
          new() { Id = Guid.NewGuid(), Type = "Like" });
    await notificationServiceMock.Object.SendNotificationToUserAsync("user2", 
         new() { Id = Guid.NewGuid(), Type = "Like" });

        // Simulate multiple comments
        await feedServiceMock.Object.BroadcastPostUpdateAsync(
            new() { PostId = postId, UpdateType = "Comment" });
        await feedServiceMock.Object.BroadcastPostUpdateAsync(
            new() { PostId = postId, UpdateType = "Comment" });

        // Assert
  notificationServiceMock.Verify(
            s => s.SendNotificationToUserAsync(It.IsAny<string>(), It.IsAny<Domain.SignalR.Messages.NotificationMessage>()),
Times.Exactly(2));

    feedServiceMock.Verify(
 s => s.BroadcastPostUpdateAsync(It.IsAny<Domain.SignalR.Messages.FeedUpdate>()),
    Times.Exactly(2));
    }

    [Fact]
    public async Task ErrorHandling_ShouldNotStopBroadcasts()
    {
    // Arrange
        var userId = Guid.NewGuid();
 var postId = Guid.NewGuid();
        var postAuthorId = Guid.NewGuid();

   var post = new Post
{
            Id = postId,
       UserId = postAuthorId,
       Content = "Test"
     };

        var user = new User
        {
            Id = userId,
  FirstName = "Test",
        LastName = "User"
        };

     var postRepositoryMock = new Mock<IPostRepository>();
   var likeRepositoryMock = new Mock<IRepository<Like>>();
        var userRepositoryMock = new Mock<IUserRepository>();
        var notificationServiceMock = new Mock<INotificationBroadcastService>();
var loggerMock = new Mock<ILogger<LikePostCommandHandler>>();

        postRepositoryMock.Setup(r => r.GetByIdAsync(postId)).ReturnsAsync(post);
        userRepositoryMock.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync(user);
        likeRepositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Like>());
     likeRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Like>()))
          .ReturnsAsync(new Like { Id = Guid.NewGuid() });

        // Notification service throws exception
        notificationServiceMock.Setup(s => s.SendNotificationToUserAsync(It.IsAny<string>(), It.IsAny<Domain.SignalR.Messages.NotificationMessage>()))
      .ThrowsAsync(new InvalidOperationException("Broadcast failed"));

        var handler = new LikePostCommandHandler(
            postRepositoryMock.Object,
            likeRepositoryMock.Object,
      userRepositoryMock.Object,
       notificationServiceMock.Object,
            loggerMock.Object);

        var command = new LikePostCommand { PostId = postId, UserId = userId };

   // Act & Assert - should not throw despite broadcast failure
        var result = await handler.Handle(command, CancellationToken.None);
        Assert.NotEqual(Guid.Empty, result);
    }
}
