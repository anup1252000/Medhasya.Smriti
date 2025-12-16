using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using Medhasya.Smriti.Api.Controllers;
using Medhasya.Smriti.Application.Users.Commands;
using Medhasya.Smriti.Application.Users.Queries;
using Medhasya.Smriti.Domain.Entities;

namespace Medhasya.Smriti.Api.UnitTest;

public class UsersControllerTests
{
    private readonly Mock<IMediator> _mediatorMock;
    private readonly UsersController _controller;
    private readonly Guid _testUserId;

    public UsersControllerTests()
    {
        _mediatorMock = new Mock<IMediator>();
        _controller = new UsersController(_mediatorMock.Object);
        _testUserId = Guid.NewGuid();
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
        var controller = new UsersController(_mediatorMock.Object);
        controller.ModelState.AddModelError("Email", "Required");

        // Act
        var result = await controller.Create(command);

        // Assert
        Assert.IsType<UnprocessableEntityObjectResult>(result);
    }

    [Fact]
    public async Task Update_WithValidCommand_ReturnsOkResult()
    {
        // Arrange
        var userId = _testUserId;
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
        var userId = _testUserId;
        var differentUserId = Guid.NewGuid();
        var command = new UpdateUserCommand { Id = differentUserId };

        // Act
        var result = await _controller.Update(userId, command);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Update_WhenUserNotFound_ReturnsNotFound()
    {
        // Arrange
        var userId = _testUserId;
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
        var userId = _testUserId;
        var command = new UpdateUserCommand { Id = userId };
        var controller = new UsersController(_mediatorMock.Object);
        controller.ModelState.AddModelError("Email", "Required");

        // Act
        var result = await controller.Update(userId, command);

        // Assert
        Assert.IsType<UnprocessableEntityObjectResult>(result);
    }
}
