using Moq;
using Xunit;
using Medhasya.Smriti.Application.Follows.Models;
using Medhasya.Smriti.Application.Follows.Queries;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Domain.Entities;

namespace Medhasya.Smriti.Api.UnitTest;

public class FollowQueryHandlerTests
{
    private readonly Mock<IFollowRepository> _followRepositoryMock;
   private readonly GetUserFollowersQueryHandler _getFollowersHandler;
    private readonly GetUserFollowingQueryHandler _getFollowingHandler;
   private readonly IsFollowingQueryHandler _isFollowingHandler;
    private readonly GetFollowerCountQueryHandler _getFollowerCountHandler;
  private readonly GetFollowingCountQueryHandler _getFollowingCountHandler;

    public FollowQueryHandlerTests()
    {
  _followRepositoryMock = new Mock<IFollowRepository>();
        _getFollowersHandler = new GetUserFollowersQueryHandler(_followRepositoryMock.Object);
        _getFollowingHandler = new GetUserFollowingQueryHandler(_followRepositoryMock.Object);
    _isFollowingHandler = new IsFollowingQueryHandler(_followRepositoryMock.Object);
        _getFollowerCountHandler = new GetFollowerCountQueryHandler(_followRepositoryMock.Object);
    _getFollowingCountHandler = new GetFollowingCountQueryHandler(_followRepositoryMock.Object);
    }

    [Fact]
  public async Task GetFollowers_WithValidUserId_ReturnsFollowers()
    {
 // Arrange
     var userId = Guid.NewGuid();
        var followers = new List<Follow>
       {
  new()
         {
 Id = Guid.NewGuid(),
   FollowerId = Guid.NewGuid(),
         FollowingId = userId,
         Follower = new User { Id = Guid.NewGuid(), FirstName = "John", LastName = "Doe", Email = "john@test.com" },
              CreatedAt = DateTime.UtcNow,
   IsActive = true
    },
            new()
 {
         Id = Guid.NewGuid(),
          FollowerId = Guid.NewGuid(),
       FollowingId = userId,
  Follower = new User { Id = Guid.NewGuid(), FirstName = "Jane", LastName = "Smith", Email = "jane@test.com" },
            CreatedAt = DateTime.UtcNow,
  IsActive = true
      }
   };

        var query = new GetUserFollowersQuery { UserId = userId, Page = 1, PageSize = 20 };

    _followRepositoryMock.Setup(r => r.GetUserFollowersAsync(userId, 1, 20))
            .ReturnsAsync(followers);

        // Act
    var result = await _getFollowersHandler.Handle(query, CancellationToken.None);

       // Assert
       Assert.Equal(2, result.Count);
      Assert.All(result, f => Assert.NotNull(f.FollowerName));
    }

 [Fact]
 public async Task GetFollowing_WithValidUserId_ReturnsFollowing()
    {
 // Arrange
        var userId = Guid.NewGuid();
       var following = new List<Follow>
        {
      new()
          {
     Id = Guid.NewGuid(),
             FollowerId = userId,
    FollowingId = Guid.NewGuid(),
 Following = new User { Id = Guid.NewGuid(), FirstName = "Tech", LastName = "Company", Email = "tech@test.com" },
           CreatedAt = DateTime.UtcNow,
    IsActive = true
          }
        };

        var query = new GetUserFollowingQuery { UserId = userId, Page = 1, PageSize = 20 };

  _followRepositoryMock.Setup(r => r.GetUserFollowingAsync(userId, 1, 20))
            .ReturnsAsync(following);

      // Act
     var result = await _getFollowingHandler.Handle(query, CancellationToken.None);

     // Assert
       Assert.Single(result);
    Assert.NotNull(result.First().FollowingName);
 }

  [Fact]
    public async Task IsFollowing_WithActiveFollow_ReturnsTrue()
   {
     // Arrange
      var followerId = Guid.NewGuid();
      var followingId = Guid.NewGuid();

        var follow = new Follow
        {
    Id = Guid.NewGuid(),
       FollowerId = followerId,
       FollowingId = followingId,
     IsActive = true,
      CreatedAt = DateTime.UtcNow
      };

 var query = new IsFollowingQuery { FollowerId = followerId, FollowingId = followingId };

    _followRepositoryMock.Setup(r => r.GetFollowAsync(followerId, followingId))
  .ReturnsAsync(follow);

        // Act
   var result = await _isFollowingHandler.Handle(query, CancellationToken.None);

     // Assert
   Assert.True(result);
   }

 [Fact]
  public async Task IsFollowing_WithoutFollow_ReturnsFalse()
    {
  // Arrange
     var followerId = Guid.NewGuid();
        var followingId = Guid.NewGuid();

       var query = new IsFollowingQuery { FollowerId = followerId, FollowingId = followingId };

 _followRepositoryMock.Setup(r => r.GetFollowAsync(followerId, followingId))
     .ReturnsAsync((Follow)null!);

    // Act
    var result = await _isFollowingHandler.Handle(query, CancellationToken.None);

  // Assert
 Assert.False(result);
   }

  [Fact]
   public async Task GetFollowerCount_WithValidUserId_ReturnsCount()
   {
     // Arrange
       var userId = Guid.NewGuid();
  var count = 150;

  var query = new GetFollowerCountQuery { UserId = userId };

  _followRepositoryMock.Setup(r => r.GetFollowerCountAsync(userId))
       .ReturnsAsync(count);

       // Act
     var result = await _getFollowerCountHandler.Handle(query, CancellationToken.None);

// Assert
 Assert.Equal(count, result);
  }

   [Fact]
 public async Task GetFollowingCount_WithValidUserId_ReturnsCount()
    {
    // Arrange
 var userId = Guid.NewGuid();
      var count = 75;

 var query = new GetFollowingCountQuery { UserId = userId };

  _followRepositoryMock.Setup(r => r.GetFollowingCountAsync(userId))
    .ReturnsAsync(count);

      // Act
      var result = await _getFollowingCountHandler.Handle(query, CancellationToken.None);

     // Assert
     Assert.Equal(count, result);
   }

  [Fact]
  public async Task GetFollowers_WithPagination_AppliesPaginationParameters()
 {
     // Arrange
       var userId = Guid.NewGuid();
     var page = 2;
      var pageSize = 25;

   var query = new GetUserFollowersQuery { UserId = userId, Page = page, PageSize = pageSize };

     _followRepositoryMock.Setup(r => r.GetUserFollowersAsync(userId, page, pageSize))
      .ReturnsAsync(new List<Follow>());

       // Act
      await _getFollowersHandler.Handle(query, CancellationToken.None);

  // Assert
   _followRepositoryMock.Verify(r => r.GetUserFollowersAsync(userId, page, pageSize), Times.Once);
    }
}
