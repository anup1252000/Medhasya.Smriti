using System.Net;
using System.Net.Http.Json;
using Medhasya.Smriti.Application.Users.Commands;
using Medhasya.Smriti.Domain.Entities;
using Xunit;

namespace Medhasya.Smriti.Api.IntegrationTest;

public class UsersControllerTests : IntegrationTestBase, IAsyncLifetime
{
    public Task InitializeAsync()
    {
        return ResetDatabaseAsync();
    }

    public Task DisposeAsync()
    {
        return Task.CompletedTask;
    }

    [Fact]
    public async Task GetById_WithNonExistingUser_ReturnsNotFound()
    {
        // Arrange
        var userId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"/api/users/{userId}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public async Task Create_WithInvalidEmail_ReturnsUnprocessableEntity(string? email)
    {
        // Arrange
        var command = new CreateUserCommand
        {
            Email = email!,
            FirstName = "John",
            LastName = "Doe"
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/users", command);

        // Assert
        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
    }

    [Fact]
    public async Task Create_WithValidCommand_ReturnsCreatedUser()
    {
        // Arrange
        var command = new CreateUserCommand
        {
            Email = $"john.doe.{Guid.NewGuid()}@example.com",
            FirstName = "John",
            LastName = "Doe"
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/users", command);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var user = await response.Content.ReadFromJsonAsync<User>();
        Assert.NotNull(user);
        Assert.Equal(command.Email, user.Email);
        Assert.Equal(command.FirstName, user.FirstName);
        Assert.Equal(command.LastName, user.LastName);
    }

    //[Fact]
    //public async Task Create_WithDuplicateEmail_ReturnsBadRequest()
    //{
    //    // Arrange
    //    var command = new CreateUserCommand
    //    {
    //        Email = $"duplicate.{Guid.NewGuid()}@example.com",
    //        FirstName = "John",
    //        LastName = "Doe"
    //    };

    //    // First create
    //    var firstResponse = await Client.PostAsJsonAsync("/api/users", command);
    //    Assert.Equal(HttpStatusCode.Created, firstResponse.StatusCode);

    //    // Act
    //    var response = await Client.PostAsJsonAsync("/api/users", command);

    //    // Assert
    //    Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    //}

    [Fact]
    public async Task Update_WithValidCommand_ReturnsUpdatedUser()
    {
        // Arrange
        var email = $"john.doe.{Guid.NewGuid()}@example.com";
        var createCommand = new CreateUserCommand
        {
            Email = email,
            FirstName = "John",
            LastName = "Doe"
        };

        var createResponse = await Client.PostAsJsonAsync("/api/users", createCommand);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var createdUser = await createResponse.Content.ReadFromJsonAsync<User>();
        Assert.NotNull(createdUser);

        var updateCommand = new UpdateUserCommand
        {
            Id = createdUser.Id,
            Email = $"john.updated.{Guid.NewGuid()}@example.com",
            FirstName = "John",
            LastName = "Updated",
            Headline = "Updated Headline",
            About = "Updated About",
            Location = "Updated Location"
        };

        // Act
        var response = await Client.PutAsJsonAsync($"/api/users/{createdUser.Id}", updateCommand);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var updatedUser = await response.Content.ReadFromJsonAsync<User>();
        Assert.NotNull(updatedUser);
        Assert.Equal(updateCommand.Email, updatedUser.Email);
        Assert.Equal(updateCommand.FirstName, updatedUser.FirstName);
        Assert.Equal(updateCommand.LastName, updatedUser.LastName);
        Assert.Equal(updateCommand.Headline, updatedUser.Headline);
        Assert.Equal(updateCommand.About, updatedUser.About);
        Assert.Equal(updateCommand.Location, updatedUser.Location);
    }

    [Fact]
    public async Task Update_WithDuplicateEmail_ReturnsBadRequest()
    {
        // Arrange
        var firstUser = new CreateUserCommand
        {
            Email = $"first.{Guid.NewGuid()}@example.com",
            FirstName = "First",
            LastName = "User"
        };

        // Create first user
        var firstResponse = await Client.PostAsJsonAsync("/api/users", firstUser);
        Assert.Equal(HttpStatusCode.Created, firstResponse.StatusCode);
        var firstCreatedUser = await firstResponse.Content.ReadFromJsonAsync<User>();
        Assert.NotNull(firstCreatedUser);

        // Create second user
        var secondUser = new CreateUserCommand
        {
            Email = $"second.{Guid.NewGuid()}@example.com",
            FirstName = "Second",
            LastName = "User"
        };

        var secondResponse = await Client.PostAsJsonAsync("/api/users", secondUser);
        Assert.Equal(HttpStatusCode.Created, secondResponse.StatusCode);
        var secondCreatedUser = await secondResponse.Content.ReadFromJsonAsync<User>();
        Assert.NotNull(secondCreatedUser);

        // Try to update second user with first user's email
        var updateCommand = new UpdateUserCommand
        {
            Id = secondCreatedUser.Id,
            Email = firstCreatedUser.Email,
            FirstName = secondCreatedUser.FirstName,
            LastName = secondCreatedUser.LastName
        };

        // Act
        var response = await Client.PutAsJsonAsync($"/api/users/{secondCreatedUser.Id}", updateCommand);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Update_WithMismatchedIds_ReturnsBadRequest()
    {
        // Arrange
        var createCommand = new CreateUserCommand
        {
            Email = $"john.doe.{Guid.NewGuid()}@example.com",
            FirstName = "John",
            LastName = "Doe"
        };

        var createResponse = await Client.PostAsJsonAsync("/api/users", createCommand);
        var createdUser = await createResponse.Content.ReadFromJsonAsync<User>();
        Assert.NotNull(createdUser);

        var differentId = Guid.NewGuid();
        var updateCommand = new UpdateUserCommand
        {
            Id = differentId,
            Email = createCommand.Email,
            FirstName = createCommand.FirstName,
            LastName = createCommand.LastName
        };

        // Act
        var response = await Client.PutAsJsonAsync($"/api/users/{createdUser.Id}", updateCommand);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}