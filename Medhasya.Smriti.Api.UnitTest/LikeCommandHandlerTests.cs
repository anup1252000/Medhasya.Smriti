using Medhasya.Smriti.Application.Posts.Commands;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Domain.Entities;
using Medhasya.Smriti.Application.Services;
using Moq;
using Xunit;
using Microsoft.Extensions.Logging;

namespace Medhasya.Smriti.Api.UnitTest;

/// <summary>
/// Unit tests for the LikePostCommandHandler.
/// Tests the business logic for liking posts.
/// </summary>
public class LikePostCommandHandlerTests
{
  private readonly Mock<IPostRepository> _mockPostRepository;
    private readonly Mock<IRepository<Like>> _mockLikeRepository;
    private readonly Mock<IUserRepository> _mockUserRepository;
    private readonly Mock<INotificationBroadcastService> _mockNotificationService;
    private readonly Mock<ILogger<LikePostCommandHandler>> _mockLogger;
    private readonly LikePostCommandHandler _handler;

    /// <summary>
    /// Initializes a new instance of the LikePostCommandHandlerTests class.
    /// </summary>
    public LikePostCommandHandlerTests()
    {
        _mockPostRepository = new Mock<IPostRepository>();
  _mockLikeRepository = new Mock<IRepository<Like>>();
     _mockUserRepository = new Mock<IUserRepository>();
        _mockNotificationService = new Mock<INotificationBroadcastService>();
     _mockLogger = new Mock<ILogger<LikePostCommandHandler>>();
        _handler = new LikePostCommandHandler(
            _mockPostRepository.Object,
        _mockLikeRepository.Object,
       _mockUserRepository.Object,
            _mockNotificationService.Object,
  _mockLogger.Object);
    }

    /// <summary>
    /// Test: LikePostCommand creates a like successfully when post exists and user hasn't liked it yet.
    /// Expected: Returns a valid like ID.
  /// </summary>
    [Fact]
    public async Task Handle_ValidCommand_CreatesLikeAndReturnsId()
    {
        // Arrange
        var postId = Guid.NewGuid();
    var userId = Guid.NewGuid();
    var post = new Post
        {
       Id = postId,
          UserId = Guid.NewGuid(),
 Content = "Test content",
          Likes = new List<Like>()
        };

      var user = new User
     {
            Id = userId,
            FirstName = "John",
      LastName = "Doe"
        };

        var command = new LikePostCommand { PostId = postId, UserId = userId };
 var expectedLikeId = Guid.NewGuid();

        _mockPostRepository
      .Setup(repo => repo.GetByIdAsync(postId))
 .ReturnsAsync(post);

        _mockUserRepository
            .Setup(repo => repo.GetByIdAsync(userId))
  .ReturnsAsync(user);

   _mockLikeRepository
            .Setup(repo => repo.GetAllAsync())
       .ReturnsAsync(new List<Like>());

        _mockLikeRepository
        .Setup(repo => repo.AddAsync(It.IsAny<Like>()))
            .ReturnsAsync((Like like) =>
       {
           like.Id = expectedLikeId;
       return like;
 });

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.Equal(expectedLikeId, result);
    _mockPostRepository.Verify(repo => repo.GetByIdAsync(postId), Times.Once);
  _mockLikeRepository.Verify(repo => repo.AddAsync(It.IsAny<Like>()), Times.Once);
    }

    /// <summary>
    /// Test: LikePostCommand throws KeyNotFoundException when post doesn't exist.
    /// Expected: Throws KeyNotFoundException.
  /// </summary>
    [Fact]
    public async Task Handle_PostNotFound_ThrowsKeyNotFoundException()
 {
        // Arrange
    var postId = Guid.NewGuid();
        var userId = Guid.NewGuid();
 var command = new LikePostCommand { PostId = postId, UserId = userId };

        _mockPostRepository
      .Setup(repo => repo.GetByIdAsync(postId))
            .ReturnsAsync((Post?)null);

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => _handler.Handle(command, CancellationToken.None));
    }

    /// <summary>
    /// Test: LikePostCommand throws InvalidOperationException when user already liked the post.
    /// Expected: Throws InvalidOperationException.
    /// </summary>
    [Fact]
    public async Task Handle_UserAlreadyLiked_ThrowsInvalidOperationException()
    {
        // Arrange
        var postId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var post = new Post
      {
            Id = postId,
 UserId = Guid.NewGuid(),
 Content = "Test content",
     Likes = new List<Like>()
        };

 var user = new User
        {
        Id = userId,
            FirstName = "John",
LastName = "Doe"
        };

        var existingLike = new Like
        {
 Id = Guid.NewGuid(),
     PostId = postId,
            UserId = userId,
      CreatedAt = DateTime.UtcNow
     };

        var command = new LikePostCommand { PostId = postId, UserId = userId };

        _mockPostRepository
            .Setup(repo => repo.GetByIdAsync(postId))
            .ReturnsAsync(post);

        _mockUserRepository
          .Setup(repo => repo.GetByIdAsync(userId))
     .ReturnsAsync(user);

        _mockLikeRepository
      .Setup(repo => repo.GetAllAsync())
            .ReturnsAsync(new List<Like> { existingLike });

     // Act & Assert
     await Assert.ThrowsAsync<InvalidOperationException>(() => _handler.Handle(command, CancellationToken.None));
    }
}

/// <summary>
/// Unit tests for the UnlikePostCommandHandler.
/// Tests the business logic for unliking posts.
/// </summary>
public class UnlikePostCommandHandlerTests
{
    private readonly Mock<IPostRepository> _mockPostRepository;
    private readonly Mock<IRepository<Like>> _mockLikeRepository;
    private readonly UnlikePostCommandHandler _handler;

    /// <summary>
    /// Initializes a new instance of the UnlikePostCommandHandlerTests class.
    /// </summary>
    public UnlikePostCommandHandlerTests()
    {
_mockPostRepository = new Mock<IPostRepository>();
    _mockLikeRepository = new Mock<IRepository<Like>>();
      _handler = new UnlikePostCommandHandler(_mockPostRepository.Object, _mockLikeRepository.Object);
    }

    /// <summary>
    /// Test: UnlikePostCommand removes a like successfully when it exists.
    /// Expected: Completes without error.
    /// </summary>
    [Fact]
    public async Task Handle_ValidCommand_DeletesLike()
    {
        // Arrange
        var postId = Guid.NewGuid();
   var userId = Guid.NewGuid();
        var post = new Post
        {
     Id = postId,
            UserId = Guid.NewGuid(),
            Content = "Test content"
        };

        var like = new Like
   {
       Id = Guid.NewGuid(),
       PostId = postId,
            UserId = userId,
            CreatedAt = DateTime.UtcNow
    };

        var command = new UnlikePostCommand { PostId = postId, UserId = userId };

        _mockPostRepository
.Setup(repo => repo.GetByIdAsync(postId))
    .ReturnsAsync(post);

  _mockLikeRepository
        .Setup(repo => repo.GetAllAsync())
       .ReturnsAsync(new List<Like> { like });

      // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        _mockPostRepository.Verify(repo => repo.GetByIdAsync(postId), Times.Once);
        _mockLikeRepository.Verify(repo => repo.DeleteAsync(like), Times.Once);
    }

    /// <summary>
    /// Test: UnlikePostCommand throws KeyNotFoundException when post doesn't exist.
    /// Expected: Throws KeyNotFoundException.
    /// </summary>
    [Fact]
    public async Task Handle_PostNotFound_ThrowsKeyNotFoundException()
    {
        // Arrange
        var postId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var command = new UnlikePostCommand { PostId = postId, UserId = userId };

        _mockPostRepository
      .Setup(repo => repo.GetByIdAsync(postId))
    .ReturnsAsync((Post?)null);

   // Act & Assert
   await Assert.ThrowsAsync<KeyNotFoundException>(() => _handler.Handle(command, CancellationToken.None));
    }

    /// <summary>
    /// Test: UnlikePostCommand throws KeyNotFoundException when user hasn't liked the post.
    /// Expected: Throws KeyNotFoundException.
    /// </summary>
    [Fact]
    public async Task Handle_UserHasNotLiked_ThrowsKeyNotFoundException()
    {
        // Arrange
        var postId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var post = new Post
        {
            Id = postId,
     UserId = Guid.NewGuid(),
            Content = "Test content"
        };

        var command = new UnlikePostCommand { PostId = postId, UserId = userId };

        _mockPostRepository
          .Setup(repo => repo.GetByIdAsync(postId))
   .ReturnsAsync(post);

        _mockLikeRepository
            .Setup(repo => repo.GetAllAsync())
            .ReturnsAsync(new List<Like>());

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => _handler.Handle(command, CancellationToken.None));
    }
}
