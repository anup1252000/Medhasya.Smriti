using Moq;
using Xunit;
using Medhasya.Smriti.Application.Notifications.Models;
using Medhasya.Smriti.Application.Notifications.Queries;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Domain.Entities;

namespace Medhasya.Smriti.Api.UnitTest;

public class GetUserNotificationsQueryHandlerTests
{
    private readonly Mock<INotificationRepository> _notificationRepositoryMock;
    private readonly GetUserNotificationsQueryHandler _handler;

    public GetUserNotificationsQueryHandlerTests()
    {
        _notificationRepositoryMock = new Mock<INotificationRepository>();
        _handler = new GetUserNotificationsQueryHandler(_notificationRepositoryMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidUserId_ReturnsNotifications()
    {
 // Arrange
      var userId = Guid.NewGuid();
        var senderId = Guid.NewGuid();

        var notifications = new List<Notification>
      {
     new()
            {
            Id = Guid.NewGuid(),
         SenderId = senderId,
         ReceiverId = userId,
            Type = "Like",
     Title = "Post Liked",
         Message = "Your post was liked",
    IsRead = false,
        CreatedAt = DateTime.UtcNow
       },
         new()
            {
                Id = Guid.NewGuid(),
         SenderId = senderId,
          ReceiverId = userId,
      Type = "Comment",
           Title = "New Comment",
      Message = "Someone commented on your post",
       IsRead = false,
                CreatedAt = DateTime.UtcNow.AddMinutes(-5)
        }
        };

        var query = new GetUserNotificationsQuery
        {
  UserId = userId,
   Page = 1,
       PageSize = 20,
   UnreadOnly = false
        };

        _notificationRepositoryMock.Setup(r => r.GetUserNotificationsAsync(userId, false, 1, 20))
          .ReturnsAsync(notifications);

// Act
        var result = await _handler.Handle(query, CancellationToken.None);

    // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
      Assert.All(result, n => Assert.NotNull(n.Title));
        _notificationRepositoryMock.Verify(
    r => r.GetUserNotificationsAsync(userId, false, 1, 20),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WithUnreadOnlyFilter_ReturnsOnlyUnreadNotifications()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var senderId = Guid.NewGuid();

        var unreadNotifications = new List<Notification>
        {
      new()
      {
 Id = Guid.NewGuid(),
       SenderId = senderId,
                ReceiverId = userId,
     Type = "Like",
      Title = "Post Liked",
                IsRead = false,
         CreatedAt = DateTime.UtcNow
      }
        };

        var query = new GetUserNotificationsQuery
        {
   UserId = userId,
   UnreadOnly = true,
 Page = 1,
         PageSize = 20
        };

        _notificationRepositoryMock.Setup(r => r.GetUserNotificationsAsync(userId, true, 1, 20))
     .ReturnsAsync(unreadNotifications);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

    // Assert
        Assert.Single(result);
 Assert.All(result, n => Assert.False(n.IsRead));
    _notificationRepositoryMock.Verify(
       r => r.GetUserNotificationsAsync(userId, true, 1, 20),
  Times.Once);
    }

    [Fact]
    public async Task Handle_WithPagination_PassesPaginationParametersToRepository()
    {
// Arrange
      var userId = Guid.NewGuid();
   var page = 3;
        var pageSize = 15;

        var query = new GetUserNotificationsQuery
        {
     UserId = userId,
 Page = page,
       PageSize = pageSize,
            UnreadOnly = false
        };

      _notificationRepositoryMock.Setup(r => r.GetUserNotificationsAsync(userId, false, page, pageSize))
            .ReturnsAsync(new List<Notification>());

        // Act
  await _handler.Handle(query, CancellationToken.None);

        // Assert
        _notificationRepositoryMock.Verify(
            r => r.GetUserNotificationsAsync(userId, false, page, pageSize),
            Times.Once);
    }

    [Fact]
    public async Task Handle_MapsDomainToDto_Correctly()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var senderId = Guid.NewGuid();
        var notificationId = Guid.NewGuid();
        var relatedEntityId = Guid.NewGuid();
        var createdAt = DateTime.UtcNow;

        var domainNotification = new Notification
{
      Id = notificationId,
   SenderId = senderId,
         ReceiverId = userId,
            Type = "Like",
  Title = "Post Liked",
            Message = "Your post was liked",
Data = "{\"postId\": \"123\"}",
            RelatedEntityId = relatedEntityId,
            IsRead = false,
  CreatedAt = createdAt,
      ReadAt = null
        };

   var query = new GetUserNotificationsQuery
   {
        UserId = userId,
  Page = 1,
            PageSize = 20,
            UnreadOnly = false
        };

  _notificationRepositoryMock.Setup(r => r.GetUserNotificationsAsync(userId, false, 1, 20))
            .ReturnsAsync(new List<Notification> { domainNotification });

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.Single(result);
  var dto = result.First();
     Assert.Equal(notificationId, dto.Id);
        Assert.Equal(userId, dto.UserId); // DTO shows ReceiverId as UserId
        Assert.Equal("Like", dto.Type);
        Assert.Equal("Post Liked", dto.Title);
        Assert.Equal("Your post was liked", dto.Message);
      Assert.Equal("{\"postId\": \"123\"}", dto.Data);
        Assert.Equal(relatedEntityId, dto.RelatedEntityId);
        Assert.False(dto.IsRead);
        Assert.Equal(createdAt, dto.CreatedAt);
        Assert.Null(dto.ReadAt);
    }

    [Fact]
    public async Task Handle_WithEmptyResult_ReturnsEmptyCollection()
    {
        // Arrange
        var userId = Guid.NewGuid();

    var query = new GetUserNotificationsQuery
     {
        UserId = userId,
            Page = 1,
 PageSize = 20,
    UnreadOnly = false
  };

        _notificationRepositoryMock.Setup(r => r.GetUserNotificationsAsync(userId, false, 1, 20))
         .ReturnsAsync(new List<Notification>());

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

    // Assert
        Assert.Empty(result);
        Assert.IsAssignableFrom<IReadOnlyList<NotificationDto>>(result);
  }
}
