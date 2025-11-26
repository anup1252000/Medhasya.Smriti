using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using Medhasya.Smriti.Api.Controllers;
using Medhasya.Smriti.Application.Users.Commands;
using Medhasya.Smriti.Application.Users.Queries;
using Medhasya.Smriti.Domain.Entities;
using System.Security.Claims;

namespace Medhasya.Smriti.Api.UnitTest;

public class UsersControllerTests
{
    private readonly Mock<IMediator> _mediatorMock;
    private readonly Mock<IHttpContextAccessor> _httpContextAccessorMock;
    private readonly UsersController _controller;
    private readonly Guid _currentUserId;

    public UsersControllerTests()
    {
        _mediatorMock = new Mock<IMediator>();
        _httpContextAccessorMock = new Mock<IHttpContextAccessor>();
        _currentUserId = Guid.NewGuid();

        // Setup ClaimsPrincipal
        var claims = new List<Claim>
        {
            new Claim("sub", _currentUserId.ToString()),
            new Claim("http://schemas.microsoft.com/identity/claims/objectidentifier", _currentUserId.ToString()),
            new Claim(ClaimTypes.NameIdentifier, _currentUserId.ToString()),
            new Claim(ClaimTypes.Email, "test@example.com")
        };
        var identity = new ClaimsIdentity(claims);
        var principal = new ClaimsPrincipal(identity);

        var httpContext = new DefaultHttpContext { User = principal };
        _httpContextAccessorMock.Setup(x => x.HttpContext).Returns(httpContext);

        _controller = new UsersController(_mediatorMock.Object, _httpContextAccessorMock.Object);
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = httpContext
        };
    }

    [Fact]
    public async Task GetById_WhenUserExists_ReturnsOkResult()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = EntityFactory.CreateUser("test@example.com", "Test", "User");
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetUserByIdQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        // Act
        var result = await _controller.GetById(userId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedUser = Assert.IsType<User>(okResult.Value);
        Assert.Equal("test@example.com", returnedUser.Email);
    }

    [Fact]
    public async Task GetById_WhenUserDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var userId = Guid.NewGuid();
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetUserByIdQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _controller.GetById(userId);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task Create_WithValidCommand_ReturnsCreatedAtAction()
    {
        // Arrange
        var command = new CreateUserCommand
        {
            Email = "test@example.com",
            FirstName = "Test",
            LastName = "User"
        };
        var user = EntityFactory.CreateUser(command.Email, command.FirstName, command.LastName);
        _mediatorMock.Setup(m => m.Send(It.IsAny<CreateUserCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        // Act
        var result = await _controller.Create(command);

        // Assert
        var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(nameof(UsersController.GetById), createdAtActionResult.ActionName);
        var returnedUser = Assert.IsType<User>(createdAtActionResult.Value);
        Assert.Equal(command.Email, returnedUser.Email);
    }

    [Fact]
    public async Task Create_WithInvalidModel_ReturnsUnprocessableEntity()
    {
        // Arrange
        var command = new CreateUserCommand(); // Empty command
        _controller.ModelState.AddModelError("Email", "Required");

        // Act
        var result = await _controller.Create(command);

        // Assert
        Assert.IsType<UnprocessableEntityObjectResult>(result);
    }

    [Fact]
    public async Task Update_WithValidCommand_ReturnsOkResult()
    {
        // Arrange
        var userId = _currentUserId;
        var command = new UpdateUserCommand
        {
            Id = userId,
            Email = "test@example.com",
            FirstName = "Test",
            LastName = "User"
        };
        var user = EntityFactory.CreateUser(command.Email, command.FirstName, command.LastName);
        _mediatorMock.Setup(m => m.Send(It.IsAny<UpdateUserCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        // Act
        var result = await _controller.Update(userId, command);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedUser = Assert.IsType<User>(okResult.Value);
        Assert.Equal(command.Email, returnedUser.Email);
    }

    [Fact]
    public async Task Update_WithMismatchedIds_ReturnsBadRequest()
    {
        // Arrange
        // When trying to update a different user ID (different from authenticated user)
        var userId = _currentUserId;
        var differentUserId = Guid.NewGuid();
        var command = new UpdateUserCommand { Id = differentUserId };

        // Act
        // Note: First check is authorization (cannot update other user's profile)
        var result = await _controller.Update(differentUserId, command);

        // Assert
        // Should return Forbid when trying to update someone else's profile
        Assert.IsType<ForbidResult>(result);
    }

    [Fact]
    public async Task Update_WhenUserNotFound_ReturnsNotFound()
    {
        // Arrange
        var userId = _currentUserId;
        var command = new UpdateUserCommand { Id = userId };
        _mediatorMock.Setup(m => m.Send(It.IsAny<UpdateUserCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new KeyNotFoundException());

        // Act
        var result = await _controller.Update(userId, command);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task Update_WithInvalidModel_ReturnsUnprocessableEntity()
    {
        // Arrange
        var userId = _currentUserId;
        var command = new UpdateUserCommand { Id = userId };
        _controller.ModelState.AddModelError("Email", "Required");

        // Act
        var result = await _controller.Update(userId, command);

        // Assert
        Assert.IsType<UnprocessableEntityObjectResult>(result);
    }
}
