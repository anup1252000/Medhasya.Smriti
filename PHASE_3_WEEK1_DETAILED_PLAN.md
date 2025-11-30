## ?? PHASE 3 WEEK 1 - SIGNALR CORE INFRASTRUCTURE

**Duration**: 3-4 days (~28 hours)  
**Status**: ? **READY TO START**  
**Date**: November 30, 2025  

---

## ?? WEEK 1 TASKS BREAKDOWN

### Task 1.1: Create SignalR Domain Models ?

**File**: `Domain/SignalR/` (new folder)

**Deliverables**:
```
? ISignalRHub.cs (interface)
? SignalRMessages/ (message models)
? NotificationMessage.cs
? FeedUpdate.cs
? PresenceUpdate.cs
? ReactionUpdate.cs
? TypingIndicator.cs
```

**Code Structure**:
```csharp
// Domain/SignalR/ISignalRHub.cs
public interface ISignalRHub
{
    Task SendNotificationAsync(string userId, NotificationMessage message);
    Task BroadcastFeedUpdateAsync(FeedUpdate update);
    Task UpdatePresenceAsync(string userId, PresenceUpdate update);
    Task BroadcastReactionAsync(string postId, ReactionUpdate reaction);
}

// Domain/SignalR/Messages/NotificationMessage.cs
[MessagePackObject]
public class NotificationMessage
{
    [Key(0)]
    public Guid Id { get; set; }
    
    [Key(1)]
 public string Type { get; set; } // "Like", "Comment", "Follow", etc.
    
    [Key(2)]
    public string Title { get; set; }
    
    [Key(3)]
    public string Message { get; set; }
  
    [Key(4)]
    public Guid? RelatedEntityId { get; set; }
    
    [Key(5)]
    public DateTime CreatedAt { get; set; }
    
    [Key(6)]
    public bool IsRead { get; set; }
}
```

**Time**: 3 hours

---

### Task 1.2: Create SignalR Hubs ?

**Files**: `Application/SignalR/Hubs/` (new folder)

**Deliverables**:
```
? NotificationHub.cs
? FeedHub.cs
? PresenceHub.cs
? ReactionHub.cs
```

**Hub Structure**:
```csharp
// Application/SignalR/Hubs/NotificationHub.cs
public class NotificationHub : Hub
{
    private readonly ISignalRNotificationService _notificationService;
    private readonly IConnectionManager _connectionManager;
    private readonly ILogger<NotificationHub> _logger;
    
    public NotificationHub(
   ISignalRNotificationService notificationService,
        IConnectionManager connectionManager,
  ILogger<NotificationHub> logger)
    {
        _notificationService = notificationService;
    _connectionManager = connectionManager;
        _logger = logger;
    }
    
    // Connection management
    public override async Task OnConnectedAsync()
    {
        var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId != null)
        {
            await _connectionManager.AddConnectionAsync(userId, Context.ConnectionId);
     await Clients.Others.SendAsync("UserOnline", userId);
     }
        await base.OnConnectedAsync();
    }
    
    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId != null)
    {
            await _connectionManager.RemoveConnectionAsync(userId, Context.ConnectionId);
      await Clients.Others.SendAsync("UserOffline", userId);
   }
        await base.OnDisconnectedAsync(exception);
    }
    
    // Send notification to user
    public async Task SendNotificationAsync(string userId, NotificationMessage notification)
    {
        var connectionIds = await _connectionManager.GetConnectionIdsAsync(userId);
        if (connectionIds.Any())
        {
            await Clients.Clients(connectionIds).SendAsync("ReceiveNotification", notification);
        }
        else
      {
       // Queue for offline delivery
            await _notificationService.QueueOfflineNotificationAsync(userId, notification);
        }
    }
    
    // Mark notification as read
    public async Task MarkAsReadAsync(Guid notificationId)
    {
        await _notificationService.MarkAsReadAsync(notificationId);
   await Clients.Others.SendAsync("NotificationRead", notificationId);
  }
}
```

**Time**: 5 hours

---

### Task 1.3: Create SignalR Service Layer ?

**Files**: `Application/SignalR/Services/` (new folder)

**Deliverables**:
```
? ISignalRNotificationService.cs
? SignalRNotificationService.cs
? ISignalRFeedService.cs
? SignalRFeedService.cs
? ISignalRPresenceService.cs
? SignalRPresenceService.cs
? ISignalRReactionService.cs
? SignalRReactionService.cs
```

**Service Interface**:
```csharp
// Application/SignalR/Services/ISignalRNotificationService.cs
public interface ISignalRNotificationService
{
    Task SendNotificationToUserAsync(string userId, NotificationMessage notification);
    Task BroadcastNotificationAsync(NotificationMessage notification);
 Task QueueOfflineNotificationAsync(string userId, NotificationMessage notification);
    Task MarkAsReadAsync(Guid notificationId);
    Task<IEnumerable<NotificationMessage>> GetPendingNotificationsAsync(string userId);
}

// Application/SignalR/Services/SignalRNotificationService.cs
public class SignalRNotificationService : ISignalRNotificationService
{
    private readonly IHubContext<NotificationHub> _hubContext;
    private readonly IConnectionManager _connectionManager;
    private readonly IOfflineMessageStore _messageStore;
    private readonly ILogger<SignalRNotificationService> _logger;
 
    public SignalRNotificationService(
    IHubContext<NotificationHub> hubContext,
        IConnectionManager connectionManager,
        IOfflineMessageStore messageStore,
   ILogger<SignalRNotificationService> logger)
    {
        _hubContext = hubContext;
        _connectionManager = connectionManager;
      _messageStore = messageStore;
  _logger = logger;
    }
    
    public async Task SendNotificationToUserAsync(string userId, NotificationMessage notification)
    {
    var connectionIds = await _connectionManager.GetConnectionIdsAsync(userId);
        if (connectionIds.Any())
        {
            await _hubContext.Clients.Clients(connectionIds)
       .SendAsync("ReceiveNotification", notification);
        }
        else
        {
 await _messageStore.StoreMessageAsync(userId, notification);
        }
    }
    
    public async Task BroadcastNotificationAsync(NotificationMessage notification)
  {
        await _hubContext.Clients.All.SendAsync("ReceiveNotification", notification);
  }
    
    public async Task QueueOfflineNotificationAsync(string userId, NotificationMessage notification)
    {
        await _messageStore.StoreMessageAsync(userId, notification);
  }
    
    public async Task<IEnumerable<NotificationMessage>> GetPendingNotificationsAsync(string userId)
    {
        return await _messageStore.GetMessagesAsync(userId);
    }
    
    public async Task MarkAsReadAsync(Guid notificationId)
    {
        // TODO: Implement marking as read
      await Task.CompletedTask;
    }
}
```

**Time**: 4 hours

---

### Task 1.4: Implement Connection Manager ?

**File**: `Infrastructure/SignalR/ConnectionManager.cs`

**Deliverables**:
```csharp
public interface IConnectionManager
{
  Task AddConnectionAsync(string userId, string connectionId);
    Task RemoveConnectionAsync(string userId, string connectionId);
    Task<IEnumerable<string>> GetConnectionIdsAsync(string userId);
    Task<string?> GetUserIdAsync(string connectionId);
    Task<bool> IsUserOnlineAsync(string userId);
 Task AddToGroupAsync(string userId, string groupName);
    Task RemoveFromGroupAsync(string userId, string groupName);
}

public class ConnectionManager : IConnectionManager
{
    private readonly ConcurrentDictionary<string, HashSet<string>> _userConnections;
    private readonly ConcurrentDictionary<string, string> _connectionUsers;
    private readonly ConcurrentDictionary<string, HashSet<string>> _userGroups;
    private readonly ILogger<ConnectionManager> _logger;
    
    public ConnectionManager(ILogger<ConnectionManager> logger)
    {
    _userConnections = new();
 _connectionUsers = new();
        _userGroups = new();
      _logger = logger;
    }
    
    public async Task AddConnectionAsync(string userId, string connectionId)
    {
        _userConnections.AddOrUpdate(userId, 
      new HashSet<string> { connectionId },
          (key, set) => { set.Add(connectionId); return set; });
    
        _connectionUsers.TryAdd(connectionId, userId);
_logger.LogInformation("Connection added: {UserId} -> {ConnectionId}", userId, connectionId);
await Task.CompletedTask;
    }
    
    public async Task RemoveConnectionAsync(string userId, string connectionId)
    {
        if (_userConnections.TryGetValue(userId, out var connections))
      {
    connections.Remove(connectionId);
            if (connections.Count == 0)
      {
 _userConnections.TryRemove(userId, out _);
    }
     }
        
        _connectionUsers.TryRemove(connectionId, out _);
        _logger.LogInformation("Connection removed: {UserId} -> {ConnectionId}", userId, connectionId);
        await Task.CompletedTask;
 }
    
  public async Task<IEnumerable<string>> GetConnectionIdsAsync(string userId)
    {
        _userConnections.TryGetValue(userId, out var connections);
        await Task.CompletedTask;
   return connections ?? Enumerable.Empty<string>();
 }
    
    public async Task<string?> GetUserIdAsync(string connectionId)
    {
    _connectionUsers.TryGetValue(connectionId, out var userId);
   await Task.CompletedTask;
        return userId;
    }
    
    public async Task<bool> IsUserOnlineAsync(string userId)
  {
        var connected = await GetConnectionIdsAsync(userId);
        return connected.Any();
    }
    
    public async Task AddToGroupAsync(string userId, string groupName)
{
      _userGroups.AddOrUpdate(userId,
            new HashSet<string> { groupName },
         (key, set) => { set.Add(groupName); return set; });
     await Task.CompletedTask;
    }
    
    public async Task RemoveFromGroupAsync(string userId, string groupName)
    {
        if (_userGroups.TryGetValue(userId, out var groups))
   {
          groups.Remove(groupName);
        }
  await Task.CompletedTask;
    }
}
```

**Time**: 4 hours

---

### Task 1.5: Create Offline Message Store ?

**File**: `Infrastructure/SignalR/OfflineMessageStore.cs`

```csharp
public interface IOfflineMessageStore
{
    Task StoreMessageAsync(string userId, object message);
    Task<IEnumerable<T>> GetMessagesAsync<T>(string userId);
    Task DeleteMessageAsync(string userId, Guid messageId);
    Task ClearExpiredMessagesAsync();
}

public class OfflineMessageStore : IOfflineMessageStore
{
  private readonly ConcurrentDictionary<string, Queue<(object Message, DateTime Expiry)>> _messages;
    private readonly TimeSpan _messageExpiry;
    private readonly ILogger<OfflineMessageStore> _logger;
  
    public OfflineMessageStore(ILogger<OfflineMessageStore> logger)
    {
     _messages = new();
        _messageExpiry = TimeSpan.FromHours(24);
        _logger = logger;
    }
    
    public async Task StoreMessageAsync(string userId, object message)
  {
        var expiry = DateTime.UtcNow.Add(_messageExpiry);
        _messages.AddOrUpdate(userId,
    new Queue<(object, DateTime)> { (message, expiry) },
   (key, queue) => { queue.Enqueue((message, expiry)); return queue; });
        
        _logger.LogInformation("Message stored for offline user: {UserId}", userId);
        await Task.CompletedTask;
    }
    
    public async Task<IEnumerable<T>> GetMessagesAsync<T>(string userId)
  {
        if (_messages.TryGetValue(userId, out var queue))
     {
       var validMessages = new List<T>();
    while (queue.Count > 0)
   {
                var (message, expiry) = queue.Peek();
     if (DateTime.UtcNow > expiry)
     {
       queue.Dequeue();
      }
        else if (message is T typedMessage)
   {
       validMessages.Add(typedMessage);
              queue.Dequeue();
           }
       else
 {
             queue.Dequeue();
     }
         }
  
            if (queue.Count == 0)
      {
     _messages.TryRemove(userId, out _);
    }
  
            await Task.CompletedTask;
       return validMessages;
        }

        return Enumerable.Empty<T>();
    }
    
    public async Task DeleteMessageAsync(string userId, Guid messageId)
    {
        // Implementation for specific message deletion
        await Task.CompletedTask;
    }
  
    public async Task ClearExpiredMessagesAsync()
    {
   var now = DateTime.UtcNow;
        foreach (var kvp in _messages)
 {
            var queue = kvp.Value;
  while (queue.Count > 0 && DateTime.UtcNow > queue.Peek().Expiry)
            {
      queue.Dequeue();
      }
            
 if (queue.Count == 0)
        {
             _messages.TryRemove(kvp.Key, out _);
      }
        }
   
        await Task.CompletedTask;
    }
}
```

**Time**: 3 hours

---

### Task 1.6: DI Configuration in Program.cs ?

**File**: `Api/Program.cs`

```csharp
// Add after existing services registration

// SignalR Services
builder.Services.AddSignalR()
    .AddMessagePackProtocol();

// Connection Management
builder.Services.AddSingleton<IConnectionManager, ConnectionManager>();
builder.Services.AddSingleton<IOfflineMessageStore, OfflineMessageStore>();

// SignalR Services
builder.Services.AddScoped<ISignalRNotificationService, SignalRNotificationService>();
builder.Services.AddScoped<ISignalRFeedService, SignalRFeedService>();
builder.Services.AddScoped<ISignalRPresenceService, SignalRPresenceService>();
builder.Services.AddScoped<ISignalRReactionService, SignalRReactionService>();

// In ConfigureServices middleware section:
var app = builder.Build();

// ... existing middleware ...

// SignalR Hub Mapping
app.MapHub<NotificationHub>("/hubs/notifications");
app.MapHub<FeedHub>("/hubs/feed");
app.MapHub<PresenceHub>("/hubs/presence");
app.MapHub<ReactionHub>("/hubs/reactions");
```

**Time**: 2 hours

---

### Task 1.7: Integration Tests ?

**File**: `Api.IntegrationTest/SignalR/SignalRConnectionTests.cs`

```csharp
[Collection("SignalR Integration Tests")]
public class SignalRConnectionTests
{
    private readonly TestWebApplicationFactory _factory;
    
    [Fact]
    public async Task Connect_WithValidUser_EstablishesConnection()
    {
      // Arrange
        var connection = new HubConnectionBuilder()
        .WithUrl($"{_factory.BaseAddress}/hubs/notifications")
         .WithAutomaticReconnect()
      .AddMessagePackProtocol()
    .Build();
        
        // Act
        await connection.StartAsync();
        
        // Assert
      Assert.Equal(HubConnectionState.Connected, connection.State);
      
        // Cleanup
        await connection.StopAsync();
    }
 
    // More tests...
}
```

**Time**: 6 hours

---

### Task 1.8: Documentation ?

**Files**:
```
? PHASE_3_WEEK1_SIGNALR_SETUP.md
? SIGNALR_ARCHITECTURE.md
? SIGNALR_HUB_GUIDE.md
```

**Time**: 3 hours

---

## ?? WEEK 1 TIMELINE

```
Day 1:
?? Task 1.1: Domain models (3h)
?? Task 1.2: Hubs creation (3h)
?? Break/Review (2h)

Day 2:
?? Task 1.3: Services (4h)
?? Task 1.4: Connection manager (4h)
?? Break (0h)

Day 3:
?? Task 1.5: Message store (3h)
?? Task 1.6: DI setup (2h)
?? Task 1.7: Tests (3h)
?? Review/Documentation (2h)

Day 4 (Optional):
?? Documentation (3h)
?? Tests refinement (3h)
?? Buffer/Review (2h)
```

---

## ? WEEK 1 SUCCESS CRITERIA

```
Code:
[?] All 8 major tasks completed
[?] Hubs functional
[?] Services working
[?] Connection management robust
[?] Message queuing operational

Testing:
[?] 20+ integration tests passing
[?] Connection lifecycle tested
[?] Message delivery verified

Documentation:
[?] Architecture documented
[?] Setup guide created
[? API documentation complete

Build:
[?] Builds successfully (0 errors)
[?] All tests passing
```

---

## ?? WEEK 1 DELIVERABLES

```
Code Files:          15+
Test Files:        3+
Documentation:   3+
Integration Tests:  20+
Total Lines of Code: ~2000
```

---

## ?? READY TO START WEEK 1!

**Status**: ? **READY**  
**Files**: Ready to create  
**Time**: 28 hours (~3-4 days)  

Let's begin! ??

