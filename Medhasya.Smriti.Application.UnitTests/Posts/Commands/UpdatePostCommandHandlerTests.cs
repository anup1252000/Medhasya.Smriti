using Moq;
using Xunit;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Domain.Entities;

namespace Medhasya.Smriti.Application.UnitTests.Posts.Commands;

public class UpdatePostCommandHandlerTests
{
    private readonly Mock<IPostRepository> _postRepositoryMock;
    private readonly UpdatePostCommandHandler _handler;
    private readonly Guid _userId;
    private readonly Guid _postId;

    public UpdatePostCommandHandlerTests()
    {
        _postRepositoryMock = new Mock<IPostRepository>();
        _handler = new UpdatePostCommandHandler(_postRepositoryMock.Object);
        _userId = Guid.NewGuid();
        _postId = Guid.NewGuid();
    }

    [Fact]
    public async Task Handle_WithValidRequest_UpdatesPost()
    {
        // Arrange
        var existingPost = new Post
        {
            Id = _postId,
            UserId = _userId,
            Content = "Original content",
            MediaUrl = "https://original.com/image.jpg",
            CreatedAt = DateTime.UtcNow.AddHours(-1)
        };

        var command = new UpdatePostCommand
        {
            Id = _postId,
            UserId = _userId,
            Content = "Updated content",
            MediaUrl = "https://updated.com/image.jpg"
        };

        _postRepositoryMock.Setup(x => x.GetByIdAsync(_postId))
            .ReturnsAsync(existingPost);

        _postRepositoryMock.Setup(x => x.UpdateAsync(It.IsAny<Post>()))
            .Returns(Task.CompletedTask);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _postRepositoryMock.Verify(x => x.UpdateAsync(It.Is<Post>(p =>
            p.Id == _postId &&
            p.UserId == _userId &&
            p.Content == command.Content &&
            p.MediaUrl == command.MediaUrl &&
            p.UpdatedAt != null)), Times.Once);
    }

    [Fact]
    public async Task Handle_WithNonExistentPost_ThrowsKeyNotFoundException()
    {
        // Arrange
        var command = new UpdatePostCommand
        {
            Id = _postId,
            UserId = _userId,
            Content = "Updated content"
        };

        _postRepositoryMock.Setup(x => x.GetByIdAsync(_postId))
            .ReturnsAsync((Post?)null);

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _handler.Handle(command, CancellationToken.None));
        
        _postRepositoryMock.Verify(x => x.UpdateAsync(It.IsAny<Post>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WithUnauthorizedUser_ThrowsUnauthorizedAccessException()
    {
        // Arrange
        var existingPost = new Post
        {
            Id = _postId,
            UserId = Guid.NewGuid(), // Different user
            Content = "Original content",
            CreatedAt = DateTime.UtcNow.AddHours(-1)
        };

        var command = new UpdatePostCommand
        {
            Id = _postId,
            UserId = _userId,
            Content = "Updated content"
        };

        _postRepositoryMock.Setup(x => x.GetByIdAsync(_postId))
            .ReturnsAsync(existingPost);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            _handler.Handle(command, CancellationToken.None));
        
        _postRepositoryMock.Verify(x => x.UpdateAsync(It.IsAny<Post>()), Times.Never);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public async Task Handle_WithInvalidContent_ThrowsArgumentException(string invalidContent)
    {
        // Arrange
        var existingPost = new Post
        {
            Id = _postId,
            UserId = _userId,
            Content = "Original content",
            CreatedAt = DateTime.UtcNow.AddHours(-1)
        };

        var command = new UpdatePostCommand
        {
            Id = _postId,
            UserId = _userId,
            Content = invalidContent
        };

        _postRepositoryMock.Setup(x => x.GetByIdAsync(_postId))
            .ReturnsAsync(existingPost);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() =>
            _handler.Handle(command, CancellationToken.None));
        
        _postRepositoryMock.Verify(x => x.UpdateAsync(It.IsAny<Post>()), Times.Never);
    }
}