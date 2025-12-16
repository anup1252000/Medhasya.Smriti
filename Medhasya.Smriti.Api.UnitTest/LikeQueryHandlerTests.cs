using Medhasya.Smriti.Application.Posts.Queries;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Domain.Entities;
using Moq;
using Xunit;

namespace Medhasya.Smriti.Api.UnitTest;

/// <summary>
/// Unit tests for the GetPostLikeCountQueryHandler.
/// Tests the query logic for retrieving like counts on posts.
/// </summary>
public class GetPostLikeCountQueryHandlerTests
{
 private readonly Mock<IPostRepository> _mockPostRepository;
    private readonly GetPostLikeCountQueryHandler _handler;

    /// <summary>
 /// Initializes a new instance of the GetPostLikeCountQueryHandlerTests class.
    /// </summary>
 public GetPostLikeCountQueryHandlerTests()
    {
      _mockPostRepository = new Mock<IPostRepository>();
        _handler = new GetPostLikeCountQueryHandler(_mockPostRepository.Object);
    }

   /// <summary>
    /// Test: GetPostLikeCountQuery returns correct like count.
 /// Expected: Returns the count of likes on the post.
    /// </summary>
    [Fact]
 public async Task Handle_PostExists_ReturnsCorrectLikeCount()
    {
  // Arrange
        var postId = Guid.NewGuid();
        var likes = new List<Like>
        {
        new Like { Id = Guid.NewGuid(), PostId = postId, UserId = Guid.NewGuid(), CreatedAt = DateTime.UtcNow },
    new Like { Id = Guid.NewGuid(), PostId = postId, UserId = Guid.NewGuid(), CreatedAt = DateTime.UtcNow },
  new Like { Id = Guid.NewGuid(), PostId = postId, UserId = Guid.NewGuid(), CreatedAt = DateTime.UtcNow }
        };

        var post = new Post
        {
     Id = postId,
   UserId = Guid.NewGuid(),
         Content = "Test content",
            Likes = likes
 };

      var query = new GetPostLikeCountQuery { PostId = postId };

     _mockPostRepository
          .Setup(repo => repo.GetByIdWithDetailsAsync(postId))
    .ReturnsAsync(post);

      // Act
        var result = await _handler.Handle(query, CancellationToken.None);

   // Assert
        Assert.Equal(3, result);
  _mockPostRepository.Verify(repo => repo.GetByIdWithDetailsAsync(postId), Times.Once);
    }

    /// <summary>
    /// Test: GetPostLikeCountQuery returns zero when post has no likes.
    /// Expected: Returns 0.
    /// </summary>
    [Fact]
    public async Task Handle_PostHasNoLikes_ReturnsZero()
    {
        // Arrange
        var postId = Guid.NewGuid();
   var post = new Post
    {
 Id = postId,
   UserId = Guid.NewGuid(),
            Content = "Test content",
   Likes = new List<Like>()
        };

        var query = new GetPostLikeCountQuery { PostId = postId };

  _mockPostRepository
.Setup(repo => repo.GetByIdWithDetailsAsync(postId))
        .ReturnsAsync(post);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

// Assert
        Assert.Equal(0, result);
  }

    /// <summary>
    /// Test: GetPostLikeCountQuery throws KeyNotFoundException when post doesn't exist.
    /// Expected: Throws KeyNotFoundException.
    /// </summary>
    [Fact]
    public async Task Handle_PostNotFound_ThrowsKeyNotFoundException()
    {
        // Arrange
    var postId = Guid.NewGuid();
        var query = new GetPostLikeCountQuery { PostId = postId };

        _mockPostRepository
   .Setup(repo => repo.GetByIdWithDetailsAsync(postId))
   .ReturnsAsync((Post)null);

        // Act & Assert
      await Assert.ThrowsAsync<KeyNotFoundException>(() => _handler.Handle(query, CancellationToken.None));
    }
}

/// <summary>
/// Unit tests for the IsPostLikedByUserQueryHandler.
/// Tests the query logic for checking if a user has liked a post.
/// </summary>
public class IsPostLikedByUserQueryHandlerTests
{
    private readonly Mock<IPostRepository> _mockPostRepository;
    private readonly IsPostLikedByUserQueryHandler _handler;

 /// <summary>
    /// Initializes a new instance of the IsPostLikedByUserQueryHandlerTests class.
    /// </summary>
public IsPostLikedByUserQueryHandlerTests()
    {
 _mockPostRepository = new Mock<IPostRepository>();
   _handler = new IsPostLikedByUserQueryHandler(_mockPostRepository.Object);
    }

/// <summary>
    /// Test: IsPostLikedByUserQuery returns true when user has liked the post.
 /// Expected: Returns true.
    /// </summary>
    [Fact]
    public async Task Handle_UserHasLiked_ReturnsTrue()
    {
    // Arrange
        var postId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var likes = new List<Like>
        {
 new Like { Id = Guid.NewGuid(), PostId = postId, UserId = userId, CreatedAt = DateTime.UtcNow }
        };

        var post = new Post
  {
            Id = postId,
   UserId = Guid.NewGuid(),
            Content = "Test content",
Likes = likes
     };

        var query = new IsPostLikedByUserQuery { PostId = postId, UserId = userId };

  _mockPostRepository
   .Setup(repo => repo.GetByIdWithDetailsAsync(postId))
.ReturnsAsync(post);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

 // Assert
Assert.True(result);
        _mockPostRepository.Verify(repo => repo.GetByIdWithDetailsAsync(postId), Times.Once);
    }

    /// <summary>
    /// Test: IsPostLikedByUserQuery returns false when user hasn't liked the post.
    /// Expected: Returns false.
    /// </summary>
    [Fact]
    public async Task Handle_UserHasNotLiked_ReturnsFalse()
    {
        // Arrange
        var postId = Guid.NewGuid();
   var userId = Guid.NewGuid();
      var otherUserId = Guid.NewGuid();

  var likes = new List<Like>
        {
        new Like { Id = Guid.NewGuid(), PostId = postId, UserId = otherUserId, CreatedAt = DateTime.UtcNow }
        };

        var post = new Post
   {
          Id = postId,
         UserId = Guid.NewGuid(),
            Content = "Test content",
 Likes = likes
 };

    var query = new IsPostLikedByUserQuery { PostId = postId, UserId = userId };

        _mockPostRepository
            .Setup(repo => repo.GetByIdWithDetailsAsync(postId))
            .ReturnsAsync(post);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.False(result);
    }

    /// <summary>
    /// Test: IsPostLikedByUserQuery returns false when post has no likes.
    /// Expected: Returns false.
    /// </summary>
    [Fact]
    public async Task Handle_PostHasNoLikes_ReturnsFalse()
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

        var query = new IsPostLikedByUserQuery { PostId = postId, UserId = userId };

        _mockPostRepository
  .Setup(repo => repo.GetByIdWithDetailsAsync(postId))
       .ReturnsAsync(post);

        // Act
 var result = await _handler.Handle(query, CancellationToken.None);

    // Assert
        Assert.False(result);
    }

    /// <summary>
    /// Test: IsPostLikedByUserQuery throws KeyNotFoundException when post doesn't exist.
    /// Expected: Throws KeyNotFoundException.
    /// </summary>
    [Fact]
   public async Task Handle_PostNotFound_ThrowsKeyNotFoundException()
    {
        // Arrange
    var postId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var query = new IsPostLikedByUserQuery { PostId = postId, UserId = userId };

        _mockPostRepository
       .Setup(repo => repo.GetByIdWithDetailsAsync(postId))
            .ReturnsAsync((Post)null);

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => _handler.Handle(query, CancellationToken.None));
    }
}
