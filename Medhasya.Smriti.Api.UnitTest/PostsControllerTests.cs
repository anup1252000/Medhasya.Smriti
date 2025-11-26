using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using MediatR;
using Medhasya.Smriti.Api.Controllers;
using Medhasya.Smriti.Application.Posts.Commands;
using Medhasya.Smriti.Application.Posts.Models;
using Medhasya.Smriti.Application.Posts.Queries;

namespace Medhasya.Smriti.Api.UnitTest;

public class PostsControllerTests
{
    private readonly Mock<IMediator> _mediatorMock;
    private readonly Mock<IHttpContextAccessor> _httpContextAccessorMock;
    private readonly PostsController _controller;
    private readonly Guid _currentUserId;

    public PostsControllerTests()
    {
        _mediatorMock = new Mock<IMediator>();
        _httpContextAccessorMock = new Mock<IHttpContextAccessor>();
        _currentUserId = Guid.NewGuid();

        // Setup ClaimsPrincipal
        var claims = new List<Claim>
        {
            new Claim("sub", _currentUserId.ToString()),
            new Claim("http://schemas.microsoft.com/identity/claims/objectidentifier", _currentUserId.ToString()),
            new Claim(ClaimTypes.NameIdentifier, _currentUserId.ToString())
        };
        var identity = new ClaimsIdentity(claims);
        var principal = new ClaimsPrincipal(identity);

        var httpContext = new DefaultHttpContext { User = principal };
        _httpContextAccessorMock.Setup(x => x.HttpContext).Returns(httpContext);

        _controller = new PostsController(_mediatorMock.Object, _httpContextAccessorMock.Object);

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = httpContext
        };
    }

    [Fact]
    public async Task GetById_ReturnsOkResult_WithPost()
    {
        // Arrange
        var postId = Guid.NewGuid();
        var post = new PostDto { Id = postId, UserId = _currentUserId };
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetPostByIdQuery>(), default))
            .ReturnsAsync(post);

        // Act
        var result = await _controller.GetById(postId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedPost = Assert.IsType<PostDto>(okResult.Value);
        Assert.Equal(postId, returnedPost.Id);
    }

    [Fact]
    public async Task GetFeed_ReturnsOkResult_WithPosts()
    {
        // Arrange
        var posts = new List<PostDto> 
        { 
            new() { Id = Guid.NewGuid(), UserId = _currentUserId },
            new() { Id = Guid.NewGuid(), UserId = _currentUserId }
        };
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetUserFeedQuery>(), default))
            .ReturnsAsync(posts);

        // Act
        var result = await _controller.GetFeed();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedPosts = Assert.IsAssignableFrom<IReadOnlyList<PostDto>>(okResult.Value);
        Assert.Equal(2, returnedPosts.Count);
    }

    [Fact]
    public async Task Create_ReturnsCreatedAtAction_WithPostId()
    {
        // Arrange
        var command = new CreatePostCommand { Content = "Test post" };
        var postId = Guid.NewGuid();
        _mediatorMock.Setup(m => m.Send(It.IsAny<CreatePostCommand>(), default))
            .ReturnsAsync(postId);

        // Act
        var result = await _controller.Create(command);

        // Assert
        var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(PostsController.GetById), createdAtActionResult.ActionName);
        Assert.Equal(postId, createdAtActionResult.Value);
    }

    [Fact]
    public async Task Update_ReturnsNoContent_WhenSuccessful()
    {
        // Arrange
        var postId = Guid.NewGuid();
        var command = new UpdatePostCommand { Content = "Updated content" };
        _mediatorMock.Setup(m => m.Send(It.IsAny<UpdatePostCommand>(), default))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _controller.Update(postId, command);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Delete_ReturnsNoContent_WhenSuccessful()
    {
        // Arrange
        var postId = Guid.NewGuid();
        _mediatorMock.Setup(m => m.Send(It.IsAny<DeletePostCommand>(), default))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _controller.Delete(postId);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }
}