using Xunit;
using Medhasya.Smriti.Infrastructure.SignalR;
using Microsoft.Extensions.Logging;
using Medhasya.Smriti.Domain.SignalR.Messages;

namespace Medhasya.Smriti.Api.IntegrationTest.SignalR;

/// <summary>
/// Integration tests for offline message storage
/// </summary>
public class OfflineMessageStoreTests
{
    private readonly IOfflineMessageStore _messageStore;

    public OfflineMessageStoreTests()
    {
        var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());
   _messageStore = new OfflineMessageStore(loggerFactory.CreateLogger<OfflineMessageStore>());
    }

    [Fact]
    public async Task StoreMessageAsync_ShouldStoreMessage()
    {
    // Arrange
    string userId = "user-123";
var notification = new NotificationMessage
   {
      Id = Guid.NewGuid(),
  Type = "Like",
   Title = "New Like",
 Message = "Someone liked your post"
        };

      // Act
        await _messageStore.StoreMessageAsync(userId, notification);
        var count = await _messageStore.GetMessageCountAsync(userId);

        // Assert
        Assert.Equal(1, count);
    }

    [Fact]
public async Task GetMessagesAsync_ShouldRetrieveStoredMessages()
    {
     // Arrange
string userId = "user-123";
        var notification = new NotificationMessage
        {
        Id = Guid.NewGuid(),
   Type = "Like",
    Title = "New Like",
Message = "Someone liked your post"
        };
        await _messageStore.StoreMessageAsync(userId, notification);

        // Act
        var messages = await _messageStore.GetMessagesAsync<NotificationMessage>(userId);

  // Assert
        Assert.Single(messages);
        Assert.Equal(notification.Type, messages.First().Type);
    }

    [Fact]
    public async Task ClearMessagesAsync_ShouldRemoveAllMessages()
    {
      // Arrange
        string userId = "user-123";
        var notification = new NotificationMessage
   {
            Id = Guid.NewGuid(),
            Type = "Like",
            Title = "New Like",
     Message = "Someone liked your post"
        };
    await _messageStore.StoreMessageAsync(userId, notification);

      // Act
        await _messageStore.ClearMessagesAsync(userId);
        var count = await _messageStore.GetMessageCountAsync(userId);

        // Assert
        Assert.Equal(0, count);
    }

  [Fact]
    public async Task MultipleMessagesPerUser_ShouldBeSupported()
    {
        // Arrange
        string userId = "user-123";
     var notification1 = new NotificationMessage { Id = Guid.NewGuid(), Type = "Like", Title = "Like 1", Message = "Message 1" };
        var notification2 = new NotificationMessage { Id = Guid.NewGuid(), Type = "Comment", Title = "Comment 1", Message = "Message 2" };
        var notification3 = new NotificationMessage { Id = Guid.NewGuid(), Type = "Follow", Title = "Follow 1", Message = "Message 3" };

        // Act
        await _messageStore.StoreMessageAsync(userId, notification1);
        await _messageStore.StoreMessageAsync(userId, notification2);
        await _messageStore.StoreMessageAsync(userId, notification3);
  var count = await _messageStore.GetMessageCountAsync(userId);

        // Assert
        Assert.Equal(3, count);
    }

    [Fact]
    public async Task GetMessagesAsync_ShouldReturnEmptyWhenNoMessages()
    {
        // Arrange
    string userId = "user-123";

        // Act
        var messages = await _messageStore.GetMessagesAsync<NotificationMessage>(userId);

 // Assert
        Assert.Empty(messages);
    }
}
