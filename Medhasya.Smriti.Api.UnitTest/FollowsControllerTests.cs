using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using Medhasya.Smriti.Api.Controllers;
using Medhasya.Smriti.Application.Follows.Commands;
using Medhasya.Smriti.Application.Follows.Models;
using Medhasya.Smriti.Application.Follows.Queries;

namespace Medhasya.Smriti.Api.UnitTest;

public class FollowsControllerTests
{
 private readonly Mock<IMediator> _mediatorMock;
    private readonly FollowsController _controller;

    public FollowsControllerTests()
    {
        _mediatorMock = new Mock<IMediator>();
_controller = new FollowsController(_mediatorMock.Object);
    }

    [Fact]
    public async Task FollowUser_WithValidIds_ReturnsCreatedAtAction()
    {
 // Arrange
        var followerId = Guid.NewGuid();
        var followingId = Guid.NewGuid();
        var followId = Guid.NewGuid();

        _mediatorMock.Setup(m => m.Send(It.IsAny<FollowUserCommand>(), default))
      .ReturnsAsync(followId);

        // Act
        var result = await _controller.FollowUser(followingId, followerId);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(FollowsController.FollowUser), createdResult.ActionName);
        Assert.Equal(followId, createdResult.Value);
    }

    [Fact]
    public async Task UnfollowUser_WithValidIds_ReturnsNoContent()
{
        // Arrange
        var followerId = Guid.NewGuid();
        var followingId = Guid.NewGuid();

  _mediatorMock.Setup(m => m.Send(It.IsAny<UnfollowUserCommand>(), default))
         .Returns(Task.FromResult(Unit.Value));

     // Act
        var result = await _controller.UnfollowUser(followingId, followerId);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task GetFollowers_WithValidUserId_ReturnsOkWithFollowers()
    {
      // Arrange
        var userId = Guid.NewGuid();
        var followers = new List<FollowDto>
 {
      new() { Id = Guid.NewGuid(), FollowerId = Guid.NewGuid(), FollowingId = userId, FollowerName = "John Doe" },
            new() { Id = Guid.NewGuid(), FollowerId = Guid.NewGuid(), FollowingId = userId, FollowerName = "Jane Smith" }
        };

    _mediatorMock.Setup(m => m.Send(It.IsAny<GetUserFollowersQuery>(), default))
         .ReturnsAsync(followers.AsReadOnly());

     // Act
        var result = await _controller.GetFollowers(userId);

        // Assert
  var okResult = Assert.IsType<OkObjectResult>(result.Result);
      var returnedFollowers = Assert.IsAssignableFrom<IReadOnlyList<FollowDto>>(okResult.Value);
        Assert.Equal(2, returnedFollowers.Count);
    }

    [Fact]
    public async Task GetFollowing_WithValidUserId_ReturnsOkWithFollowing()
    {
     // Arrange
        var userId = Guid.NewGuid();
        var following = new List<FollowDto>
        {
       new() { Id = Guid.NewGuid(), FollowerId = userId, FollowingId = Guid.NewGuid(), FollowingName = "Tech Company" },
            new() { Id = Guid.NewGuid(), FollowerId = userId, FollowingId = Guid.NewGuid(), FollowingName = "Industry Leader" }
        };

        _mediatorMock.Setup(m => m.Send(It.IsAny<GetUserFollowingQuery>(), default))
            .ReturnsAsync(following.AsReadOnly());

        // Act
        var result = await _controller.GetFollowing(userId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
     var returnedFollowing = Assert.IsAssignableFrom<IReadOnlyList<FollowDto>>(okResult.Value);
   Assert.Equal(2, returnedFollowing.Count);
    }

    [Fact]
    public async Task IsFollowing_WithActiveFollow_ReturnsTrue()
    {
        // Arrange
        var followerId = Guid.NewGuid();
  var followingId = Guid.NewGuid();

        _mediatorMock.Setup(m => m.Send(It.IsAny<IsFollowingQuery>(), default))
          .ReturnsAsync(true);

        // Act
        var result = await _controller.IsFollowing(followingId, followerId);

        // Assert
     var okResult = Assert.IsType<OkObjectResult>(result.Result);
Assert.True((bool)okResult.Value!);
    }

    [Fact]
    public async Task IsFollowing_WithoutFollow_ReturnsFalse()
    {
        // Arrange
   var followerId = Guid.NewGuid();
        var followingId = Guid.NewGuid();

        _mediatorMock.Setup(m => m.Send(It.IsAny<IsFollowingQuery>(), default))
            .ReturnsAsync(false);

        // Act
        var result = await _controller.IsFollowing(followingId, followerId);

 // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.False((bool)okResult.Value!);
    }

    [Fact]
    public async Task GetCounts_WithValidUserId_ReturnsFollowerAndFollowingCounts()
    {
   // Arrange
        var userId = Guid.NewGuid();
        var followerCount = 150;
   var followingCount = 75;

        _mediatorMock.Setup(m => m.Send(It.IsAny<GetFollowerCountQuery>(), default))
            .ReturnsAsync(followerCount);

        _mediatorMock.Setup(m => m.Send(It.IsAny<GetFollowingCountQuery>(), default))
  .ReturnsAsync(followingCount);

        // Act
   var result = await _controller.GetCounts(userId);

   // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.NotNull(okResult.Value);
    }

    [Fact]
    public async Task FollowUser_PassesCorrectCommandToMediator()
    {
        // Arrange
        var followerId = Guid.NewGuid();
     var followingId = Guid.NewGuid();

        _mediatorMock.Setup(m => m.Send(It.IsAny<FollowUserCommand>(), default))
  .ReturnsAsync(Guid.NewGuid());

        // Act
        await _controller.FollowUser(followingId, followerId);

     // Assert
        _mediatorMock.Verify(m => m.Send(
            It.Is<FollowUserCommand>(cmd =>
  cmd.FollowerId == followerId &&
          cmd.FollowingId == followingId),
            default), Times.Once);
    }

    [Fact]
    public async Task GetFollowers_WithPagination_PassesPaginationParameters()
    {
        // Arrange
        var userId = Guid.NewGuid();
      var page = 2;
var pageSize = 25;

        _mediatorMock.Setup(m => m.Send(It.IsAny<GetUserFollowersQuery>(), default))
            .ReturnsAsync(new List<FollowDto>().AsReadOnly());

        // Act
        await _controller.GetFollowers(userId, page, pageSize);

        // Assert
      _mediatorMock.Verify(m => m.Send(
It.Is<GetUserFollowersQuery>(q =>
                q.UserId == userId &&
   q.Page == page &&
      q.PageSize == pageSize),
            default), Times.Once);
    }
}
