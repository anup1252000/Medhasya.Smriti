using Moq;
using Xunit;
using Medhasya.Smriti.Application.Follows.Commands;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Domain.Entities;

namespace Medhasya.Smriti.Api.UnitTest;

public class FollowCommandHandlerTests
{
   private readonly Mock<IFollowRepository> _followRepositoryMock;
   private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly FollowUserCommandHandler _followHandler;
  private readonly UnfollowUserCommandHandler _unfollowHandler;

    public FollowCommandHandlerTests()
    {
   _followRepositoryMock = new Mock<IFollowRepository>();
        _userRepositoryMock = new Mock<IUserRepository>();
     _followHandler = new FollowUserCommandHandler(_followRepositoryMock.Object, _userRepositoryMock.Object);
      _unfollowHandler = new UnfollowUserCommandHandler(_followRepositoryMock.Object);
    }

    [Fact]
 public async Task FollowUser_WithValidUsers_CreatesFollowSuccessfully()
    {
      // Arrange
        var followerId = Guid.NewGuid();
        var followingId = Guid.NewGuid();

        var followerUser = new User { Id = followerId, Email = "follower@test.com", FirstName = "John", LastName = "Doe" };
      var followingUser = new User { Id = followingId, Email = "following@test.com", FirstName = "Jane", LastName = "Smith" };

    var command = new FollowUserCommand
 {
          FollowerId = followerId,
   FollowingId = followingId
  };

_userRepositoryMock.Setup(r => r.GetByIdAsync(followerId))
    .ReturnsAsync(followerUser);
        _userRepositoryMock.Setup(r => r.GetByIdAsync(followingId))
        .ReturnsAsync(followingUser);

      _followRepositoryMock.Setup(r => r.GetFollowAsync(followerId, followingId))
      .ReturnsAsync((Follow)null!);

      _followRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Follow>()))
          .ReturnsAsync((Follow f) => f);

        // Act
        var result = await _followHandler.Handle(command, CancellationToken.None);

    // Assert
     Assert.NotEqual(Guid.Empty, result);
_followRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Follow>()), Times.Once);
    }

 [Fact]
    public async Task FollowUser_WithSameUser_ThrowsInvalidOperationException()
   {
  // Arrange
    var userId = Guid.NewGuid();
      var user = new User { Id = userId, Email = "user@test.com", FirstName = "John", LastName = "Doe" };

        var command = new FollowUserCommand
    {
          FollowerId = userId,
      FollowingId = userId
     };

        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
            .ReturnsAsync(user);

       // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
   _followHandler.Handle(command, CancellationToken.None));
    }

 [Fact]
    public async Task FollowUser_WithNonExistentFollower_ThrowsKeyNotFoundException()
    {
   // Arrange
      var followerId = Guid.NewGuid();
     var followingId = Guid.NewGuid();

        var command = new FollowUserCommand
        {
   FollowerId = followerId,
            FollowingId = followingId
  };

      _userRepositoryMock.Setup(r => r.GetByIdAsync(followerId))
            .ReturnsAsync((User)null!);

    // Act & Assert
     await Assert.ThrowsAsync<KeyNotFoundException>(() =>
        _followHandler.Handle(command, CancellationToken.None));
  }

 [Fact]
    public async Task FollowUser_AlreadyFollowing_ThrowsInvalidOperationException()
    {
   // Arrange
   var followerId = Guid.NewGuid();
  var followingId = Guid.NewGuid();

        var followerUser = new User { Id = followerId, Email = "follower@test.com", FirstName = "John", LastName = "Doe" };
    var followingUser = new User { Id = followingId, Email = "following@test.com", FirstName = "Jane", LastName = "Smith" };

        var existingFollow = new Follow
        {
  Id = Guid.NewGuid(),
       FollowerId = followerId,
   FollowingId = followingId,
         IsActive = true,
         CreatedAt = DateTime.UtcNow
        };

 var command = new FollowUserCommand
     {
     FollowerId = followerId,
        FollowingId = followingId
   };

    _userRepositoryMock.Setup(r => r.GetByIdAsync(followerId))
           .ReturnsAsync(followerUser);
        _userRepositoryMock.Setup(r => r.GetByIdAsync(followingId))
          .ReturnsAsync(followingUser);

_followRepositoryMock.Setup(r => r.GetFollowAsync(followerId, followingId))
    .ReturnsAsync(existingFollow);

  // Act & Assert
 await Assert.ThrowsAsync<InvalidOperationException>(() =>
    _followHandler.Handle(command, CancellationToken.None));
    }

  [Fact]
  public async Task UnfollowUser_WithValidFollow_UnfollowsSuccessfully()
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

        var command = new UnfollowUserCommand
      {
    FollowerId = followerId,
         FollowingId = followingId
        };

        _followRepositoryMock.Setup(r => r.GetFollowAsync(followerId, followingId))
   .ReturnsAsync(follow);

 _followRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Follow>()))
            .Returns(Task.CompletedTask);

       // Act
      await _unfollowHandler.Handle(command, CancellationToken.None);

   // Assert
 Assert.False(follow.IsActive);
  _followRepositoryMock.Verify(r => r.UpdateAsync(follow), Times.Once);
   }

 [Fact]
    public async Task UnfollowUser_NotFollowing_ThrowsKeyNotFoundException()
    {
        // Arrange
        var followerId = Guid.NewGuid();
 var followingId = Guid.NewGuid();

        var command = new UnfollowUserCommand
     {
      FollowerId = followerId,
         FollowingId = followingId
   };

  _followRepositoryMock.Setup(r => r.GetFollowAsync(followerId, followingId))
          .ReturnsAsync((Follow)null!);

     // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
        _unfollowHandler.Handle(command, CancellationToken.None));
   }
}
