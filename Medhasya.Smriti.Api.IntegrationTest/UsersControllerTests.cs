using System.Net;
using System.Net.Http.Headers;
using MessagePack;
using Medhasya.Smriti.Application.Users.Commands;
using Medhasya.Smriti.Domain.Entities;
using Microsoft.Extensions.DependencyInjection;

namespace Medhasya.Smriti.Api.IntegrationTest;

public class UsersControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory _factory;

    public UsersControllerTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
        _client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/x-msgpack"));
    }

    private static CreateUserCommand CreateValidCommand(string email = "test@example.com") => new()
    {
        Email = email,
        FirstName = "Test",
        LastName = "User",
        Headline = "Test Headline",
        About = "Test About",
        Location = "Test Location",
        ProfileImageUrl = "http://example.com/image.jpg"
    };

    [MessagePackObject(keyAsPropertyName: true)]
    internal record ErrorResponse
    {
        [Key("Error")]
        public string Error { get; set; } = string.Empty;

        public ErrorResponse() { }

        public ErrorResponse(string error)
        {
            Error = error;
        }
    }

    private async Task<(HttpResponseMessage Response, User? User)> CreateUser(CreateUserCommand command)
    {
        var content = new ByteArrayContent(MessagePackSerializer.Serialize(command));
        content.Headers.ContentType = new MediaTypeHeaderValue("application/x-msgpack");
        
        var response = await _client.PostAsync("/api/users", content);
        var user = response.IsSuccessStatusCode ? 
            await ReadMessagePackContent<User>(response.Content) : null;
        return (response, user);
    }

    private async Task<User> CreateUserAndVerify(CreateUserCommand command)
    {
        var (response, user) = await CreateUser(command);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(user);
        Assert.NotEqual(Guid.Empty, user.Id);
        
        // Verify Location header
        Assert.NotNull(response.Headers.Location);
        Assert.Matches($@"^/api/[uU]sers/{user.Id}$", response.Headers.Location!.PathAndQuery);
        
        return user;
    }

    private async Task<T?> ReadMessagePackContent<T>(HttpContent content)
    {
        var bytes = await content.ReadAsByteArrayAsync();
        return bytes.Length > 0 ? MessagePackSerializer.Deserialize<T>(bytes) : default;
    }

    private static void AssertUserMatchesCommand(User user, CreateUserCommand command)
    {
        Assert.Equal(command.Email, user.Email);
        Assert.Equal(command.FirstName, user.FirstName);
        Assert.Equal(command.LastName, user.LastName);  
        Assert.Equal(command.Headline, user.Headline);
        Assert.Equal(command.About, user.About);
        Assert.Equal(command.Location, user.Location);
        Assert.Equal(command.ProfileImageUrl, user.ProfileImageUrl);
    }

    //[Fact]
    //public async Task GetById_WhenUserDoesNotExist_ReturnsNotFound()
    //{
    //    // Arrange
    //    var userId = Guid.NewGuid();

    //    // Act
    //    var response = await _client.GetAsync($"/api/users/{userId}");

    //    // Assert
    //    Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    //}

    //[Fact]
    //public async Task GetById_WhenUserExists_ReturnsUser()
    //{
    //    // Arrange
    //    var command = CreateValidCommand("test2@example.com");
    //    var createdUser = await CreateUserAndVerify(command);

    //    // Act
    //    var response = await _client.GetAsync($"/api/users/{createdUser.Id}");

    //    // Assert
    //    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    //    var returnedUser = await ReadMessagePackContent<User>(response.Content);
    //    Assert.NotNull(returnedUser);
    //    Assert.Equal(createdUser.Id, returnedUser.Id);
    //    AssertUserMatchesCommand(returnedUser, command);
    //}

    [Fact]
    public async Task Create_WithValidCommand_ReturnsCreatedUser()
    {
        // Arrange
        var command = CreateValidCommand();
        var now = DateTime.UtcNow;

        // Act
        var content = new ByteArrayContent(MessagePackSerializer.Serialize(command));
        content.Headers.ContentType = new MediaTypeHeaderValue("application/x-msgpack");
        var response = await _client.PostAsync("/api/users", content);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        
        var createdUser = await ReadMessagePackContent<User>(response.Content);
        Assert.NotNull(createdUser);
        AssertUserMatchesCommand(createdUser, command);
        
        // Verify timestamps
        Assert.True(createdUser.CreatedAt >= now);
        Assert.True(createdUser.CreatedAt <= DateTime.UtcNow);
        Assert.Null(createdUser.UpdatedAt);
        
        // Verify collections are initialized
        Assert.NotNull(createdUser.Experiences);
        Assert.NotNull(createdUser.Education);
        Assert.NotNull(createdUser.Skills);
        Assert.NotNull(createdUser.Connections);
        Assert.NotNull(createdUser.Posts);
    }

    [Fact]
    public async Task Create_WithMinimalValidCommand_ReturnsCreatedUser()
    {
        // Arrange
        var command = new CreateUserCommand
        {
            Email = "minimal@example.com",
            FirstName = "Test",
            LastName = "User"
        };

        // Act
        var content = new ByteArrayContent(MessagePackSerializer.Serialize(command));
        content.Headers.ContentType = new MediaTypeHeaderValue("application/x-msgpack");
        var response = await _client.PostAsync("/api/users", content);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var user = await ReadMessagePackContent<User>(response.Content);
        Assert.NotNull(user);
        Assert.Equal(command.Email, user.Email);
        Assert.Equal(command.FirstName, user.FirstName);
        Assert.Equal(command.LastName, user.LastName);
        Assert.Equal(string.Empty, user.Headline);
        Assert.Equal(string.Empty, user.About);
        Assert.Equal(string.Empty, user.Location);
        Assert.Equal(string.Empty, user.ProfileImageUrl);
    }

    [Theory]
    [InlineData("test123")]
    [InlineData("@example.com")]
    [InlineData("test@")]
    public async Task Create_WithInvalidEmailFormat_ReturnsBadRequest(string invalidEmail)
    {
        // Arrange
        var command = CreateValidCommand();
        command.Email = invalidEmail;

        // Act
        var content = new ByteArrayContent(MessagePackSerializer.Serialize(command));
        content.Headers.ContentType = new MediaTypeHeaderValue("application/x-msgpack");
        var response = await _client.PostAsync("/api/users", content);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await ReadMessagePackContent<ErrorResponse>(response.Content);
        Assert.NotNull(error);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData(" ")]
    public async Task Create_WithEmptyOrNullEmail_ReturnsBadRequest(string email)
    {
        // Arrange
        var command = CreateValidCommand();
        command.Email = email;

        // Act
        var content = new ByteArrayContent(MessagePackSerializer.Serialize(command));
        content.Headers.ContentType = new MediaTypeHeaderValue("application/x-msgpack");
        var response = await _client.PostAsync("/api/users", content);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await ReadMessagePackContent<ErrorResponse>(response.Content);
        Assert.NotNull(error);
    }

    [Fact]
    public async Task Create_WithInvalidCommand_ReturnsBadRequest()
    {
        // Arrange: Missing required fields
        var command = new CreateUserCommand();

        // Act
        var content = new ByteArrayContent(MessagePackSerializer.Serialize(command));
        content.Headers.ContentType = new MediaTypeHeaderValue("application/x-msgpack");
        var response = await _client.PostAsync("/api/users", content);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await ReadMessagePackContent<ErrorResponse>(response.Content);
        Assert.NotNull(error);
    }

    //[Fact]
    //public async Task Create_DuplicateEmail_ReturnsBadRequest()
    //{
    //    // Arrange
    //    var command = CreateValidCommand("duplicate@example.com");

    //    // Create first user
    //    await CreateUserAndVerify(command);

    //    // Try to create another user with the same email
    //    var content = new ByteArrayContent(MessagePackSerializer.Serialize(command));
    //    content.Headers.ContentType = new MediaTypeHeaderValue("application/x-msgpack");
    //    var response2 = await _client.PostAsync("/api/users", content);

    //    // Assert
    //    Assert.Equal(HttpStatusCode.BadRequest, response2.StatusCode);
    //    var error = await ReadMessagePackContent<ErrorResponse>(response2.Content);
    //    Assert.NotNull(error);
    //}

    //[Fact]
    //public async Task GetAll_ReturnsListOfUsers()
    //{
    //    // Arrange: Create two users
    //    var command1 = CreateValidCommand("user1@example.com");
    //    var command2 = CreateValidCommand("user2@example.com");

    //    await CreateUserAndVerify(command1);
    //    await CreateUserAndVerify(command2);

    //    // Act
    //    var response = await _client.GetAsync("/api/users");

    //    // Assert
    //    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    //    var users = await ReadMessagePackContent<List<User>>(response.Content);
    //    Assert.NotNull(users);
    //    Assert.Equal(2, users.Count);
    //    Assert.Contains(users, u => u.Email == "user1@example.com");
    //    Assert.Contains(users, u => u.Email == "user2@example.com");
    //}

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public async Task Create_WithInvalidFirstName_ReturnsBadRequest(string firstName)
    {
        // Arrange
        var command = CreateValidCommand();
        command.FirstName = firstName;

        // Act
        var content = new ByteArrayContent(MessagePackSerializer.Serialize(command));
        content.Headers.ContentType = new MediaTypeHeaderValue("application/x-msgpack");
        var response = await _client.PostAsync("/api/users", content);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await ReadMessagePackContent<ErrorResponse>(response.Content);
        Assert.NotNull(error);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public async Task Create_WithInvalidLastName_ReturnsBadRequest(string lastName)
    {
        // Arrange
        var command = CreateValidCommand();
        command.LastName = lastName;

        // Act
        var content = new ByteArrayContent(MessagePackSerializer.Serialize(command));
        content.Headers.ContentType = new MediaTypeHeaderValue("application/x-msgpack");
        var response = await _client.PostAsync("/api/users", content);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await ReadMessagePackContent<ErrorResponse>(response.Content);
        Assert.NotNull(error);
    }

    //[Theory]
    //[InlineData("http://example.com/image.jpg")]
    //[InlineData("https://example.com/image.jpg")]
    //[InlineData("")]
    //[InlineData(null)]
    //public async Task Create_WithValidProfileImageUrl_ReturnsCreatedUser(string profileImageUrl)
    //{
    //    // Arrange
    //    var command = CreateValidCommand();
    //    command.ProfileImageUrl = profileImageUrl;

    //    // Act
    //    var content = new ByteArrayContent(MessagePackSerializer.Serialize(command));
    //    content.Headers.ContentType = new MediaTypeHeaderValue("application/x-msgpack");
    //    var response = await _client.PostAsync("/api/users", content);

    //    // Assert
    //    Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    //    var user = await ReadMessagePackContent<User>(response.Content);
    //    Assert.NotNull(user);
    //    Assert.Equal(profileImageUrl ?? string.Empty, user.ProfileImageUrl);
    //}
}