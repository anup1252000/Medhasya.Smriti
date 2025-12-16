using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using MediatR;
using Medhasya.Smriti.Api.Controllers;
using Medhasya.Smriti.Application.Posts.Commands;
using Medhasya.Smriti.Application.Posts.Models;
using Medhasya.Smriti.Application.Posts.Queries;
using System.Security.Claims;

namespace Medhasya.Smriti.Api.UnitTest;

/// <summary>
/// Unit tests for CommentsController.
/// Tests all CRUD operations without requiring authentication.
/// </summary>
public class CommentsControllerTests
{
 private readonly Mock<IMediator> _mediatorMock;
    private readonly CommentsController _controller;
  private readonly Guid _testPostId;
    private readonly Guid _testUserId;
    private readonly Guid _testCommentId;

    public CommentsControllerTests()
    {
 _mediatorMock = new Mock<IMediator>();
        _testPostId = Guid.NewGuid();
        _testUserId = Guid.NewGuid();
        _testCommentId = Guid.NewGuid();

   // Create controller with no authentication required
      _controller = new CommentsController(_mediatorMock.Object);

  // Setup unauthenticated context
  var httpContext = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity()) };
        _controller.ControllerContext = new ControllerContext { HttpContext = httpContext };
  }

    [Fact]
public async Task GetById_ReturnsOkResult_WithComment()
    {
   // Arrange
        var commentId = Guid.NewGuid();
   var comment = new CommentDto
        {
      Id = commentId,
     PostId = _testPostId,
  UserId = _testUserId,
  UserName = "John Doe",
            UserProfileImage = "https://example.com/image.jpg",
      Content = "Great post!",
            CreatedAt = DateTime.UtcNow,
    UpdatedAt = null
     };

      _mediatorMock.Setup(m => m.Send(
     It.Is<GetCommentByIdQuery>(q => q.CommentId == commentId),
       It.IsAny<CancellationToken>()))
      .ReturnsAsync(comment);

// Act
    var actionResult = await _controller.GetById(commentId);

    // Assert
     var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedComment = Assert.IsType<CommentDto>(okResult.Value);
     Assert.Equal(commentId, returnedComment.Id);
        Assert.Equal("Great post!", returnedComment.Content);
    }

    [Fact]
    public async Task GetById_ThrowsKeyNotFoundException_WhenCommentNotFound()
    {
  // Arrange
        var commentId = Guid.NewGuid();
   _mediatorMock.Setup(m => m.Send(
      It.Is<GetCommentByIdQuery>(q => q.CommentId == commentId),
        It.IsAny<CancellationToken>()))
         .ThrowsAsync(new KeyNotFoundException($"Comment with ID {commentId} not found."));

  // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => _controller.GetById(commentId));
    }

    [Fact]
    public async Task GetPostComments_ReturnsOkResult_WithCommentsList()
    {
        // Arrange
        var comments = new List<CommentDto>
        {
            new() { Id = Guid.NewGuid(), PostId = _testPostId, UserId = Guid.NewGuid(), UserName = "Alice", Content = "First comment", CreatedAt = DateTime.UtcNow },
            new() { Id = Guid.NewGuid(), PostId = _testPostId, UserId = Guid.NewGuid(), UserName = "Bob", Content = "Second comment", CreatedAt = DateTime.UtcNow.AddMinutes(-1) }
        };

     _mediatorMock.Setup(m => m.Send(
         It.Is<GetPostCommentsQuery>(q => q.PostId == _testPostId && q.Page == 1 && q.PageSize == 10),
       It.IsAny<CancellationToken>()))
            .ReturnsAsync(comments.AsReadOnly());

        // Act
        var actionResult = await _controller.GetPostComments(_testPostId, 1, 10);

    // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedComments = Assert.IsAssignableFrom<IReadOnlyList<CommentDto>>(okResult.Value);
   Assert.Equal(2, returnedComments.Count);
    }

    [Theory]
 [InlineData(1, 10)]
    [InlineData(2, 5)]
    [InlineData(3, 20)]
    public async Task GetPostComments_SupportsPagination(int page, int pageSize)
    {
        // Arrange
        var comments = new List<CommentDto> { new() { Id = Guid.NewGuid() } };
        _mediatorMock.Setup(m => m.Send(
     It.Is<GetPostCommentsQuery>(q => q.PostId == _testPostId && q.Page == page && q.PageSize == pageSize),
     It.IsAny<CancellationToken>()))
     .ReturnsAsync(comments.AsReadOnly());

        // Act
        var result = await _controller.GetPostComments(_testPostId, page, pageSize);

        // Assert
   var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.NotNull(okResult.Value);
    }

    [Fact]
    public async Task GetPostComments_ReturnsEmptyList_WhenNoComments()
 {
        // Arrange
   var emptyComments = new List<CommentDto>().AsReadOnly();
        _mediatorMock.Setup(m => m.Send(
        It.IsAny<GetPostCommentsQuery>(),
    It.IsAny<CancellationToken>()))
 .ReturnsAsync(emptyComments);

 // Act
 var actionResult = await _controller.GetPostComments(_testPostId);

// Assert
  var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
    var returnedComments = Assert.IsAssignableFrom<IReadOnlyList<CommentDto>>(okResult.Value);
  Assert.Empty(returnedComments);
    }

    [Fact]
  public async Task Create_ReturnsCreatedAtAction_WithCommentId()
    {
        // Arrange
        var command = new CreateCommentCommand { Content = "Great post!" };
        var generatedCommentId = Guid.NewGuid();

        _mediatorMock.Setup(m => m.Send(
 It.Is<CreateCommentCommand>(c => c.Content == "Great post!"),
       It.IsAny<CancellationToken>()))
 .ReturnsAsync(generatedCommentId);

     // Act
      var actionResult = await _controller.Create(_testPostId, _testUserId, command);

        // Assert
var createdResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
   Assert.Equal(nameof(CommentsController.GetById), createdResult.ActionName);
        Assert.Equal(generatedCommentId, createdResult.Value);
    }

    [Fact]
    public async Task Create_SendsCreateCommentCommandToMediator()
    {
     // Arrange
      var command = new CreateCommentCommand { Content = "Test comment" };
var commentId = Guid.NewGuid();

      _mediatorMock.Setup(m => m.Send(
 It.IsAny<CreateCommentCommand>(),
      It.IsAny<CancellationToken>()))
            .ReturnsAsync(commentId);

        // Act
  await _controller.Create(_testPostId, _testUserId, command);

        // Assert
        _mediatorMock.Verify(m => m.Send(
    It.Is<CreateCommentCommand>(c => c.PostId == _testPostId && c.Content == "Test comment"),
   It.IsAny<CancellationToken>()), Times.Once);
 }

    [Fact]
    public async Task Create_ThrowsArgumentException_WhenContentEmpty()
    {
      // Arrange
 var command = new CreateCommentCommand { Content = "" };
    _mediatorMock.Setup(m => m.Send(
        It.IsAny<CreateCommentCommand>(),
       It.IsAny<CancellationToken>()))
  .ThrowsAsync(new ArgumentException("Comment content cannot be empty."));

  // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _controller.Create(_testPostId, _testUserId, command));
    }

    [Fact]
    public async Task Create_ThrowsKeyNotFoundException_WhenPostNotFound()
    {
 // Arrange
        var command = new CreateCommentCommand { Content = "Great post!" };
        var postId = Guid.NewGuid();

   _mediatorMock.Setup(m => m.Send(
        It.IsAny<CreateCommentCommand>(),
   It.IsAny<CancellationToken>()))
   .ThrowsAsync(new KeyNotFoundException($"Post with ID {postId} not found."));

    // Act & Assert
  await Assert.ThrowsAsync<KeyNotFoundException>(() => _controller.Create(postId, _testUserId, command));
    }

    [Fact]
    public async Task Update_ReturnsNoContent_WhenSuccessful()
    {
   // Arrange
        var command = new UpdateCommentCommand { Content = "Updated content" };
      _mediatorMock.Setup(m => m.Send(
  It.IsAny<UpdateCommentCommand>(),
It.IsAny<CancellationToken>()))
        .Returns(Task.CompletedTask);

     // Act
var result = await _controller.Update(_testCommentId, _testUserId, command);

    // Assert
        Assert.IsType<NoContentResult>(result);
    }

 [Fact]
    public async Task Update_SendsUpdateCommentCommandToMediator()
    {
  // Arrange
        var command = new UpdateCommentCommand { Content = "Updated" };
      _mediatorMock.Setup(m => m.Send(
  It.IsAny<UpdateCommentCommand>(),
            It.IsAny<CancellationToken>()))
   .Returns(Task.CompletedTask);

        // Act
await _controller.Update(_testCommentId, _testUserId, command);

      // Assert
        _mediatorMock.Verify(m => m.Send(
   It.Is<UpdateCommentCommand>(c => c.Id == _testCommentId && c.Content == "Updated"),
            It.IsAny<CancellationToken>()), Times.Once);
  }

    [Fact]
    public async Task Update_ThrowsUnauthorizedAccessException_WhenNotCommentCreator()
  {
    // Arrange
var command = new UpdateCommentCommand { Content = "Updated" };
  _mediatorMock.Setup(m => m.Send(
  It.IsAny<UpdateCommentCommand>(),
     It.IsAny<CancellationToken>()))
.ThrowsAsync(new UnauthorizedAccessException("Only the comment creator can update this comment."));

     // Act & Assert
     await Assert.ThrowsAsync<UnauthorizedAccessException>(() => _controller.Update(_testCommentId, _testUserId, command));
}

    [Fact]
    public async Task Update_ThrowsKeyNotFoundException_WhenCommentNotFound()
    {
    // Arrange
   var commentId = Guid.NewGuid();
        var command = new UpdateCommentCommand { Content = "Updated" };

      _mediatorMock.Setup(m => m.Send(
  It.IsAny<UpdateCommentCommand>(),
    It.IsAny<CancellationToken>()))
          .ThrowsAsync(new KeyNotFoundException($"Comment with ID {commentId} not found."));

     // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => _controller.Update(commentId, _testUserId, command));
    }

    [Fact]
    public async Task Update_ThrowsArgumentException_WhenContentEmpty()
    {
      // Arrange
   var command = new UpdateCommentCommand { Content = "" };
   _mediatorMock.Setup(m => m.Send(
     It.IsAny<UpdateCommentCommand>(),
It.IsAny<CancellationToken>()))
     .ThrowsAsync(new ArgumentException("Comment content cannot be empty."));

        // Act & Assert
     await Assert.ThrowsAsync<ArgumentException>(() => _controller.Update(_testCommentId, _testUserId, command));
    }

    [Fact]
public async Task Delete_ReturnsNoContent_WhenSuccessful()
    {
    // Arrange
        _mediatorMock.Setup(m => m.Send(
  It.IsAny<DeleteCommentCommand>(),
It.IsAny<CancellationToken>()))
 .Returns(Task.CompletedTask);

     // Act
 var result = await _controller.Delete(_testCommentId, _testUserId);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Delete_SendsDeleteCommentCommandToMediator()
    {
    // Arrange
    _mediatorMock.Setup(m => m.Send(
      It.IsAny<DeleteCommentCommand>(),
     It.IsAny<CancellationToken>()))
      .Returns(Task.CompletedTask);

        // Act
        await _controller.Delete(_testCommentId, _testUserId);

   // Assert
 _mediatorMock.Verify(m => m.Send(
    It.Is<DeleteCommentCommand>(c => c.Id == _testCommentId),
   It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Delete_ThrowsUnauthorizedAccessException_WhenNotCommentCreator()
    {
     // Arrange
      _mediatorMock.Setup(m => m.Send(
     It.IsAny<DeleteCommentCommand>(),
            It.IsAny<CancellationToken>()))
         .ThrowsAsync(new UnauthorizedAccessException("Only the comment creator can delete this comment."));

    // Act & Assert
   await Assert.ThrowsAsync<UnauthorizedAccessException>(() => _controller.Delete(_testCommentId, _testUserId));
    }

    [Fact]
    public async Task Delete_ThrowsKeyNotFoundException_WhenCommentNotFound()
  {
        // Arrange
 var commentId = Guid.NewGuid();
        _mediatorMock.Setup(m => m.Send(
        It.IsAny<DeleteCommentCommand>(),
         It.IsAny<CancellationToken>()))
    .ThrowsAsync(new KeyNotFoundException($"Comment with ID {commentId} not found."));

        // Act & Assert
   await Assert.ThrowsAsync<KeyNotFoundException>(() => _controller.Delete(commentId, _testUserId));
  }

    [Fact]
    public async Task MultipleOperations_WorksCorrectly()
    {
     // Arrange
        var commentId = Guid.NewGuid();
   var comment = new CommentDto { Id = commentId, Content = "Test" };
        var createCommand = new CreateCommentCommand { Content = "New comment" };
   var updateCommand = new UpdateCommentCommand { Content = "Updated" };

        _mediatorMock.Setup(m => m.Send(
 It.Is<CreateCommentCommand>(c => c.Content == "New comment"),
    It.IsAny<CancellationToken>()))
       .ReturnsAsync(commentId);

        _mediatorMock.Setup(m => m.Send(
  It.Is<GetCommentByIdQuery>(q => q.CommentId == commentId),
      It.IsAny<CancellationToken>()))
            .ReturnsAsync(comment);

        _mediatorMock.Setup(m => m.Send(
    It.Is<UpdateCommentCommand>(u => u.Content == "Updated"),
  It.IsAny<CancellationToken>()))
       .Returns(Task.CompletedTask);

    _mediatorMock.Setup(m => m.Send(
  It.Is<DeleteCommentCommand>(d => d.Id == commentId),
       It.IsAny<CancellationToken>()))
         .Returns(Task.CompletedTask);

        // Act
        var createResult = await _controller.Create(_testPostId, _testUserId, createCommand);
      var getResult = await _controller.GetById(commentId);
  var updateResult = await _controller.Update(commentId, _testUserId, updateCommand);
   var deleteResult = await _controller.Delete(commentId, _testUserId);

    // Assert
        Assert.IsType<CreatedAtActionResult>(createResult.Result);
        Assert.IsType<OkObjectResult>(getResult.Result);
        Assert.IsType<NoContentResult>(updateResult);
        Assert.IsType<NoContentResult>(deleteResult);
    }

    [Fact]
    public async Task Controller_AllowsAnonymousRequests()
 {
   // Arrange
        var httpContext = new DefaultHttpContext();
   var controller = new CommentsController(_mediatorMock.Object);
     controller.ControllerContext = new ControllerContext { HttpContext = httpContext };

        var command = new CreateCommentCommand { Content = "Anonymous comment" };
    var commentId = Guid.NewGuid();

_mediatorMock.Setup(m => m.Send(
       It.IsAny<CreateCommentCommand>(),
      It.IsAny<CancellationToken>()))
     .ReturnsAsync(commentId);

      // Act
        var actionResult = await controller.Create(_testPostId, _testUserId, command);

        // Assert
  var createdResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
        Assert.Equal(commentId, createdResult.Value);
  }
}
