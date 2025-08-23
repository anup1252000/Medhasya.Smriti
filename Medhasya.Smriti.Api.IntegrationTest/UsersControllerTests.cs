using Medhasya.Smriti.Application.Users.Commands;
using Medhasya.Smriti.Domain.Entities;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Xunit;

namespace Medhasya.Smriti.Api.IntegrationTest;

public class UsersControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory _factory;

    public UsersControllerTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });

        // Set default headers for JSON
        _client.DefaultRequestHeaders.Accept.Clear();
        _client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    [Fact]
    public async Task Create_WithValidCommand_ReturnsCreatedUser()
    {
        // Arrange
        var command = new CreateUserCommand
        {
            Email = "test@example.com",
            FirstName = "Test",
            LastName = "User",
            Headline = "Test Headline",
            About = "Test About",
            Location = "Test Location"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/Users", command);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        
        var user = await response.Content.ReadFromJsonAsync<User>();
        Assert.NotNull(user);
        Assert.Equal(command.Email, user.Email);
        Assert.Equal(command.FirstName, user.FirstName);
        Assert.NotEqual(Guid.Empty, user.Id);
        Assert.NotNull(user.CreatedAt);
        Assert.True(user.CreatedAt <= DateTime.UtcNow);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public async Task Create_WithInvalidEmail_ReturnsBadRequest(string email)
    {
        // Arrange
        var command = new CreateUserCommand
        {
            Email = email,
            FirstName = "Test",
            LastName = "User"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/Users", command);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData("test123")]
    [InlineData("@example.com")]
    [InlineData("test@")]
    public async Task Create_WithMalformedEmail_ReturnsBadRequest(string email)
    {
        // Arrange
        var command = new CreateUserCommand
        {
            Email = email,
            FirstName = "Test",
            LastName = "User"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/Users", command);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Create_WithDuplicateEmail_ReturnsBadRequest()
    {
        // Arrange
        var command = new CreateUserCommand
        {
            Email = "duplicate@example.com",
            FirstName = "First",
            LastName = "User"
        };

        // Create first user
        var firstResponse = await _client.PostAsJsonAsync("/api/Users", command);
        Assert.Equal(HttpStatusCode.Created, firstResponse.StatusCode);

        // Try to create second user with same email
        var secondResponse = await _client.PostAsJsonAsync("/api/Users", command);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, secondResponse.StatusCode);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public async Task Create_WithInvalidFirstName_ReturnsBadRequest(string firstName)
    {
        // Arrange
        var command = new CreateUserCommand
        {
            Email = "test@example.com",
            FirstName = firstName,
            LastName = "User"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/Users", command);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public async Task Create_WithInvalidLastName_ReturnsBadRequest(string lastName)
    {
        // Arrange
        var command = new CreateUserCommand
        {
            Email = "test@example.com",
            FirstName = "Test",
            LastName = lastName
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/Users", command);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetById_WithExistingUser_ReturnsUser()
    {
        // Arrange
        var createCommand = new CreateUserCommand
        {
            Email = "get@example.com",
            FirstName = "Get",
            LastName = "User"
        };
        var createResponse = await _client.PostAsJsonAsync("/api/Users", createCommand);
        var createdUser = await createResponse.Content.ReadFromJsonAsync<User>();
        Assert.NotNull(createdUser);

        // Act
        var response = await _client.GetAsync($"/api/Users/{createdUser.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        
        var user = await response.Content.ReadFromJsonAsync<User>();
        Assert.NotNull(user);
        Assert.Equal(createdUser.Id, user.Id);
        Assert.Equal(createCommand.Email, user.Email);
    }

    [Fact]
    public async Task GetById_WithNonExistingUser_ReturnsNotFound()
    {
        // Act
        var response = await _client.GetAsync($"/api/Users/{Guid.NewGuid()}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetById_WithInvalidGuid_ReturnsBadRequest()
    {
        // Act
        var response = await _client.GetAsync("/api/Users/not-a-guid");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Update_WithValidCommand_ReturnsUpdatedUser()
    {
        // Arrange
        var createCommand = new CreateUserCommand
        {
            Email = "update@example.com",
            FirstName = "Update",
            LastName = "User"
        };
        var createResponse = await _client.PostAsJsonAsync("/api/Users", createCommand);
        var createdUser = await createResponse.Content.ReadFromJsonAsync<User>();
        Assert.NotNull(createdUser);

        var updateCommand = new UpdateUserCommand
        {
            Id = createdUser.Id,
            Email = "updated@example.com",
            FirstName = "Updated",
            LastName = "User",
            Headline = "Updated Headline",
            About = "Updated About",
            Location = "Updated Location"
        };

        // Act
        var response = await _client.PutAsJsonAsync($"/api/Users/{createdUser.Id}", updateCommand);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        
        var updatedUser = await response.Content.ReadFromJsonAsync<User>();
        Assert.NotNull(updatedUser);
        Assert.Equal(updateCommand.Email, updatedUser.Email);
        Assert.Equal(updateCommand.FirstName, updatedUser.FirstName);
        Assert.Equal(updateCommand.Headline, updatedUser.Headline);
        Assert.NotNull(updatedUser.UpdatedAt);
        Assert.True(updatedUser.UpdatedAt > updatedUser.CreatedAt);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public async Task Update_WithInvalidEmail_ReturnsBadRequest(string email)
    {
        // Arrange
        var createCommand = new CreateUserCommand
        {
            Email = "test@example.com",
            FirstName = "Test",
            LastName = "User"
        };
        var createResponse = await _client.PostAsJsonAsync("/api/Users", createCommand);
        var createdUser = await createResponse.Content.ReadFromJsonAsync<User>();
        Assert.NotNull(createdUser);

        var updateCommand = new UpdateUserCommand
        {
            Id = createdUser.Id,
            Email = email,
            FirstName = "Updated",
            LastName = "User"
        };

        // Act
        var response = await _client.PutAsJsonAsync($"/api/Users/{createdUser.Id}", updateCommand);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Update_WithNonExistingUser_ReturnsNotFound()
    {
        // Arrange
        var command = new UpdateUserCommand
        {
            Id = Guid.NewGuid(),
            Email = "nonexisting@example.com",
            FirstName = "Non",
            LastName = "Existing"
        };

        // Act
        var response = await _client.PutAsJsonAsync($"/api/Users/{command.Id}", command);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Update_WithMismatchedIds_ReturnsBadRequest()
    {
        // Arrange
        var command = new UpdateUserCommand
        {
            Id = Guid.NewGuid(),
            Email = "mismatch@example.com",
            FirstName = "Mismatch",
            LastName = "User"
        };

        // Act
        var response = await _client.PutAsJsonAsync($"/api/Users/{Guid.NewGuid()}", command);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Update_WithDuplicateEmail_ReturnsBadRequest()
    {
        // Arrange - Create first user
        var firstUser = new CreateUserCommand
        {
            Email = "first@example.com",
            FirstName = "First",
            LastName = "User"
        };
        var firstResponse = await _client.PostAsJsonAsync("/api/Users", firstUser);
        Assert.Equal(HttpStatusCode.Created, firstResponse.StatusCode);

        // Create second user
        var secondUser = new CreateUserCommand
        {
            Email = "second@example.com",
            FirstName = "Second",
            LastName = "User"
        };
        var secondResponse = await _client.PostAsJsonAsync("/api/Users", secondUser);
        var createdSecondUser = await secondResponse.Content.ReadFromJsonAsync<User>();
        Assert.NotNull(createdSecondUser);

        // Try to update second user with first user's email
        var updateCommand = new UpdateUserCommand
        {
            Id = createdSecondUser.Id,
            Email = "first@example.com", // Duplicate email
            FirstName = "Second",
            LastName = "User"
        };

        // Act
        var response = await _client.PutAsJsonAsync($"/api/Users/{createdSecondUser.Id}", updateCommand);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public async Task Update_WithInvalidFirstName_ReturnsBadRequest(string firstName)
    {
        // Arrange
        var createCommand = new CreateUserCommand
        {
            Email = "test@example.com",
            FirstName = "Test",
            LastName = "User"
        };
        var createResponse = await _client.PostAsJsonAsync("/api/Users", createCommand);
        var createdUser = await createResponse.Content.ReadFromJsonAsync<User>();
        Assert.NotNull(createdUser);

        var updateCommand = new UpdateUserCommand
        {
            Id = createdUser.Id,
            Email = "test@example.com",
            FirstName = firstName,
            LastName = "User"
        };

        // Act
        var response = await _client.PutAsJsonAsync($"/api/Users/{createdUser.Id}", updateCommand);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public async Task Update_WithInvalidLastName_ReturnsBadRequest(string lastName)
    {
        // Arrange
        var createCommand = new CreateUserCommand
        {
            Email = "test@example.com",
            FirstName = "Test",
            LastName = "User"
        };
        var createResponse = await _client.PostAsJsonAsync("/api/Users", createCommand);
        var createdUser = await createResponse.Content.ReadFromJsonAsync<User>();
        Assert.NotNull(createdUser);

        var updateCommand = new UpdateUserCommand
        {
            Id = createdUser.Id,
            Email = "test@example.com",
            FirstName = "Test",
            LastName = lastName
        };

        // Act
        var response = await _client.PutAsJsonAsync($"/api/Users/{createdUser.Id}", updateCommand);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Update_WithInvalidGuid_ReturnsBadRequest()
    {
        // Arrange
        var command = new UpdateUserCommand
        {
            Id = Guid.NewGuid(),
            Email = "test@example.com",
            FirstName = "Test",
            LastName = "User"
        };

        // Act
        var response = await _client.PutAsJsonAsync("/api/Users/not-a-guid", command);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}