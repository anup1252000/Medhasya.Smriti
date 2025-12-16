using Xunit;
using Moq;
using Medhasya.Smriti.Application.Services;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Medhasya.Smriti.Api.UnitTest.SignalR;

/// <summary>
/// Unit tests for engagement counter functionality
/// </summary>
public class EngagementCounterTests
{
    private readonly Mock<IPostRepository> _postRepositoryMock;
    private readonly Mock<IRepository<Like>> _likeRepositoryMock;
    private readonly Mock<ICommentRepository> _commentRepositoryMock;
    private readonly Mock<IEngagementBroadcastService> _engagementServiceMock;
    private readonly Mock<ILogger<EngagementTrackingService>> _loggerMock;
    private readonly EngagementTrackingService _service;

    public EngagementCounterTests()
 {
        _postRepositoryMock = new Mock<IPostRepository>();
        _likeRepositoryMock = new Mock<IRepository<Like>>();
        _commentRepositoryMock = new Mock<ICommentRepository>();
        _engagementServiceMock = new Mock<IEngagementBroadcastService>();
     _loggerMock = new Mock<ILogger<EngagementTrackingService>>();

        _service = new EngagementTrackingService(
          _postRepositoryMock.Object,
            _likeRepositoryMock.Object,
      _commentRepositoryMock.Object,
   _engagementServiceMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task GetPostLikeCount_ShouldReturnCorrectCount()
    {
        // Arrange
        var postId = Guid.NewGuid();
        var likes = new List<Like>
        {
       new() { Id = Guid.NewGuid(), PostId = postId, UserId = Guid.NewGuid() },
new() { Id = Guid.NewGuid(), PostId = postId, UserId = Guid.NewGuid() },
            new() { Id = Guid.NewGuid(), PostId = postId, UserId = Guid.NewGuid() }
        };

        var post = new Post
 {
            Id = postId,
            UserId = Guid.NewGuid(),
     Content = "Test",
      Likes = likes
        };

        _postRepositoryMock.Setup(r => r.GetByIdAsync(postId)).ReturnsAsync(post);

        // Act
        var result = await _service.GetPostLikeCountAsync(postId);

        // Assert
        Assert.Equal(3, result);
    }

    [Fact]
    public async Task GetPostCommentCount_ShouldReturnCorrectCount()
{
        // Arrange
 var postId = Guid.NewGuid();
        _commentRepositoryMock.Setup(r => r.GetCommentCountAsync(postId)).ReturnsAsync(5);

// Act
        var result = await _service.GetPostCommentCountAsync(postId);

        // Assert
        Assert.Equal(5, result);
    }

    [Fact]
    public async Task GetPostEngagement_ShouldReturnAllMetrics()
    {
        // Arrange
var postId = Guid.NewGuid();
 var likes = new List<Like>
        {
    new() { Id = Guid.NewGuid(), PostId = postId, UserId = Guid.NewGuid() },
     new() { Id = Guid.NewGuid(), PostId = postId, UserId = Guid.NewGuid() }
        };

    var post = new Post
        {
       Id = postId,
       UserId = Guid.NewGuid(),
         Content = "Test",
Likes = likes,
            ShareCount = 3
 };

        _postRepositoryMock.Setup(r => r.GetByIdAsync(postId)).ReturnsAsync(post);
   _commentRepositoryMock.Setup(r => r.GetCommentCountAsync(postId)).ReturnsAsync(4);

        // Act
 var (likes2, comments, shares) = await _service.GetPostEngagementAsync(postId);

    // Assert
        Assert.Equal(2, likes2);
        Assert.Equal(4, comments);
        Assert.Equal(3, shares);
    }

    [Fact]
    public async Task IncrementLikeCount_ShouldBroadcastUpdate()
    {
        // Arrange
        var postId = Guid.NewGuid();
   var likes = new List<Like> { new() { Id = Guid.NewGuid(), PostId = postId, UserId = Guid.NewGuid() } };

        var post = new Post
        {
          Id = postId,
       UserId = Guid.NewGuid(),
            Content = "Test",
            Likes = likes
      };

        _postRepositoryMock.Setup(r => r.GetByIdAsync(postId)).ReturnsAsync(post);

  // Act
        await _service.IncrementLikeCountAsync(postId);

        // Assert
        _engagementServiceMock.Verify(
   s => s.BroadcastLikeCountUpdateAsync(postId, It.IsAny<int>()),
        Times.Once);
 }

    [Fact]
    public async Task DecrementLikeCount_ShouldNotGoNegative()
 {
        // Arrange
        var postId = Guid.NewGuid();
   var post = new Post { Id = postId, UserId = Guid.NewGuid(), Content = "Test", Likes = new() };

        _postRepositoryMock.Setup(r => r.GetByIdAsync(postId)).ReturnsAsync(post);

        // Act
     await _service.DecrementLikeCountAsync(postId);

  // Assert
    _engagementServiceMock.Verify(
   s => s.BroadcastLikeCountUpdateAsync(postId, 0),
     Times.Once);
    }

    [Fact]
    public async Task IncrementCommentCount_ShouldBroadcastUpdate()
    {
 // Arrange
        var postId = Guid.NewGuid();
  var post = new Post { Id = postId, UserId = Guid.NewGuid(), Content = "Test" };

      _postRepositoryMock.Setup(r => r.GetByIdAsync(postId)).ReturnsAsync(post);
        _commentRepositoryMock.Setup(r => r.GetCommentCountAsync(postId)).ReturnsAsync(2);

   // Act
        await _service.IncrementCommentCountAsync(postId);

     // Assert
        _engagementServiceMock.Verify(
      s => s.BroadcastCommentCountUpdateAsync(postId, 3),
Times.Once);
    }

    [Fact]
    public async Task DecrementCommentCount_ShouldNotGoNegative()
    {
        // Arrange
    var postId = Guid.NewGuid();
        var post = new Post { Id = postId, UserId = Guid.NewGuid(), Content = "Test" };

        _postRepositoryMock.Setup(r => r.GetByIdAsync(postId)).ReturnsAsync(post);
        _commentRepositoryMock.Setup(r => r.GetCommentCountAsync(postId)).ReturnsAsync(0);

      // Act
        await _service.DecrementCommentCountAsync(postId);

  // Assert
        _engagementServiceMock.Verify(
        s => s.BroadcastCommentCountUpdateAsync(postId, 0),
  Times.Once);
    }

 [Fact]
  public async Task IncrementShareCount_ShouldBroadcastMetrics()
    {
     // Arrange
 var postId = Guid.NewGuid();
        var likes = new List<Like> { new() { Id = Guid.NewGuid(), PostId = postId, UserId = Guid.NewGuid() } };

        var post = new Post
  {
     Id = postId,
            UserId = Guid.NewGuid(),
     Content = "Test",
            Likes = likes,
            ShareCount = 1
        };

   _postRepositoryMock.Setup(r => r.GetByIdAsync(postId)).ReturnsAsync(post);
  _commentRepositoryMock.Setup(r => r.GetCommentCountAsync(postId)).ReturnsAsync(2);

        // Act
        await _service.IncrementShareCountAsync(postId);

        // Assert
        _engagementServiceMock.Verify(
    s => s.BroadcastEngagementMetricsAsync(postId, 1, 2, 2),
            Times.Once);
    }

    [Fact]
    public async Task GetLikeCount_WithNullPost_ShouldReturnZero()
    {
 // Arrange
        var postId = Guid.NewGuid();
        _postRepositoryMock.Setup(r => r.GetByIdAsync(postId)).ReturnsAsync((Post?)null);

  // Act
        var result = await _service.GetPostLikeCountAsync(postId);

        // Assert
    Assert.Equal(0, result);
    }

    [Fact]
    public async Task GetCommentCount_WithError_ShouldReturnZero()
    {
        // Arrange
        var postId = Guid.NewGuid();
        _commentRepositoryMock.Setup(r => r.GetCommentCountAsync(postId))
     .ThrowsAsync(new InvalidOperationException("Database error"));

        // Act
      var result = await _service.GetPostCommentCountAsync(postId);

        // Assert
     Assert.Equal(0, result);
    }
}
