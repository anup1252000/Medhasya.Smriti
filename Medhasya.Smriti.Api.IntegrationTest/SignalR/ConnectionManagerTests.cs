using Xunit;
using Medhasya.Smriti.Infrastructure.SignalR;
using Microsoft.Extensions.Logging;

namespace Medhasya.Smriti.Api.IntegrationTest.SignalR;

/// <summary>
/// Integration tests for SignalR Connection Manager
/// </summary>
public class ConnectionManagerTests
{
    private readonly IConnectionManager _connectionManager;
    private readonly ILoggerFactory _loggerFactory;

    public ConnectionManagerTests()
    {
        _loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());
        _connectionManager = new ConnectionManager(_loggerFactory.CreateLogger<ConnectionManager>());
    }

    [Fact]
    public async Task AddConnectionAsync_ShouldTrackConnection()
    {
        // Arrange
        string userId = "user-123";
    string connectionId = "conn-456";

        // Act
        await _connectionManager.AddConnectionAsync(userId, connectionId);
        var connections = await _connectionManager.GetConnectionIdsAsync(userId);

        // Assert
        Assert.Contains(connectionId, connections);
    }

    [Fact]
    public async Task RemoveConnectionAsync_ShouldRemoveConnection()
    {
   // Arrange
        string userId = "user-123";
        string connectionId = "conn-456";
        await _connectionManager.AddConnectionAsync(userId, connectionId);

        // Act
        await _connectionManager.RemoveConnectionAsync(userId, connectionId);
    var connections = await _connectionManager.GetConnectionIdsAsync(userId);

        // Assert
        Assert.Empty(connections);
    }

    [Fact]
    public async Task IsUserOnlineAsync_ShouldReturnTrueWhenUserHasConnections()
    {
   // Arrange
        string userId = "user-123";
        string connectionId = "conn-456";
        await _connectionManager.AddConnectionAsync(userId, connectionId);

        // Act
    var isOnline = await _connectionManager.IsUserOnlineAsync(userId);

        // Assert
        Assert.True(isOnline);
    }

    [Fact]
    public async Task IsUserOnlineAsync_ShouldReturnFalseWhenUserHasNoConnections()
    {
        // Arrange
        string userId = "user-123";

  // Act
 var isOnline = await _connectionManager.IsUserOnlineAsync(userId);

     // Assert
        Assert.False(isOnline);
    }

    [Fact]
    public async Task GetUserIdAsync_ShouldReturnUserIdForConnection()
    {
        // Arrange
        string userId = "user-123";
 string connectionId = "conn-456";
     await _connectionManager.AddConnectionAsync(userId, connectionId);

      // Act
   var retrievedUserId = await _connectionManager.GetUserIdAsync(connectionId);

        // Assert
        Assert.Equal(userId, retrievedUserId);
    }

    [Fact]
    public async Task GetActiveConnectionCountAsync_ShouldReturnCorrectCount()
    {
        // Arrange
        await _connectionManager.AddConnectionAsync("user-1", "conn-1");
      await _connectionManager.AddConnectionAsync("user-2", "conn-2");
        await _connectionManager.AddConnectionAsync("user-3", "conn-3");

        // Act
      var count = await _connectionManager.GetActiveConnectionCountAsync();

        // Assert
        Assert.Equal(3, count);
    }

    [Fact]
    public async Task GetOnlineUsersAsync_ShouldReturnAllOnlineUsers()
    {
      // Arrange
        await _connectionManager.AddConnectionAsync("user-1", "conn-1");
        await _connectionManager.AddConnectionAsync("user-2", "conn-2");
   await _connectionManager.AddConnectionAsync("user-3", "conn-3");

        // Act
        var onlineUsers = await _connectionManager.GetOnlineUsersAsync();

        // Assert
        Assert.Equal(3, onlineUsers.Count());
        Assert.Contains("user-1", onlineUsers);
        Assert.Contains("user-2", onlineUsers);
        Assert.Contains("user-3", onlineUsers);
    }

    [Fact]
    public async Task MultipleConnectionsPerUser_ShouldBeSupported()
    {
     // Arrange
      string userId = "user-123";
        string conn1 = "conn-1";
   string conn2 = "conn-2";
     string conn3 = "conn-3";

        // Act
        await _connectionManager.AddConnectionAsync(userId, conn1);
  await _connectionManager.AddConnectionAsync(userId, conn2);
        await _connectionManager.AddConnectionAsync(userId, conn3);
        var connections = await _connectionManager.GetConnectionIdsAsync(userId);

        // Assert
        Assert.Equal(3, connections.Count());
        Assert.Contains(conn1, connections);
        Assert.Contains(conn2, connections);
        Assert.Contains(conn3, connections);
    }

    [Fact]
    public async Task DisconnectUserAsync_ShouldRemoveAllUserConnections()
    {
     // Arrange
        string userId = "user-123";
        await _connectionManager.AddConnectionAsync(userId, "conn-1");
        await _connectionManager.AddConnectionAsync(userId, "conn-2");
        await _connectionManager.AddConnectionAsync(userId, "conn-3");

        // Act
        await _connectionManager.DisconnectUserAsync(userId);
        var isOnline = await _connectionManager.IsUserOnlineAsync(userId);

      // Assert
    Assert.False(isOnline);
 }
}
