using System.Net;
using System.Net.Http.Json;
using Xunit;
using Medhasya.Smriti.Application.Posts.Commands;
using Medhasya.Smriti.Application.Posts.Models;
using Medhasya.Smriti.Domain.Entities;

namespace Medhasya.Smriti.Api.IntegrationTest;

[Collection("Integration Tests")]
public class PostsControllerTests : IntegrationTestBase
{
    private readonly Guid _userId;
    private readonly string _userEmail;

    public PostsControllerTests(IntegrationTestFixture fixture)
        : base(fixture)
    {
        // Clean up before each test
        DbContext.Posts.RemoveRange(DbContext.Posts);
        DbContext.Users.RemoveRange(DbContext.Users);
        DbContext.SaveChanges();

        _userId = Guid.NewGuid();
        _userEmail = $"{_userId}@test.com";

        // Add test user to database
        DbContext.Users.Add(new User
        {
            Id = _userId,
            Email = _userEmail,
            FirstName = "Test",
            LastName = "User",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        DbContext.SaveChanges();
    }

    [Fact]
    public async Task Create_Post_Returns_Created_And_Can_Be_Retrieved()
    {
        // Arrange
        await AuthenticateAsync(_userId, _userEmail);
        var command = new CreatePostCommand
        {
            Content = "Test post content",
            MediaUrl = "https://example.com/image.jpg"
        };

        // Act - Create
        var createResponse = await Client.PostAsJsonAsync("/api/posts", command);

        // Assert - Create
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var postId = await createResponse.Content.ReadFromJsonAsync<Guid>();
        Assert.NotEqual(Guid.Empty, postId);

        // Act - Get
        var getResponse = await Client.GetAsync($"/api/posts/{postId}");

        // Assert - Get
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        var post = await getResponse.Content.ReadFromJsonAsync<PostDto>();
        Assert.NotNull(post);
        Assert.Equal(command.Content, post.Content);
        Assert.Equal(command.MediaUrl, post.MediaUrl);
        Assert.Equal(_userId, post.UserId);
    }

    [Fact]
    public async Task Update_Post_Returns_NoContent_And_Changes_Are_Reflected()
    {
        // Arrange
        await AuthenticateAsync(_userId, _userEmail);
        var createCommand = new CreatePostCommand
        {
            Content = "Initial content",
            MediaUrl = "https://example.com/image.jpg"
        };
        var createResponse = await Client.PostAsJsonAsync("/api/posts", createCommand);
        var postId = await createResponse.Content.ReadFromJsonAsync<Guid>();

        var updateCommand = new UpdatePostCommand
        {
            Content = "Updated content",
            MediaUrl = "https://example.com/updated.jpg"
        };

        // Act
        var updateResponse = await Client.PutAsJsonAsync($"/api/posts/{postId}", updateCommand);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, updateResponse.StatusCode);

        // Verify changes
        var getResponse = await Client.GetAsync($"/api/posts/{postId}");
        var updatedPost = await getResponse.Content.ReadFromJsonAsync<PostDto>();
        Assert.NotNull(updatedPost);
        Assert.Equal(updateCommand.Content, updatedPost.Content);
        Assert.Equal(updateCommand.MediaUrl, updatedPost.MediaUrl);
    }

    [Fact]
    public async Task Delete_Post_Returns_NoContent_And_Post_Cannot_Be_Retrieved()
    {
        // Arrange
        await AuthenticateAsync(_userId, _userEmail);
        var command = new CreatePostCommand { Content = "Post to delete" };
        var createResponse = await Client.PostAsJsonAsync("/api/posts", command);
        var postId = await createResponse.Content.ReadFromJsonAsync<Guid>();

        // Act
        var deleteResponse = await Client.DeleteAsync($"/api/posts/{postId}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        // Verify post is deleted
        var getResponse = await Client.GetAsync($"/api/posts/{postId}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task Get_Feed_Returns_Posts_In_Correct_Order()
    {
        // Arrange
        await AuthenticateAsync(_userId, _userEmail);
        var posts = new[]
        {
            new CreatePostCommand { Content = "Post 1" },
            new CreatePostCommand { Content = "Post 2" },
            new CreatePostCommand { Content = "Post 3" }
        };

        foreach (var post in posts)
        {
            await Client.PostAsJsonAsync("/api/posts", post);
            await Task.Delay(100); // Ensure different timestamps
        }

        // Act
        var response = await Client.GetAsync("/api/posts/feed");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var feed = await response.Content.ReadFromJsonAsync<List<PostDto>>();
        Assert.NotNull(feed);
        Assert.Equal(3, feed.Count);

        // Verify posts are in reverse chronological order
        for (int i = 1; i < feed.Count; i++)
        {
            Assert.True(feed[i - 1].CreatedAt > feed[i].CreatedAt);
        }
    }

    [Fact]
    public async Task Update_Post_By_Different_User_Returns_Forbidden()
    {
        // Arrange
        // Create post as first user
        await AuthenticateAsync(_userId, _userEmail);
        var createCommand = new CreatePostCommand { Content = "Original content" };
        var createResponse = await Client.PostAsJsonAsync("/api/posts", createCommand);
        var postId = await createResponse.Content.ReadFromJsonAsync<Guid>();

        // Try to update as second user
        var otherUserId = Guid.NewGuid();
        var otherUserEmail = $"{otherUserId}@test.com";
        await AuthenticateAsync(otherUserId, otherUserEmail);
        var updateCommand = new UpdatePostCommand { Content = "Attempted update" };

        // Act
        var updateResponse = await Client.PutAsJsonAsync($"/api/posts/{postId}", updateCommand);

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, updateResponse.StatusCode);

        // Verify content hasn't changed
        await AuthenticateAsync(_userId, _userEmail);
        var getResponse = await Client.GetAsync($"/api/posts/{postId}");
        var post = await getResponse.Content.ReadFromJsonAsync<PostDto>();
        Assert.NotNull(post);
        Assert.Equal(createCommand.Content, post.Content);
    }

    [Fact]
    public async Task Create_Post_With_Empty_Content_Returns_BadRequest()
    {
        // Arrange
        await AuthenticateAsync(_userId, _userEmail);
        var command = new CreatePostCommand { Content = "" };

        // Act
        var response = await Client.PostAsJsonAsync("/api/posts", command);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Update_Post_With_Empty_Content_Returns_BadRequest()
    {
        // Arrange
        await AuthenticateAsync(_userId, _userEmail);
        var createCommand = new CreatePostCommand { Content = "Original content" };
        var createResponse = await Client.PostAsJsonAsync("/api/posts", createCommand);
        var postId = await createResponse.Content.ReadFromJsonAsync<Guid>();

        var updateCommand = new UpdatePostCommand { Content = "" };

        // Act
        var updateResponse = await Client.PutAsJsonAsync($"/api/posts/{postId}", updateCommand);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, updateResponse.StatusCode);
    }

    [Fact]
    public async Task Delete_Post_By_Different_User_Returns_Forbidden()
    {
        // Arrange
        // Create post as first user
        await AuthenticateAsync(_userId, _userEmail);
        var command = new CreatePostCommand { Content = "Post to protect" };
        var createResponse = await Client.PostAsJsonAsync("/api/posts", command);
        var postId = await createResponse.Content.ReadFromJsonAsync<Guid>();

        // Try to delete as second user
        var otherUserId = Guid.NewGuid();
        var otherUserEmail = $"{otherUserId}@test.com";
        await AuthenticateAsync(otherUserId, otherUserEmail);

        // Act
        var deleteResponse = await Client.DeleteAsync($"/api/posts/{postId}");

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, deleteResponse.StatusCode);

        // Verify post still exists
        await AuthenticateAsync(_userId, _userEmail);
        var getResponse = await Client.GetAsync($"/api/posts/{postId}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
    }
}