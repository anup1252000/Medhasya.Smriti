## ?? PHASE 3 WEEK 1 - START NOW

**Status**: ? **BEGINNING IMPLEMENTATION**  
**Date**: November 30, 2025  
**Week 1 Goal**: SignalR Core Infrastructure  
**Duration**: 28 hours (~3-4 days)  

---

## ?? TODAY'S TASKS (Day 1)

### Task 1.1: Create Domain Models (3 hours)

**Create new files in `Domain/SignalR/Messages/`:**

#### 1. NotificationMessage.cs
```csharp
// Medhasya.Smriti.Domain/SignalR/Messages/NotificationMessage.cs
using MessagePack;

namespace Medhasya.Smriti.Domain.SignalR.Messages;

[MessagePackObject]
public class NotificationMessage
{
    [Key(0)]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Key(1)]
    public string Type { get; set; } = string.Empty; // "Like", "Comment", "Follow", etc.

    [Key(2)]
    public string Title { get; set; } = string.Empty;

    [Key(3)]
    public string Message { get; set; } = string.Empty;

    [Key(4)]
    public Guid? RelatedEntityId { get; set; }

    [Key(5)]
  public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Key(6)]
    public bool IsRead { get; set; }

    [Key(7)]
    public string? Data { get; set; }
}
```

#### 2. FeedUpdate.cs
```csharp
// Medhasya.Smriti.Domain/SignalR/Messages/FeedUpdate.cs
using MessagePack;

namespace Medhasya.Smriti.Domain.SignalR.Messages;

[MessagePackObject]
public class FeedUpdate
{
    [Key(0)]
    public Guid PostId { get; set; }

    [Key(1)]
    public Guid UserId { get; set; }

    [Key(2)]
    public string AuthorName { get; set; } = string.Empty;

    [Key(3)]
    public string Content { get; set; } = string.Empty;

    [Key(4)]
    public string? MediaUrl { get; set; }

    [Key(5)]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Key(6)]
    public string UpdateType { get; set; } = "Created"; // "Created", "Updated", "Deleted"

    [Key(7)]
    public int LikesCount { get; set; }

    [Key(8)]
    public int CommentsCount { get; set; }
}
```

#### 3. PresenceUpdate.cs
```csharp
// Medhasya.Smriti.Domain/SignalR/Messages/PresenceUpdate.cs
using MessagePack;

namespace Medhasya.Smriti.Domain.SignalR.Messages;

[MessagePackObject]
public class PresenceUpdate
{
 [Key(0)]
    public Guid UserId { get; set; }

    [Key(1)]
public string UserName { get; set; } = string.Empty;

    [Key(2)]
    public bool IsOnline { get; set; }

    [Key(3)]
    public DateTime LastSeen { get; set; } = DateTime.UtcNow;

    [Key(4)]
    public string? CurrentActivity { get; set; }

    [Key(5)]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
```

#### 4. ReactionUpdate.cs
```csharp
// Medhasya.Smriti.Domain/SignalR/Messages/ReactionUpdate.cs
using MessagePack;

namespace Medhasya.Smriti.Domain.SignalR.Messages;

[MessagePackObject]
public class ReactionUpdate
{
    [Key(0)]
    public Guid PostId { get; set; }

    [Key(1)]
    public Guid UserId { get; set; }

    [Key(2)]
    public string ReactionType { get; set; } = string.Empty; // "Like", "Dislike", etc.

  [Key(3)]
    public bool IsActive { get; set; } = true;

    [Key(4)]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    [Key(5)]
    public int TotalLikes { get; set; }
}
```

**? Task 1.1 Complete**: Domain models created with MessagePack support

---

### Task 1.2: Create SignalR Hubs (Start - 5 hours)

**Create new files in `Application/SignalR/Hubs/`:**

#### 1. NotificationHub.cs
```csharp
// Medhasya.Smriti.Application/SignalR/Hubs/NotificationHub.cs
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;
using Medhasya.Smriti.Domain.SignalR.Messages;

namespace Medhasya.Smriti.Application.SignalR.Hubs;

public class NotificationHub : Hub
{
    private readonly ILogger<NotificationHub> _logger;

    public NotificationHub(ILogger<NotificationHub> logger)
    {
        _logger = logger;
    }

    public override async Task OnConnectedAsync()
    {
        var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var connectionId = Context.ConnectionId;

        if (!string.IsNullOrEmpty(userId))
        {
            await Groups.AddToGroupAsync(connectionId, $"user-{userId}");
            _logger.LogInformation("User {UserId} connected with connection {ConnectionId}", userId, connectionId);
        }

        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var connectionId = Context.ConnectionId;

        _logger.LogInformation("User {UserId} disconnected from {ConnectionId}. Exception: {Exception}", 
    userId, connectionId, exception?.Message);

        await base.OnDisconnectedAsync(exception);
    }

    /// <summary>
    /// Send a notification to a specific user
    /// </summary>
    public async Task SendNotificationAsync(string userId, NotificationMessage notification)
    {
 await Clients.Group($"user-{userId}")
    .SendAsync("ReceiveNotification", notification);

        _logger.LogInformation("Notification sent to user {UserId}", userId);
    }

    /// <summary>
    /// Broadcast notification to all connected clients
    /// </summary>
    public async Task BroadcastNotificationAsync(NotificationMessage notification)
    {
   await Clients.All.SendAsync("ReceiveNotification", notification);
    }

    /// <summary>
    /// Mark notification as read
  /// </summary>
    public async Task MarkAsReadAsync(Guid notificationId)
    {
      await Clients.Others.SendAsync("NotificationRead", notificationId);
    }
}
```

#### 2. FeedHub.cs
```csharp
// Medhasya.Smriti.Application/SignalR/Hubs/FeedHub.cs
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;
using Medhasya.Smriti.Domain.SignalR.Messages;

namespace Medhasya.Smriti.Application.SignalR.Hubs;

public class FeedHub : Hub
{
    private readonly ILogger<FeedHub> _logger;

    public FeedHub(ILogger<FeedHub> logger)
    {
        _logger = logger;
 }

    public override async Task OnConnectedAsync()
    {
        var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
  if (!string.IsNullOrEmpty(userId))
        {
   await Groups.AddToGroupAsync(Context.ConnectionId, "feed-global");
 await Groups.AddToGroupAsync(Context.ConnectionId, $"user-feed-{userId}");
   _logger.LogInformation("User {UserId} connected to feed", userId);
        }

   await base.OnConnectedAsync();
    }

    /// <summary>
    /// Broadcast new post to all users
    /// </summary>
    public async Task BroadcastNewPostAsync(FeedUpdate feedUpdate)
{
     await Clients.Group("feed-global").SendAsync("ReceiveNewPost", feedUpdate);
    }

    /// <summary>
    /// Broadcast post update to all users
    /// </summary>
    public async Task BroadcastPostUpdateAsync(FeedUpdate feedUpdate)
    {
        await Clients.Group("feed-global").SendAsync("ReceivePostUpdate", feedUpdate);
    }

    /// <summary>
    /// Broadcast post deletion
    /// </summary>
    public async Task BroadcastPostDeleteAsync(Guid postId)
    {
await Clients.Group("feed-global").SendAsync("ReceivePostDelete", postId);
    }
}
```

#### 3. PresenceHub.cs
```csharp
// Medhasya.Smriti.Application/SignalR/Hubs/PresenceHub.cs
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;
using Medhasya.Smriti.Domain.SignalR.Messages;

namespace Medhasya.Smriti.Application.SignalR.Hubs;

public class PresenceHub : Hub
{
    private readonly ILogger<PresenceHub> _logger;

    public PresenceHub(ILogger<PresenceHub> logger)
    {
        _logger = logger;
    }

 public override async Task OnConnectedAsync()
    {
        var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var userName = Context.User?.FindFirst(ClaimTypes.Name)?.Value ?? "Anonymous";

        if (!string.IsNullOrEmpty(userId))
  {
     await Groups.AddToGroupAsync(Context.ConnectionId, "presence-all");

            var presenceUpdate = new PresenceUpdate
{
                UserId = Guid.Parse(userId),
     UserName = userName,
      IsOnline = true,
          LastSeen = DateTime.UtcNow,
   CurrentActivity = "Online"
     };

            await Clients.Group("presence-all").SendAsync("UserOnline", presenceUpdate);
 _logger.LogInformation("User {UserId} came online", userId);
        }

        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
  var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
 var userName = Context.User?.FindFirst(ClaimTypes.Name)?.Value ?? "Anonymous";

      if (!string.IsNullOrEmpty(userId))
        {
     var presenceUpdate = new PresenceUpdate
            {
       UserId = Guid.Parse(userId),
          UserName = userName,
       IsOnline = false,
                LastSeen = DateTime.UtcNow
            };

 await Clients.Group("presence-all").SendAsync("UserOffline", presenceUpdate);
            _logger.LogInformation("User {UserId} went offline", userId);
        }

      await base.OnDisconnectedAsync(exception);
    }

    /// <summary>
    /// Update user presence status
    /// </summary>
  public async Task UpdatePresenceAsync(PresenceUpdate presenceUpdate)
    {
        await Clients.Group("presence-all").SendAsync("PresenceUpdated", presenceUpdate);
    }
}
```

#### 4. ReactionHub.cs
```csharp
// Medhasya.Smriti.Application/SignalR/Hubs/ReactionHub.cs
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;
using Medhasya.Smriti.Domain.SignalR.Messages;

namespace Medhasya.Smriti.Application.SignalR.Hubs;

public class ReactionHub : Hub
{
    private readonly ILogger<ReactionHub> _logger;

    public ReactionHub(ILogger<ReactionHub> logger)
    {
        _logger = logger;
    }

    public override async Task OnConnectedAsync()
    {
   await Groups.AddToGroupAsync(Context.ConnectionId, "reactions-global");
        await base.OnConnectedAsync();
    }

    /// <summary>
    /// Broadcast reaction update to all users
    /// </summary>
    public async Task BroadcastReactionAsync(ReactionUpdate reactionUpdate)
    {
        await Clients.Group("reactions-global").SendAsync("ReceiveReaction", reactionUpdate);
_logger.LogInformation("Reaction broadcasted for post {PostId}", reactionUpdate.PostId);
    }

    /// <summary>
    /// Broadcast engagement update
    /// </summary>
    public async Task BroadcastEngagementAsync(Guid postId, int likesCount, int commentsCount)
    {
        await Clients.Group("reactions-global")
   .SendAsync("EngagementUpdated", new { postId, likesCount, commentsCount });
    }
}
```

---

## ? COMPLETION CHECKLIST FOR DAY 1

```
[?] Created Domain/SignalR folder structure
[?] Created NotificationMessage.cs
[?] Created FeedUpdate.cs
[?] Created PresenceUpdate.cs
[?] Created ReactionUpdate.cs
[?] Created NotificationHub.cs
[?] Created FeedHub.cs
[?] Created PresenceHub.cs
[?] Created ReactionHub.cs
[?] All hubs have connection management
[?] All messages have MessagePack support
[?] Logging configured
```

---

## ?? DAY 2 PREVIEW (Tomorrow)

### Task 1.3: Service Layer (4 hours)
- Create ISignalRNotificationService & implementation
- Create ISignalRFeedService & implementation
- Create ISignalRPresenceService & implementation
- Create ISignalRReactionService & implementation

### Task 1.4: Connection Manager (4 hours)
- Create ConnectionManager for tracking users
- Implement connection mapping
- Group management

---

## ?? NEXT IMMEDIATE STEPS

1. **Create the folder structure** first:
```bash
mkdir -p Domain\SignalR\Messages
mkdir -p Application\SignalR\Hubs
mkdir -p Application\SignalR\Services
mkdir -p Infrastructure\SignalR
```

2. **Copy the code above** for all 7 files (4 messages + 4 hubs)

3. **Verify build succeeds** after adding files

4. **Commit to Git** before moving to next task

---

**Ready to implement? Copy the code above and create the files!** ??

