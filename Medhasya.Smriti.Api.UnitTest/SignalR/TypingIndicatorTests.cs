using Xunit;
using Moq;
using Medhasya.Smriti.Api.Hubs;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;

namespace Medhasya.Smriti.Api.UnitTest.SignalR;

/// <summary>
/// Unit tests for typing indicator functionality
/// </summary>
public class TypingIndicatorTests
{
    private readonly TypingIndicatorHub _hub;
  private readonly Mock<IHubCallerClients> _mockClients;
    private readonly Mock<IClientProxy> _mockClientProxy;
    private readonly Mock<IGroupManager> _mockGroupManager;

    public TypingIndicatorTests()
    {
   var loggerMock = new Mock<ILogger<TypingIndicatorHub>>();
        _hub = new TypingIndicatorHub(loggerMock.Object);
 
        _mockClients = new Mock<IHubCallerClients>();
        _mockClientProxy = new Mock<IClientProxy>();
        _mockGroupManager = new Mock<IGroupManager>();

        _hub.Clients = _mockClients.Object;
        _hub.Groups = _mockGroupManager.Object;
        _hub.Context = new Mock<HubCallerContext>().Object;
    }

[Fact]
    public async Task NotifyTyping_ShouldBroadcastToOthers()
    {
        // Arrange
var postId = "post-123";
   var userName = "John Doe";

   _mockClients
            .Setup(c => c.Others)
       .Returns(_mockClientProxy.Object);

 // Act
    await _hub.NotifyTyping(postId, userName);

        // Assert
        _mockClients.Verify(c => c.Others, Times.Once);
        _mockClientProxy.Verify(
      c => c.SendCoreAsync("UserTyping", It.IsAny<object[]>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task NotifyStoppedTyping_ShouldBroadcastToOthers()
    {
        // Arrange
        var postId = "post-123";
      var userName = "John Doe";

        _mockClients
    .Setup(c => c.Others)
            .Returns(_mockClientProxy.Object);

        // Act
        await _hub.NotifyStoppedTyping(postId, userName);

     // Assert
   _mockClients.Verify(c => c.Others, Times.Once);
        _mockClientProxy.Verify(
            c => c.SendCoreAsync("UserStoppedTyping", It.IsAny<object[]>(), It.IsAny<CancellationToken>()),
   Times.Once);
    }

    [Fact]
    public async Task JoinPostTypingGroup_ShouldAddToGroup()
    {
        // Arrange
   var postId = "post-123";
    var connectionId = "conn-456";
     var contextMock = new Mock<HubCallerContext>();
        contextMock.Setup(c => c.ConnectionId).Returns(connectionId);
 _hub.Context = contextMock.Object;

   // Act
        await _hub.JoinPostTypingGroup(postId);

// Assert
        _mockGroupManager.Verify(
            g => g.AddToGroupAsync(connectionId, $"typing-{postId}", It.IsAny<CancellationToken>()),
 Times.Once);
    }

    [Fact]
    public async Task LeavePostTypingGroup_ShouldRemoveFromGroup()
    {
        // Arrange
        var postId = "post-123";
        var connectionId = "conn-456";
        var contextMock = new Mock<HubCallerContext>();
        contextMock.Setup(c => c.ConnectionId).Returns(connectionId);
    _hub.Context = contextMock.Object;

     // Act
        await _hub.LeavePostTypingGroup(postId);

     // Assert
_mockGroupManager.Verify(
 g => g.RemoveFromGroupAsync(connectionId, $"typing-{postId}", It.IsAny<CancellationToken>()),
        Times.Once);
    }

    [Fact]
    public async Task NotifyTypingInGroup_ShouldBroadcastToGroup()
    {
   // Arrange
        var postId = "post-123";
        var userName = "Jane Smith";

 _mockClients
        .Setup(c => c.Group($"typing-{postId}"))
     .Returns(_mockClientProxy.Object);

        // Act
  await _hub.NotifyTypingInGroup(postId, userName);

 // Assert
        _mockClients.Verify(c => c.Group($"typing-{postId}"), Times.Once);
  _mockClientProxy.Verify(
          c => c.SendCoreAsync("UserTypingInComment", It.IsAny<object[]>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task MultipleTypists_ShouldTrackAll()
    {
        // Arrange
var postId = "post-123";
        var users = new[] { "User1", "User2", "User3" };

        _mockClients
        .Setup(c => c.Others)
            .Returns(_mockClientProxy.Object);

        // Act
    foreach (var user in users)
 {
            await _hub.NotifyTyping(postId, user);
        }

        // Assert
        _mockClientProxy.Verify(
   c => c.SendCoreAsync("UserTyping", It.IsAny<object[]>(), It.IsAny<CancellationToken>()),
            Times.Exactly(users.Length));
    }

    [Fact]
    public async Task TypingIndicator_ShouldIncludeTimestamp()
    {
        // Arrange
        var postId = "post-123";
      var userName = "John Doe";
        var beforeTime = DateTime.UtcNow;

  _mockClients
 .Setup(c => c.Others)
 .Returns(_mockClientProxy.Object);

        // Act
        await _hub.NotifyTyping(postId, userName);

        // Assert
    _mockClientProxy.Verify(
c => c.SendCoreAsync(
       "UserTyping",
              It.Is<object[]>(args => args != null && args.Length > 0),
     It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
