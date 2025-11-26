using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using MediatR;
using Medhasya.Smriti.Api.Controllers;
using Medhasya.Smriti.Application.Posts.Commands;
using Medhasya.Smriti.Application.Posts.Models;
using Medhasya.Smriti.Application.Posts.Queries;

namespace Medhasya.Smriti.Api.UnitTest;

/// <summary>
/// Comprehensive unit tests for PostsController.
/// Tests all CRUD operations for posts, likes, and feed functionality.
/// </summary>
public class PostsControllerTests
{
    private readonly Mock<IMediator> _mediatorMock;
    private readonly PostsController _controller;
    private readonly Guid _testUserId;
    private readonly Guid _testPostId;

    public PostsControllerTests()
    {
    _mediatorMock = new Mock<IMediator>();
     _controller = new PostsController(_mediatorMock.Object);
        _testUserId = Guid.NewGuid();
      _testPostId = Guid.NewGuid();
    }

    #region GetById Tests

    [Fact]
    public async Task GetById_WithValidPostId_ReturnsOkResultWithPost()
    {
        // Arrange
        var postId = Guid.NewGuid();
        var post = new PostDto 
        { 
        Id = postId, 
            UserId = _testUserId,
UserName = "Test User",
         Content = "Test content",
          CreatedAt = DateTime.UtcNow,
     CommentsCount = 5,
     LikesCount = 10
        };
  _mediatorMock.Setup(m => m.Send(It.IsAny<GetPostByIdQuery>(), default))
            .ReturnsAsync(post);

        // Act
        var result = await _controller.GetById(postId);

        // Assert
   var okResult = Assert.IsType<OkObjectResult>(result.Result);
    var returnedPost = Assert.IsType<PostDto>(okResult.Value);
  Assert.Equal(postId, returnedPost.Id);
        Assert.Equal("Test User", returnedPost.UserName);
 Assert.Equal("Test content", returnedPost.Content);
    }

  [Fact]
    public async Task GetById_WithCurrentUserId_PassesCurrentUserIdToQuery()
  {
        // Arrange
        var postId = Guid.NewGuid();
        var currentUserId = Guid.NewGuid();
        var post = new PostDto { Id = postId, UserId = _testUserId, IsLikedByCurrentUser = true };
        
        _mediatorMock.Setup(m => m.Send(
            It.Is<GetPostByIdQuery>(q => q.CurrentUserId == currentUserId),
            default))
    .ReturnsAsync(post);

  // Act
   var result = await _controller.GetById(postId, currentUserId);

// Assert
   var okResult = Assert.IsType<OkObjectResult>(result.Result);
    var returnedPost = Assert.IsType<PostDto>(okResult.Value);
        Assert.True(returnedPost.IsLikedByCurrentUser);
    }

    [Fact]
    public async Task GetById_WithInvalidPostId_HandlesException()
    {
        // Arrange
        var postId = Guid.NewGuid();
  _mediatorMock.Setup(m => m.Send(It.IsAny<GetPostByIdQuery>(), default))
          .ThrowsAsync(new KeyNotFoundException($"Post {postId} not found"));

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => _controller.GetById(postId));
    }

    #endregion

    #region GetFeed Tests

    [Fact]
    public async Task GetFeed_WithValidUserId_ReturnsOkResultWithPostsList()
    {
        // Arrange
      var posts = new List<PostDto> 
        { 
      new() { Id = Guid.NewGuid(), UserId = _testUserId, Content = "Post 1", CreatedAt = DateTime.UtcNow },
          new() { Id = Guid.NewGuid(), UserId = _testUserId, Content = "Post 2", CreatedAt = DateTime.UtcNow.AddMinutes(-5) },
   new() { Id = Guid.NewGuid(), UserId = _testUserId, Content = "Post 3", CreatedAt = DateTime.UtcNow.AddMinutes(-10) }
    };
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetUserFeedQuery>(), default))
            .ReturnsAsync(posts);

      // Act
    var result = await _controller.GetFeed(_testUserId);

        // Assert
    var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedPosts = Assert.IsAssignableFrom<IReadOnlyList<PostDto>>(okResult.Value);
 Assert.Equal(3, returnedPosts.Count);
    }

    [Fact]
    public async Task GetFeed_WithPagination_PassesPageParametersToQuery()
    {
        // Arrange
 var page = 2;
        var pageSize = 15;
        var posts = new List<PostDto> { new() { Id = Guid.NewGuid() } };
        
        _mediatorMock.Setup(m => m.Send(
    It.Is<GetUserFeedQuery>(q => q.Page == page && q.PageSize == pageSize),
            default))
            .ReturnsAsync(posts);

        // Act
   var result = await _controller.GetFeed(_testUserId, page, pageSize);

        // Assert
     var okResult = Assert.IsType<OkObjectResult>(result.Result);
     Assert.NotNull(okResult.Value);
        _mediatorMock.Verify(m => m.Send(
  It.Is<GetUserFeedQuery>(q => q.Page == page && q.PageSize == pageSize),
      default), Times.Once);
    }

    [Fact]
    public async Task GetFeed_WithDefaultPagination_UsesDefaultPageSize()
  {
        // Arrange
        var posts = new List<PostDto>();
      _mediatorMock.Setup(m => m.Send(
     It.Is<GetUserFeedQuery>(q => q.Page == 1 && q.PageSize == 10),
 default))
  .ReturnsAsync(posts);

        // Act
        var result = await _controller.GetFeed(_testUserId);

// Assert
        _mediatorMock.Verify(m => m.Send(
            It.Is<GetUserFeedQuery>(q => q.Page == 1 && q.PageSize == 10),
       default), Times.Once);
    }

    [Fact]
    public async Task GetFeed_ReturnsEmptyList_WhenNoPostsExist()
    {
        // Arrange
        var emptyPosts = new List<PostDto>();
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetUserFeedQuery>(), default))
        .ReturnsAsync(emptyPosts);

        // Act
        var result = await _controller.GetFeed(_testUserId);

        // Assert
   var okResult = Assert.IsType<OkObjectResult>(result.Result);
 var returnedPosts = Assert.IsAssignableFrom<IReadOnlyList<PostDto>>(okResult.Value);
        Assert.Empty(returnedPosts);
    }

    #endregion

    #region Create Tests

    [Fact]
    public async Task Create_WithValidCommand_ReturnsCreatedAtActionWithPostId()
    {
        // Arrange
 var command = new CreatePostCommand { Content = "New post content", MediaUrl = null };
        var createdPostId = Guid.NewGuid();
        _mediatorMock.Setup(m => m.Send(It.IsAny<CreatePostCommand>(), default))
  .ReturnsAsync(createdPostId);

        // Act
        var result = await _controller.Create(_testUserId, command);

        // Assert
        var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(PostsController.GetById), createdAtActionResult.ActionName);
        Assert.Equal(createdPostId, createdAtActionResult.Value);
    }

    [Fact]
    public async Task Create_SetsUserIdFromParameter()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var command = new CreatePostCommand { Content = "Test" };
        var postId = Guid.NewGuid();
        
        _mediatorMock.Setup(m => m.Send(
            It.Is<CreatePostCommand>(c => c.UserId == userId),
            default))
            .ReturnsAsync(postId);

        // Act
        await _controller.Create(userId, command);

        // Assert
      _mediatorMock.Verify(m => m.Send(
  It.Is<CreatePostCommand>(c => c.UserId == userId),
            default), Times.Once);
    }

    [Fact]
    public async Task Create_WithMediaUrl_IncludesMediaUrlInCommand()
    {
 // Arrange
        var mediaUrl = "https://example.com/image.jpg";
        var command = new CreatePostCommand { Content = "Post with image", MediaUrl = mediaUrl };
 var postId = Guid.NewGuid();
        
  _mediatorMock.Setup(m => m.Send(It.IsAny<CreatePostCommand>(), default))
         .ReturnsAsync(postId);

   // Act
   await _controller.Create(_testUserId, command);

  // Assert
        _mediatorMock.Verify(m => m.Send(
     It.Is<CreatePostCommand>(c => c.MediaUrl == mediaUrl),
      default), Times.Once);
    }

    [Fact]
    public async Task Create_HandlesException_WhenMediaTooLarge()
    {
      // Arrange
        var command = new CreatePostCommand { Content = "Test" };
    _mediatorMock.Setup(m => m.Send(It.IsAny<CreatePostCommand>(), default))
       .ThrowsAsync(new InvalidOperationException("Media file too large"));

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => _controller.Create(_testUserId, command));
    }

    #endregion

    #region Update Tests

    [Fact]
    public async Task Update_WithValidCommand_ReturnsNoContent()
    {
    // Arrange
        var postId = Guid.NewGuid();
        var command = new UpdatePostCommand { Content = "Updated content" };
        _mediatorMock.Setup(m => m.Send(It.IsAny<UpdatePostCommand>(), default))
 .Returns(Task.FromResult(Unit.Value));

        // Act
   var result = await _controller.Update(postId, _testUserId, command);

        // Assert
    Assert.IsType<NoContentResult>(result);
    }

  [Fact]
    public async Task Update_SetsPostIdAndUserIdFromParameters()
  {
        // Arrange
        var postId = Guid.NewGuid();
        var userId = Guid.NewGuid();
 var command = new UpdatePostCommand { Content = "Updated" };
     
   _mediatorMock.Setup(m => m.Send(
    It.Is<UpdatePostCommand>(c => c.Id == postId && c.UserId == userId),
 default))
     .Returns(Task.FromResult(Unit.Value));

     // Act
 await _controller.Update(postId, userId, command);

      // Assert
  _mediatorMock.Verify(m => m.Send(
    It.Is<UpdatePostCommand>(c => c.Id == postId && c.UserId == userId),
      default), Times.Once);
  }

    [Fact]
    public async Task Update_WithUnauthorizedUser_ThrowsUnauthorizedAccessException()
    {
// Arrange
  var postId = Guid.NewGuid();
 var userId = Guid.NewGuid();
        var command = new UpdatePostCommand { Content = "Updated" };
      
      _mediatorMock.Setup(m => m.Send(It.IsAny<UpdatePostCommand>(), default))
       .ThrowsAsync(new UnauthorizedAccessException("Only post owner can update"));

 // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => 
     _controller.Update(postId, userId, command));
  }

    [Fact]
 public async Task Update_WithNonExistentPost_ThrowsKeyNotFoundException()
  {
    // Arrange
        var postId = Guid.NewGuid();
    var command = new UpdatePostCommand { Content = "Updated" };
        
        _mediatorMock.Setup(m => m.Send(It.IsAny<UpdatePostCommand>(), default))
     .ThrowsAsync(new KeyNotFoundException($"Post {postId} not found"));

        // Act & Assert
      await Assert.ThrowsAsync<KeyNotFoundException>(() => 
   _controller.Update(postId, _testUserId, command));
  }

    #endregion

  #region Delete Tests

    [Fact]
    public async Task Delete_WithValidPostId_ReturnsNoContent()
    {
 // Arrange
        var postId = Guid.NewGuid();
    _mediatorMock.Setup(m => m.Send(It.IsAny<DeletePostCommand>(), default))
    .Returns(Task.FromResult(Unit.Value));

      // Act
 var result = await _controller.Delete(postId, _testUserId);

     // Assert
   Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Delete_PassesPostIdAndUserIdToCommand()
 {
    // Arrange
        var postId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        
        _mediatorMock.Setup(m => m.Send(
     It.Is<DeletePostCommand>(c => c.Id == postId && c.UserId == userId),
    default))
     .Returns(Task.FromResult(Unit.Value));

   // Act
 await _controller.Delete(postId, userId);

        // Assert
   _mediatorMock.Verify(m => m.Send(
  It.Is<DeletePostCommand>(c => c.Id == postId && c.UserId == userId),
     default), Times.Once);
    }

    [Fact]
    public async Task Delete_WithUnauthorizedUser_ThrowsUnauthorizedAccessException()
    {
 // Arrange
        var postId = Guid.NewGuid();
   var userId = Guid.NewGuid();
    
   _mediatorMock.Setup(m => m.Send(It.IsAny<DeletePostCommand>(), default))
          .ThrowsAsync(new UnauthorizedAccessException("Only post owner can delete"));

  // Act & Assert
      await Assert.ThrowsAsync<UnauthorizedAccessException>(() => 
     _controller.Delete(postId, userId));
    }

  [Fact]
    public async Task Delete_WithNonExistentPost_ThrowsKeyNotFoundException()
    {
    // Arrange
  var postId = Guid.NewGuid();
        
 _mediatorMock.Setup(m => m.Send(It.IsAny<DeletePostCommand>(), default))
 .ThrowsAsync(new KeyNotFoundException($"Post {postId} not found"));

        // Act & Assert
  await Assert.ThrowsAsync<KeyNotFoundException>(() => 
  _controller.Delete(postId, _testUserId));
    }

    #endregion

    #region Like Tests

    [Fact]
    public async Task LikePost_WithValidPostId_ReturnsOkWithLikeId()
    {
        // Arrange
     var postId = Guid.NewGuid();
        var likeId = Guid.NewGuid();
    _mediatorMock.Setup(m => m.Send(It.IsAny<LikePostCommand>(), default))
            .ReturnsAsync(likeId);

        // Act
  var result = await _controller.LikePost(postId, _testUserId);

    // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(likeId, okResult.Value);
    }

    [Fact]
    public async Task LikePost_PassesPostIdAndUserIdToCommand()
    {
  // Arrange
        var postId = Guid.NewGuid();
   var userId = Guid.NewGuid();
        var likeId = Guid.NewGuid();
      
        _mediatorMock.Setup(m => m.Send(
  It.Is<LikePostCommand>(c => c.PostId == postId && c.UserId == userId),
       default))
    .ReturnsAsync(likeId);

 // Act
  await _controller.LikePost(postId, userId);

        // Assert
        _mediatorMock.Verify(m => m.Send(
            It.Is<LikePostCommand>(c => c.PostId == postId && c.UserId == userId),
            default), Times.Once);
  }

    [Fact]
    public async Task LikePost_WhenAlreadyLiked_ThrowsInvalidOperationException()
{
        // Arrange
        var postId = Guid.NewGuid();
        _mediatorMock.Setup(m => m.Send(It.IsAny<LikePostCommand>(), default))
      .ThrowsAsync(new InvalidOperationException("User already liked this post"));

     // Act & Assert
   await Assert.ThrowsAsync<InvalidOperationException>(() => 
    _controller.LikePost(postId, _testUserId));
    }

  [Fact]
    public async Task LikePost_WhenPostNotFound_ThrowsKeyNotFoundException()
    {
        // Arrange
    var postId = Guid.NewGuid();
        _mediatorMock.Setup(m => m.Send(It.IsAny<LikePostCommand>(), default))
          .ThrowsAsync(new KeyNotFoundException($"Post {postId} not found"));

        // Act & Assert
  await Assert.ThrowsAsync<KeyNotFoundException>(() => 
      _controller.LikePost(postId, _testUserId));
    }

    #endregion

    #region Unlike Tests

    [Fact]
    public async Task UnlikePost_WithValidPostId_ReturnsNoContent()
    {
   // Arrange
 var postId = Guid.NewGuid();
     _mediatorMock.Setup(m => m.Send(It.IsAny<UnlikePostCommand>(), default))
   .Returns(Task.FromResult(Unit.Value));

      // Act
 var result = await _controller.UnlikePost(postId, _testUserId);

    // Assert
   Assert.IsType<NoContentResult>(result);
  }

    [Fact]
    public async Task UnlikePost_PassesPostIdAndUserIdToCommand()
    {
   // Arrange
  var postId = Guid.NewGuid();
      var userId = Guid.NewGuid();

      _mediatorMock.Setup(m => m.Send(
  It.Is<UnlikePostCommand>(c => c.PostId == postId && c.UserId == userId),
    default))
  .Returns(Task.FromResult(Unit.Value));

        // Act
   await _controller.UnlikePost(postId, userId);

        // Assert
        _mediatorMock.Verify(m => m.Send(
   It.Is<UnlikePostCommand>(c => c.PostId == postId && c.UserId == userId),
     default), Times.Once);
    }

    [Fact]
    public async Task UnlikePost_WhenNotLiked_ThrowsInvalidOperationException()
  {
        // Arrange
        var postId = Guid.NewGuid();
        _mediatorMock.Setup(m => m.Send(It.IsAny<UnlikePostCommand>(), default))
.ThrowsAsync(new InvalidOperationException("User has not liked this post"));

        // Act & Assert
  await Assert.ThrowsAsync<InvalidOperationException>(() => 
_controller.UnlikePost(postId, _testUserId));
    }

    #endregion

    #region Like Count Tests

    [Fact]
    public async Task GetLikeCount_WithValidPostId_ReturnsOkWithCount()
    {
        // Arrange
   var postId = Guid.NewGuid();
        var likeCount = 42;
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetPostLikeCountQuery>(), default))
 .ReturnsAsync(likeCount);

        // Act
      var result = await _controller.GetLikeCount(postId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(likeCount, okResult.Value);
    }

    [Fact]
    public async Task GetLikeCount_ReturnsZero_WhenNoLikes()
    {
        // Arrange
  var postId = Guid.NewGuid();
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetPostLikeCountQuery>(), default))
    .ReturnsAsync(0);

        // Act
     var result = await _controller.GetLikeCount(postId);

   // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(0, okResult.Value);
    }

    [Fact]
    public async Task GetLikeCount_WithNonExistentPost_ThrowsKeyNotFoundException()
    {
        // Arrange
  var postId = Guid.NewGuid();
    _mediatorMock.Setup(m => m.Send(It.IsAny<GetPostLikeCountQuery>(), default))
        .ThrowsAsync(new KeyNotFoundException($"Post {postId} not found"));

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => _controller.GetLikeCount(postId));
  }

    #endregion

    #region IsLikedByUser Tests

    [Fact]
    public async Task IsLikedByUser_WhenLiked_ReturnsTrue()
 {
        // Arrange
      var postId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        _mediatorMock.Setup(m => m.Send(
    It.Is<IsPostLikedByUserQuery>(q => q.PostId == postId && q.UserId == userId),
  default))
       .ReturnsAsync(true);

    // Act
        var result = await _controller.IsLikedByUser(postId, userId);

// Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.True((bool)okResult.Value!);
    }

    [Fact]
    public async Task IsLikedByUser_WhenNotLiked_ReturnsFalse()
    {
  // Arrange
        var postId = Guid.NewGuid();
        var userId = Guid.NewGuid();
    _mediatorMock.Setup(m => m.Send(It.IsAny<IsPostLikedByUserQuery>(), default))
  .ReturnsAsync(false);

        // Act
        var result = await _controller.IsLikedByUser(postId, userId);

     // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
    Assert.False((bool)okResult.Value!);
  }

    [Fact]
    public async Task IsLikedByUser_PassesCorrectQueryParameters()
    {
        // Arrange
        var postId = Guid.NewGuid();
        var userId = Guid.NewGuid();
     
    _mediatorMock.Setup(m => m.Send(
      It.Is<IsPostLikedByUserQuery>(q => q.PostId == postId && q.UserId == userId),
  default))
      .ReturnsAsync(true);

        // Act
 await _controller.IsLikedByUser(postId, userId);

        // Assert
        _mediatorMock.Verify(m => m.Send(
         It.Is<IsPostLikedByUserQuery>(q => q.PostId == postId && q.UserId == userId),
 default), Times.Once);
    }

    #endregion

    #region Integration Tests

    [Fact]
    public async Task CompletePostLifecycle_CreateUpdateLikeDelete()
    {
     // Arrange
     var postId = Guid.NewGuid();
        var userId = Guid.NewGuid();
   var likeId = Guid.NewGuid();

  var createCommand = new CreatePostCommand { Content = "Test post" };
        var updateCommand = new UpdatePostCommand { Content = "Updated post" };

   _mediatorMock.Setup(m => m.Send(It.Is<CreatePostCommand>(c => c.UserId == userId), default))
      .ReturnsAsync(postId);
_mediatorMock.Setup(m => m.Send(It.Is<UpdatePostCommand>(c => c.Id == postId), default))
       .Returns(Task.FromResult(Unit.Value));
      _mediatorMock.Setup(m => m.Send(It.Is<LikePostCommand>(c => c.PostId == postId), default))
    .ReturnsAsync(likeId);
      _mediatorMock.Setup(m => m.Send(It.Is<DeletePostCommand>(c => c.Id == postId), default))
    .Returns(Task.FromResult(Unit.Value));

  // Act - Create
  var createResult = await _controller.Create(userId, createCommand);

  // Assert - Create
      var createdAtResult = Assert.IsType<CreatedAtActionResult>(createResult.Result);
   Assert.Equal(postId, createdAtResult.Value);

        // Act - Update
 var updateResult = await _controller.Update(postId, userId, updateCommand);

  // Assert - Update
    Assert.IsType<NoContentResult>(updateResult);

     // Act - Like
        var likeResult = await _controller.LikePost(postId, userId);

 // Assert - Like
 var likeOkResult = Assert.IsType<OkObjectResult>(likeResult.Result);
     Assert.Equal(likeId, likeOkResult.Value);

   // Act - Delete
        var deleteResult = await _controller.Delete(postId, userId);

      // Assert - Delete
    Assert.IsType<NoContentResult>(deleteResult);
    }

    [Fact]
    public async Task MediatorSendIsCalledWithCorrectTypes()
    {
     // Arrange
        var postId = Guid.NewGuid();

        // Act
      await _controller.GetById(postId);
        await _controller.GetFeed(_testUserId);
  await _controller.LikePost(postId, _testUserId);
        await _controller.GetLikeCount(postId);

        // Assert
        _mediatorMock.Verify(m => m.Send(It.IsAny<GetPostByIdQuery>(), default), Times.Once);
        _mediatorMock.Verify(m => m.Send(It.IsAny<GetUserFeedQuery>(), default), Times.Once);
      _mediatorMock.Verify(m => m.Send(It.IsAny<LikePostCommand>(), default), Times.Once);
        _mediatorMock.Verify(m => m.Send(It.IsAny<GetPostLikeCountQuery>(), default), Times.Once);
    }

    #endregion
}