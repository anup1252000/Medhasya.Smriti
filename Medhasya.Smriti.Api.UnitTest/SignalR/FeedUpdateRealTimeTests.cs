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
/// Unit tests for real-time feed update broadcasting
/// </summary>
public class FeedUpdateRealTimeTests
{
    private readonly Mock<ICommentRepository> _commentRepositoryMock;
    private readonly Mock<IPostRepository> _postRepositoryMock;
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<INotificationBroadcastService> _notificationServiceMock;
    private readonly Mock<IFeedBroadcastService> _feedServiceMock;
    private readonly Mock<ILogger<CreateCommentCommandHandler>> _loggerMock;
    private readonly CreateCommentCommandHandler _handler;

    public FeedUpdateRealTimeTests()
    {
        _commentRepositoryMock = new Mock<ICommentRepository>();
        _postRepositoryMock = new Mock<IPostRepository>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _notificationServiceMock = new Mock<INotificationBroadcastService>();
        _feedServiceMock = new Mock<IFeedBroadcastService>();
        _loggerMock = new Mock<ILogger<CreateCommentCommandHandler>>();

      _handler = new CreateCommentCommandHandler(
      _commentRepositoryMock.Object,
            _postRepositoryMock.Object,
      _userRepositoryMock.Object,
            _notificationServiceMock.Object,
      _feedServiceMock.Object,
     _loggerMock.Object);
    }

    [Fact]
    public async Task CreateComment_ShouldBroadcastFeedUpdate()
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
   FirstName = "John",
   LastName = "Doe"
        };

        var comment = new Comment
        {
            Id = Guid.NewGuid(),
        PostId = postId,
      UserId = userId,
            Content = "Test comment"
        };

        _postRepositoryMock.Setup(r => r.GetByIdAsync(postId)).ReturnsAsync(post);
        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync(user);
        _commentRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Comment>())).ReturnsAsync(comment);
        _commentRepositoryMock.Setup(r => r.GetCommentsByPostIdAsync(postId))
   .ReturnsAsync(new List<Comment> { comment }.AsReadOnly());

      var command = new CreateCommentCommand { PostId = postId, UserId = userId, Content = "Test comment" };

        // Act
    await _handler.Handle(command, CancellationToken.None);

        // Assert
        _feedServiceMock.Verify(
       s => s.BroadcastPostUpdateAsync(It.IsAny<FeedUpdate>()),
  Times.Once);
    }

    [Fact]
    public async Task CreateComment_ShouldBroadcastNotificationToPostAuthor()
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
            FirstName = "John",
            LastName = "Doe"
        };

        var comment = new Comment
        {
   Id = Guid.NewGuid(),
PostId = postId,
            UserId = userId,
    Content = "Test comment"
        };

        _postRepositoryMock.Setup(r => r.GetByIdAsync(postId)).ReturnsAsync(post);
  _userRepositoryMock.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync(user);
 _commentRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Comment>())).ReturnsAsync(comment);
   _commentRepositoryMock.Setup(r => r.GetCommentsByPostIdAsync(postId))
    .ReturnsAsync(new List<Comment> { comment }.AsReadOnly());

        var command = new CreateCommentCommand { PostId = postId, UserId = userId, Content = "Test comment" };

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
    public async Task CreateComment_ShouldNotNotifyAuthorIfSelfComment()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var postId = Guid.NewGuid();

        var post = new Post
        {
            Id = postId,
            UserId = userId,
  Content = "Test post"
    };

        var user = new User
        {
            Id = userId,
          FirstName = "John",
            LastName = "Doe"
        };

        var comment = new Comment
      {
        Id = Guid.NewGuid(),
            PostId = postId,
            UserId = userId,
        Content = "Test comment"
  };

        _postRepositoryMock.Setup(r => r.GetByIdAsync(postId)).ReturnsAsync(post);
     _userRepositoryMock.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync(user);
     _commentRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Comment>())).ReturnsAsync(comment);
        _commentRepositoryMock.Setup(r => r.GetCommentsByPostIdAsync(postId))
        .ReturnsAsync(new List<Comment> { comment }.AsReadOnly());

    var command = new CreateCommentCommand { PostId = postId, UserId = userId, Content = "Test comment" };

        // Act
        await _handler.Handle(command, CancellationToken.None);

      // Assert - Only feed update, no notification
        _notificationServiceMock.Verify(
            s => s.SendNotificationToUserAsync(It.IsAny<string>(), It.IsAny<NotificationMessage>()),
 Times.Never);

        _feedServiceMock.Verify(
            s => s.BroadcastPostUpdateAsync(It.IsAny<FeedUpdate>()),
   Times.Once);
    }

    [Fact]
    public async Task CreateComment_FeedUpdateShouldContainCorrectData()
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
            FirstName = "John",
            LastName = "Doe"
        };

        var comment = new Comment
        {
            Id = Guid.NewGuid(),
    PostId = postId,
      UserId = userId,
         Content = "Test comment"
        };

        _postRepositoryMock.Setup(r => r.GetByIdAsync(postId)).ReturnsAsync(post);
        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync(user);
      _commentRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Comment>())).ReturnsAsync(comment);
      _commentRepositoryMock.Setup(r => r.GetCommentsByPostIdAsync(postId))
            .ReturnsAsync(new List<Comment> { comment }.AsReadOnly());

     var command = new CreateCommentCommand { PostId = postId, UserId = userId, Content = "Test comment" };

        // Act
      await _handler.Handle(command, CancellationToken.None);

        // Assert
        _feedServiceMock.Verify(
     s => s.BroadcastPostUpdateAsync(
                It.Is<FeedUpdate>(f =>
         f.PostId == postId &&
          f.UserId == userId &&
          f.UpdateType == "Comment" &&
        f.AuthorName == "John Doe")),
   Times.Once);
  }

    [Fact]
    public async Task CreateComment_ShouldContinueIfBroadcastFails()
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
            FirstName = "John",
            LastName = "Doe"
        };

        var comment = new Comment
  {
Id = Guid.NewGuid(),
    PostId = postId,
 UserId = userId,
            Content = "Test comment"
   };

    _postRepositoryMock.Setup(r => r.GetByIdAsync(postId)).ReturnsAsync(post);
        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync(user);
        _commentRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Comment>())).ReturnsAsync(comment);
        _commentRepositoryMock.Setup(r => r.GetCommentsByPostIdAsync(postId))
            .ReturnsAsync(new List<Comment> { comment }.AsReadOnly());

        // Feed service throws exception
     _feedServiceMock.Setup(s => s.BroadcastPostUpdateAsync(It.IsAny<FeedUpdate>()))
            .ThrowsAsync(new InvalidOperationException("Broadcast failed"));

   var command = new CreateCommentCommand { PostId = postId, UserId = userId, Content = "Test comment" };

        // Act & Assert - should not throw
        var result = await _handler.Handle(command, CancellationToken.None);
        Assert.NotEqual(Guid.Empty, result);
    }

    [Fact]
    public async Task CreateComment_ShouldValidateContentNotEmpty()
    {
   // Arrange
        var postId = Guid.NewGuid();
        var userId = Guid.NewGuid();

        var command = new CreateCommentCommand { PostId = postId, UserId = userId, Content = "" };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _handler.Handle(command, CancellationToken.None));
    }

    [Fact]
  public async Task CreateComment_ShouldValidateContentMaxLength()
  {
    // Arrange
        var postId = Guid.NewGuid();
        var userId = Guid.NewGuid();

   var longContent = new string('a', 1001);
        var command = new CreateCommentCommand { PostId = postId, UserId = userId, Content = longContent };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _handler.Handle(command, CancellationToken.None));
    }
}
