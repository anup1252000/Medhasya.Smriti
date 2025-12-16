using System.Net;
using System.Net.Http.Json;
using Medhasya.Smriti.Api.IntegrationTest;
using Medhasya.Smriti.Domain.Entities;
using Xunit;

namespace Medhasya.Smriti.Api.IntegrationTest;

/// <summary>
/// Integration tests for the like functionality in the Posts API.
/// Tests the endpoints for liking, unliking, and checking like status on posts.
/// </summary>
public class PostLikeTests : IntegrationTestBase
{
    private readonly Guid _userId = Guid.NewGuid();
    private readonly Guid _otherUserId = Guid.NewGuid();

    /// <summary>
    /// Initializes a new instance of the PostLikeTests class.
    /// </summary>
    /// <param name="fixture">The integration test fixture.</param>
    public PostLikeTests(IntegrationTestFixture fixture) : base(fixture)
    {
    }

    /// <summary>
    /// Test: User can like a post successfully.
    /// Expected: HTTP 200 OK with the like ID.
    /// </summary>
    [Fact]
    public async Task LikePost_WithValidPostId_ReturnsOkWithLikeId()
    {
        // Arrange
        await AuthenticateAsync(_userId, "user@example.com");
        var post = new Post
        {
            Id = Guid.NewGuid(),
            UserId = _otherUserId,
            Content = "Test post",
            CreatedAt = DateTime.UtcNow,
            User = new User { Id = _otherUserId, Email = "other@example.com", FirstName = "Other", LastName = "User" },
            Likes = new List<Like>()
        };
        DbContext.Posts.Add(post);
        await DbContext.SaveChangesAsync();

        // Act
        var response = await Client.PostAsync($"/api/posts/{post.Id}/like", null);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var likeId = await response.Content.ReadFromJsonAsync<Guid>();
        Assert.NotEqual(Guid.Empty, likeId);
    }

    /// <summary>
    /// Test: Liking a non-existent post returns 404.
    /// Expected: HTTP 404 Not Found.
    /// </summary>
    [Fact]
    public async Task LikePost_WithInvalidPostId_ReturnsNotFound()
    {
        // Arrange
        await AuthenticateAsync(_userId, "user@example.com");
        var invalidPostId = Guid.NewGuid();

        // Act
        var response = await Client.PostAsync($"/api/posts/{invalidPostId}/like", null);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    /// <summary>
    /// Test: User cannot like the same post twice.
    /// Expected: HTTP 400 Bad Request on second like attempt.
    /// </summary>
    [Fact]
    public async Task LikePost_DuplicateLike_ReturnsBadRequest()
    {
        // Arrange
        await AuthenticateAsync(_userId, "user@example.com");
        var post = new Post
        {
            Id = Guid.NewGuid(),
            UserId = _otherUserId,
            Content = "Test post",
            CreatedAt = DateTime.UtcNow,
            User = new User { Id = _otherUserId, Email = "other@example.com", FirstName = "Other", LastName = "User" },
            Likes = new List<Like>()
        };
        DbContext.Posts.Add(post);
        await DbContext.SaveChangesAsync();

        // Act
        var firstResponse = await Client.PostAsync($"/api/posts/{post.Id}/like", null);
        var secondResponse = await Client.PostAsync($"/api/posts/{post.Id}/like", null);

        // Assert
        Assert.Equal(HttpStatusCode.OK, firstResponse.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, secondResponse.StatusCode);
    }

    /// <summary>
    /// Test: User can unlike a post successfully.
    /// Expected: HTTP 204 No Content.
    /// </summary>
    [Fact]
    public async Task UnlikePost_WithValidPostId_ReturnsNoContent()
    {
        // Arrange
        await AuthenticateAsync(_userId, "user@example.com");
        var post = new Post
        {
            Id = Guid.NewGuid(),
            UserId = _otherUserId,
            Content = "Test post",
            CreatedAt = DateTime.UtcNow,
            User = new User { Id = _otherUserId, Email = "other@example.com", FirstName = "Other", LastName = "User" },
            Likes = new List<Like>()
        };
        var like = new Like
        {
            Id = Guid.NewGuid(),
            PostId = post.Id,
            UserId = _userId,
            CreatedAt = DateTime.UtcNow,
            Post = post,
            User = new User { Id = _userId, Email = "user@example.com", FirstName = "Test", LastName = "User" }
        };
        post.Likes.Add(like);
        DbContext.Posts.Add(post);
        DbContext.Likes.Add(like);
        await DbContext.SaveChangesAsync();

        // Act
        var response = await Client.DeleteAsync($"/api/posts/{post.Id}/like");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    /// <summary>
    /// Test: Unliking a post that was not liked returns 404.
    /// Expected: HTTP 404 Not Found.
    /// </summary>
    [Fact]
    public async Task UnlikePost_WithoutExistingLike_ReturnsNotFound()
    {
        // Arrange
        await AuthenticateAsync(_userId, "user@example.com");
        var post = new Post
        {
            Id = Guid.NewGuid(),
            UserId = _otherUserId,
            Content = "Test post",
            CreatedAt = DateTime.UtcNow,
            User = new User { Id = _otherUserId, Email = "other@example.com", FirstName = "Other", LastName = "User" },
            Likes = new List<Like>()
        };
        DbContext.Posts.Add(post);
        await DbContext.SaveChangesAsync();

        // Act
        var response = await Client.DeleteAsync($"/api/posts/{post.Id}/like");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    /// <summary>
    /// Test: Get like count for a post returns correct count.
    /// Expected: HTTP 200 OK with the like count.
    /// </summary>
    [Fact]
    public async Task GetLikeCount_ReturnsCorrectCount()
    {
        // Arrange
        var post = new Post
        {
            Id = Guid.NewGuid(),
            UserId = _otherUserId,
            Content = "Test post",
            CreatedAt = DateTime.UtcNow,
            User = new User { Id = _otherUserId, Email = "other@example.com", FirstName = "Other", LastName = "User" },
            Likes = new List<Like>()
        };

        var like1 = new Like { Id = Guid.NewGuid(), PostId = post.Id, UserId = Guid.NewGuid(), CreatedAt = DateTime.UtcNow };
        var like2 = new Like { Id = Guid.NewGuid(), PostId = post.Id, UserId = Guid.NewGuid(), CreatedAt = DateTime.UtcNow };

        post.Likes.Add(like1);
        post.Likes.Add(like2);

        DbContext.Posts.Add(post);
        DbContext.Likes.AddRange(like1, like2);
        await DbContext.SaveChangesAsync();

        // Act
        var response = await Client.GetAsync($"/api/posts/{post.Id}/likes/count");
        var count = await response.Content.ReadFromJsonAsync<int>();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2, count);
    }

    /// <summary>
    /// Test: Check if user has liked a post returns correct status.
    /// Expected: HTTP 200 OK with the boolean result.
    /// </summary>
    [Fact]
    public async Task IsLikedByCurrentUser_UserHasLiked_ReturnsTrue()
    {
        // Arrange
        await AuthenticateAsync(_userId, "user@example.com");
        var post = new Post
        {
            Id = Guid.NewGuid(),
            UserId = _otherUserId,
            Content = "Test post",
            CreatedAt = DateTime.UtcNow,
            User = new User { Id = _otherUserId, Email = "other@example.com", FirstName = "Other", LastName = "User" },
            Likes = new List<Like>()
        };
        var like = new Like
        {
            Id = Guid.NewGuid(),
            PostId = post.Id,
            UserId = _userId,
            CreatedAt = DateTime.UtcNow,
            Post = post,
            User = new User { Id = _userId, Email = "user@example.com", FirstName = "Test", LastName = "User" }
        };
        post.Likes.Add(like);
        DbContext.Posts.Add(post);
        DbContext.Likes.Add(like);
        await DbContext.SaveChangesAsync();

        // Act
        var response = await Client.GetAsync($"/api/posts/{post.Id}/likes/is-liked");
        var isLiked = await response.Content.ReadFromJsonAsync<bool>();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(isLiked);
    }

    /// <summary>
    /// Test: Check if user has liked a post returns false when not liked.
    /// Expected: HTTP 200 OK with false.
    /// </summary>
    [Fact]
    public async Task IsLikedByCurrentUser_UserHasNotLiked_ReturnsFalse()
    {
        // Arrange
        await AuthenticateAsync(_userId, "user@example.com");
        var post = new Post
        {
            Id = Guid.NewGuid(),
            UserId = _otherUserId,
            Content = "Test post",
            CreatedAt = DateTime.UtcNow,
            User = new User { Id = _otherUserId, Email = "other@example.com", FirstName = "Other", LastName = "User" },
            Likes = new List<Like>()
        };
        DbContext.Posts.Add(post);
        await DbContext.SaveChangesAsync();

        // Act
        var response = await Client.GetAsync($"/api/posts/{post.Id}/likes/is-liked");
        var isLiked = await response.Content.ReadFromJsonAsync<bool>();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.False(isLiked);
    }
}
