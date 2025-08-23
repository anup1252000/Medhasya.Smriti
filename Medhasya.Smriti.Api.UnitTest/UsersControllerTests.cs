using Medhasya.Smriti.Api.Controllers;
using Medhasya.Smriti.Application.Users.Commands;
using Medhasya.Smriti.Application.Users.Queries;
using Medhasya.Smriti.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Medhasya.Smriti.Api.UnitTest
{
    public class UsersControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly UsersController _controller;

        public UsersControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _controller = new UsersController(_mediatorMock.Object);
        }

        [Fact]
        public async Task GetById_WhenUserExists_ReturnsOkWithUser()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var expectedUser = new User
            {
                Id = userId,
                Email = "test@example.com",
                FirstName = "Test",
                LastName = "User"
            };

            _mediatorMock.Setup(m => m.Send(
                It.Is<GetUserByIdQuery>(q => q.Id == userId),
                It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedUser);

            // Act
            var result = await _controller.GetById(userId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedUser = Assert.IsType<User>(okResult.Value);
            Assert.Equal(expectedUser.Id, returnedUser.Id);
            Assert.Equal(expectedUser.Email, returnedUser.Email);
            Assert.Equal(expectedUser.FirstName, returnedUser.FirstName);
            Assert.Equal(expectedUser.LastName, returnedUser.LastName);
        }

        [Fact]
        public async Task GetById_WhenUserDoesNotExist_ReturnsNotFound()
        {
            // Arrange
            var userId = Guid.NewGuid();
            _mediatorMock.Setup(m => m.Send(
                It.Is<GetUserByIdQuery>(q => q.Id == userId),
                It.IsAny<CancellationToken>()))
                .ReturnsAsync((User?)null);

            // Act
            var result = await _controller.GetById(userId);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Create_WithValidCommand_ReturnsCreatedAtActionWithUser()
        {
            // Arrange
            var command = new CreateUserCommand
            {
                Email = "test@example.com",
                FirstName = "Test",
                LastName = "User",
                Headline = "Test Headline",
                About = "Test About",
                Location = "Test Location",
                ProfileImageUrl = "http://example.com/image.jpg"
            };

            var createdUser = new User
            {
                Id = Guid.NewGuid(),
                Email = command.Email,
                FirstName = command.FirstName,
                LastName = command.LastName,
                Headline = command.Headline,
                About = command.About,
                Location = command.Location,
                ProfileImageUrl = command.ProfileImageUrl
            };

            _mediatorMock.Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(createdUser);

            // Act
            var result = await _controller.Create(command);

            // Assert
            var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal(nameof(UsersController.GetById), createdAtActionResult.ActionName);
            Assert.NotNull(createdAtActionResult.RouteValues);
            Assert.Equal(createdUser.Id, createdAtActionResult.RouteValues["id"]);

            var returnedUser = Assert.IsType<User>(createdAtActionResult.Value);
            Assert.Equal(createdUser.Id, returnedUser.Id);
            Assert.Equal(command.Email, returnedUser.Email);
            Assert.Equal(command.FirstName, returnedUser.FirstName);
            Assert.Equal(command.LastName, returnedUser.LastName);
            Assert.Equal(command.Headline, returnedUser.Headline);
            Assert.Equal(command.About, returnedUser.About);
            Assert.Equal(command.Location, returnedUser.Location);
            Assert.Equal(command.ProfileImageUrl, returnedUser.ProfileImageUrl);
        }

        [Fact]
        public async Task Create_WhenMediatorThrows_ReturnsBadRequest()
        {
            // Arrange
            var command = new CreateUserCommand { Email = "test@example.com" };
            _mediatorMock.Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("Test error"));

            // Act
            var result = await _controller.Create(command);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }
    }
}
