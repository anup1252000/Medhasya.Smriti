## ?? PHASE 1 WEEK 1: NOTIFICATIONS SYSTEM - STEP-BY-STEP

**Focus**: Build complete Notifications System  
**Timeline**: 5-6 days  
**Deliverable**: Fully functional notification API  

---

## ? STEP 1: CREATE NOTIFICATION ENTITY

**File**: `Medhasya.Smriti.Domain/Entities/Notification.cs`

```csharp
using System;

namespace Medhasya.Smriti.Domain.Entities;

/// <summary>
/// Represents a notification for a user.
/// Notifications can be for connection requests, likes, comments, messages, etc.
/// </summary>
public class Notification
{
    /// <summary>Unique identifier for the notification.</summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>User ID who receives the notification.</summary>
  public Guid UserId { get; set; }

    /// <summary>Type of notification (e.g., ConnectionRequest, Like, Comment, Message).</summary>
    public string Type { get; set; } = string.Empty;

  /// <summary>Notification title/subject.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Notification message body.</summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// JSON data containing additional information.
    /// Example: {"sourceUserId": "...", "postId": "...", "commentId": "..."}
    /// </summary>
    public string? Data { get; set; }

    /// <summary>ID of the entity that triggered the notification (post, comment, etc.).</summary>
    public Guid? RelatedEntityId { get; set; }

    /// <summary>Whether the notification has been read by the user.</summary>
    public bool IsRead { get; set; } = false;

    /// <summary>When the notification was created.</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>When the notification was marked as read.</summary>
    public DateTime? ReadAt { get; set; }

    // Navigation Property
    public User User { get; set; } = null!;
}
```

---

## ? STEP 2: CREATE NOTIFICATION COMMANDS

### CreateNotificationCommand

**File**: `Medhasya.Smriti.Application/Notifications/Commands/CreateNotificationCommand.cs`

```csharp
using MediatR;

namespace Medhasya.Smriti.Application.Notifications.Commands;

public class CreateNotificationCommand : IRequest<Guid>
{
    public Guid UserId { get; set; }
    public string Type { get; set; } = string.Empty;
  public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? Data { get; set; }
    public Guid? RelatedEntityId { get; set; }
}
```

### CreateNotificationCommandHandler

**File**: `Medhasya.Smriti.Application/Notifications/Commands/CreateNotificationCommandHandler.cs`

```csharp
using MediatR;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Domain.Entities;

namespace Medhasya.Smriti.Application.Notifications.Commands;

public class CreateNotificationCommandHandler : IRequestHandler<CreateNotificationCommand, Guid>
{
    private readonly INotificationRepository _notificationRepository;
    private readonly IUserRepository _userRepository;

    public CreateNotificationCommandHandler(
        INotificationRepository notificationRepository,
        IUserRepository userRepository)
    {
 _notificationRepository = notificationRepository;
        _userRepository = userRepository;
    }

    public async Task<Guid> Handle(CreateNotificationCommand request, CancellationToken cancellationToken)
    {
        // Verify user exists
        var user = await _userRepository.GetByIdAsync(request.UserId)
      ?? throw new KeyNotFoundException($"User with ID {request.UserId} not found");

   var notification = new Notification
        {
            UserId = request.UserId,
       Type = request.Type,
       Title = request.Title,
            Message = request.Message,
        Data = request.Data,
     RelatedEntityId = request.RelatedEntityId,
    IsRead = false,
CreatedAt = DateTime.UtcNow
 };

      await _notificationRepository.AddAsync(notification);
        return notification.Id;
    }
}
```

### MarkAsReadCommand

**File**: `Medhasya.Smriti.Application/Notifications/Commands/MarkAsReadCommand.cs`

```csharp
using MediatR;

namespace Medhasya.Smriti.Application.Notifications.Commands;

public class MarkAsReadCommand : IRequest<Unit>
{
    public Guid NotificationId { get; set; }
    public Guid UserId { get; set; }
}
```

### MarkAsReadCommandHandler

**File**: `Medhasya.Smriti.Application/Notifications/Commands/MarkAsReadCommandHandler.cs`

```csharp
using MediatR;
using Medhasya.Smriti.Application.Repositories;

namespace Medhasya.Smriti.Application.Notifications.Commands;

public class MarkAsReadCommandHandler : IRequestHandler<MarkAsReadCommand, Unit>
{
    private readonly INotificationRepository _notificationRepository;

    public MarkAsReadCommandHandler(INotificationRepository notificationRepository)
    {
  _notificationRepository = notificationRepository;
    }

    public async Task<Unit> Handle(MarkAsReadCommand request, CancellationToken cancellationToken)
    {
        var notification = await _notificationRepository.GetByIdAsync(request.NotificationId)
         ?? throw new KeyNotFoundException($"Notification {request.NotificationId} not found");

        if (notification.UserId != request.UserId)
            throw new UnauthorizedAccessException("You cannot mark another user's notification as read");

    notification.IsRead = true;
        notification.ReadAt = DateTime.UtcNow;

      await _notificationRepository.UpdateAsync(notification);
        return Unit.Value;
    }
}
```

### MarkAllAsReadCommand & DeleteNotificationCommand

(Similar structure - will create when needed)

---

## ? STEP 3: CREATE NOTIFICATION QUERIES

### GetUserNotificationsQuery

**File**: `Medhasya.Smriti.Application/Notifications/Queries/GetUserNotificationsQuery.cs`

```csharp
using MediatR;
using Medhasya.Smriti.Application.Notifications.Models;

namespace Medhasya.Smriti.Application.Notifications.Queries;

public class GetUserNotificationsQuery : IRequest<IReadOnlyList<NotificationDto>>
{
    public Guid UserId { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public bool UnreadOnly { get; set; } = false;
}
```

### GetUserNotificationsQueryHandler

**File**: `Medhasya.Smriti.Application/Notifications/Queries/GetUserNotificationsQueryHandler.cs`

```csharp
using MediatR;
using Medhasya.Smriti.Application.Notifications.Models;
using Medhasya.Smriti.Application.Repositories;

namespace Medhasya.Smriti.Application.Notifications.Queries;

public class GetUserNotificationsQueryHandler : IRequestHandler<GetUserNotificationsQuery, IReadOnlyList<NotificationDto>>
{
    private readonly INotificationRepository _notificationRepository;

    public GetUserNotificationsQueryHandler(INotificationRepository notificationRepository)
  {
        _notificationRepository = notificationRepository;
    }

    public async Task<IReadOnlyList<NotificationDto>> Handle(GetUserNotificationsQuery request, CancellationToken cancellationToken)
    {
        var notifications = await _notificationRepository.GetUserNotificationsAsync(
         request.UserId,
         request.UnreadOnly,
     request.Page,
     request.PageSize);

        return notifications.Select(n => new NotificationDto
 {
            Id = n.Id,
            UserId = n.UserId,
Type = n.Type,
   Title = n.Title,
    Message = n.Message,
          Data = n.Data,
            RelatedEntityId = n.RelatedEntityId,
  IsRead = n.IsRead,
            CreatedAt = n.CreatedAt,
    ReadAt = n.ReadAt
        }).ToList().AsReadOnly();
    }
}
```

---

## ? STEP 4: CREATE NOTIFICATION DTO

**File**: `Medhasya.Smriti.Application/Notifications/Models/NotificationDto.cs`

```csharp
namespace Medhasya.Smriti.Application.Notifications.Models;

public class NotificationDto
{
    public Guid Id { get; set; }
  public Guid UserId { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
public string Message { get; set; } = string.Empty;
    public string? Data { get; set; }
    public Guid? RelatedEntityId { get; set; }
  public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ReadAt { get; set; }
}
```

---

## ? STEP 5: CREATE NOTIFICATION REPOSITORY INTERFACE

**File**: `Medhasya.Smriti.Application/Repositories/INotificationRepository.cs`

```csharp
using Medhasya.Smriti.Domain.Entities;

namespace Medhasya.Smriti.Application.Repositories;

public interface INotificationRepository : IRepository<Notification>
{
    Task<IReadOnlyList<Notification>> GetUserNotificationsAsync(
        Guid userId,
        bool unreadOnly = false,
        int page = 1,
      int pageSize = 20);

    Task<int> GetUnreadCountAsync(Guid userId);

    Task MarkAllAsReadAsync(Guid userId);

    Task DeleteAllUserNotificationsAsync(Guid userId);
}
```

---

## ? STEP 6: IMPLEMENT NOTIFICATION REPOSITORY

**File**: `Medhasya.Smriti.Infrastructure/Repositories/NotificationRepository.cs`

```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Domain.Entities;
using Medhasya.Smriti.Infrastructure.Persistence;

namespace Medhasya.Smriti.Infrastructure.Repositories;

public class NotificationRepository : GenericRepository<Notification>, INotificationRepository
{
    private const string CacheKeyPrefix = "Notification_";

    public NotificationRepository(ApplicationDbContext context, IMemoryCache cache)
        : base(context, cache)
  {
    }

public async Task<IReadOnlyList<Notification>> GetUserNotificationsAsync(
  Guid userId,
        bool unreadOnly = false,
      int page = 1,
        int pageSize = 20)
    {
        var cacheKey = $"{CacheKeyPrefix}User_{userId}_Unread_{unreadOnly}_Page_{page}";

        return await _cache.GetOrCreateAsync(cacheKey, async entry =>
        {
  entry.SetAbsoluteExpiration(TimeSpan.FromMinutes(5));

     var query = _dbSet
      .Where(n => n.UserId == userId);

      if (unreadOnly)
         query = query.Where(n => !n.IsRead);

        return await query
         .OrderByDescending(n => n.CreatedAt)
        .Skip((page - 1) * pageSize)
      .Take(pageSize)
        .ToListAsync();
      });
    }

    public async Task<int> GetUnreadCountAsync(Guid userId)
    {
     var cacheKey = $"{CacheKeyPrefix}UnreadCount_{userId}";

        return await _cache.GetOrCreateAsync(cacheKey, async entry =>
      {
   entry.SetAbsoluteExpiration(TimeSpan.FromMinutes(1));

            return await _dbSet
      .Where(n => n.UserId == userId && !n.IsRead)
  .CountAsync();
        });
    }

    public async Task MarkAllAsReadAsync(Guid userId)
    {
        var strategy = _context.Database.CreateExecutionStrategy();
      await strategy.ExecuteAsync(async () =>
        {
 var notifications = await _dbSet
       .Where(n => n.UserId == userId && !n.IsRead)
      .ToListAsync();

  foreach (var notification in notifications)
          {
          notification.IsRead = true;
          notification.ReadAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
     await InvalidateUserNotificationCacheAsync(userId);
    return (object?)null;
        });
    }

    public async Task DeleteAllUserNotificationsAsync(Guid userId)
    {
var strategy = _context.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
        {
  var notifications = await _dbSet
      .Where(n => n.UserId == userId)
                .ToListAsync();

       _dbSet.RemoveRange(notifications);
    await _context.SaveChangesAsync();
            await InvalidateUserNotificationCacheAsync(userId);
       return (object?)null;
        });
 }

    private async Task InvalidateUserNotificationCacheAsync(Guid userId)
    {
        var keys = new[]
        {
            $"{CacheKeyPrefix}User_{userId}",
    $"{CacheKeyPrefix}UnreadCount_{userId}"
        };

        foreach (var key in keys)
        {
       _cache.Remove(key);
        }

        await Task.CompletedTask;
  }
}
```

---

## ? STEP 7: CREATE NOTIFICATIONS CONTROLLER

**File**: `Medhasya.Smriti.Api/Controllers/NotificationsController.cs`

```csharp
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Medhasya.Smriti.Application.Notifications.Commands;
using Medhasya.Smriti.Application.Notifications.Models;
using Medhasya.Smriti.Application.Notifications.Queries;

namespace Medhasya.Smriti.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificationsController : ControllerBase
{
    private readonly IMediator _mediator;

    public NotificationsController(IMediator mediator)
  {
        _mediator = mediator;
    }

  /// <summary>
    /// Gets all notifications for the current user.
    /// </summary>
    [HttpGet("{userId}")]
    [Produces("application/json")]
    [ProducesResponseType(typeof(IReadOnlyList<NotificationDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<NotificationDto>>> GetNotifications(
        Guid userId,
      [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
    [FromQuery] bool unreadOnly = false)
    {
        var query = new GetUserNotificationsQuery
      {
            UserId = userId,
            Page = page,
            PageSize = pageSize,
            UnreadOnly = unreadOnly
  };

        var notifications = await _mediator.Send(query);
   return Ok(notifications);
    }

    /// <summary>
    /// Gets unread notification count.
    /// </summary>
    [HttpGet("{userId}/unread-count")]
    [Produces("application/json")]
    [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
    public async Task<ActionResult<int>> GetUnreadCount(Guid userId)
    {
        // TODO: Implement
        return Ok(0);
    }

    /// <summary>
    /// Marks a notification as read.
    /// </summary>
    [HttpPut("{notificationId}/read")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> MarkAsRead(Guid notificationId, [FromQuery] Guid userId)
 {
     var command = new MarkAsReadCommand
      {
            NotificationId = notificationId,
      UserId = userId
        };

        await _mediator.Send(command);
        return NoContent();
    }

    /// <summary>
    /// Marks all notifications as read.
    /// </summary>
    [HttpPut("mark-all-read")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> MarkAllAsRead([FromQuery] Guid userId)
    {
      // TODO: Implement
        return NoContent();
    }
}
```

---

## ? STEP 8: UPDATE DBCONTEXT

**File**: `Medhasya.Smriti.Infrastructure/Persistence/ApplicationDbContext.cs`

Add to DbContext class:

```csharp
public DbSet<Notification> Notifications { get; set; }

// In OnModelCreating:
modelBuilder.Entity<Notification>(entity =>
{
    entity.HasKey(e => e.Id);
    entity.Property(e => e.Type).IsRequired().HasMaxLength(50);
  entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
    entity.Property(e => e.Message).IsRequired();
    entity.HasOne(e => e.User)
  .WithMany()
        .HasForeignKey(e => e.UserId)
    .OnDelete(DeleteBehavior.Cascade);
    
    entity.HasIndex(e => new { e.UserId, e.CreatedAt })
        .HasDatabaseName("idx_notification_user_created");
    entity.HasIndex(e => new { e.UserId, e.IsRead })
        .HasDatabaseName("idx_notification_user_unread");
});
```

---

## ? STEP 9: UPDATE DEPENDENCY INJECTION

**File**: `Medhasya.Smriti.Infrastructure/DependencyInjection.cs`

Add to AddInfrastructureServices:

```csharp
services.AddScoped<INotificationRepository, NotificationRepository>();
```

---

## ? STEP 10: CREATE DATABASE MIGRATION

```powershell
dotnet ef migrations add AddNotificationsTable -p Medhasya.Smriti.Infrastructure
dotnet ef database update -p Medhasya.Smriti.Infrastructure
```

---

## ? STEP 11: CREATE UNIT TESTS

**File**: `Medhasya.Smriti.Api.UnitTest/NotificationsControllerTests.cs`

```csharp
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using Medhasya.Smriti.Api.Controllers;
using Medhasya.Smriti.Application.Notifications.Models;
using Medhasya.Smriti.Application.Notifications.Queries;

namespace Medhasya.Smriti.Api.UnitTest;

public class NotificationsControllerTests
{
    private readonly Mock<IMediator> _mediatorMock;
    private readonly NotificationsController _controller;

  public NotificationsControllerTests()
    {
    _mediatorMock = new Mock<IMediator>();
     _controller = new NotificationsController(_mediatorMock.Object);
    }

    [Fact]
    public async Task GetNotifications_WithValidUserId_ReturnsOkWithNotifications()
    {
        // Arrange
        var userId = Guid.NewGuid();
    var notifications = new List<NotificationDto>
        {
     new() { Id = Guid.NewGuid(), UserId = userId, Type = "Like", Title = "Post Liked" },
            new() { Id = Guid.NewGuid(), UserId = userId, Type = "Comment", Title = "New Comment" }
        };

        _mediatorMock.Setup(m => m.Send(It.IsAny<GetUserNotificationsQuery>(), default))
            .ReturnsAsync(notifications.AsReadOnly());

        // Act
        var result = await _controller.GetNotifications(userId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedNotifications = Assert.IsAssignableFrom<IReadOnlyList<NotificationDto>>(okResult.Value);
        Assert.Equal(2, returnedNotifications.Count);
    }

    [Fact]
    public async Task MarkAsRead_WithValidData_ReturnsNoContent()
    {
        // Arrange
        var notificationId = Guid.NewGuid();
        var userId = Guid.NewGuid();

     _mediatorMock.Setup(m => m.Send(It.IsAny<MarkAsReadCommand>(), default))
     .Returns(Task.FromResult(Unit.Value));

   // Act
        var result = await _controller.MarkAsRead(notificationId, userId);

   // Assert
        Assert.IsType<NoContentResult>(result);
    }
}
```

---

## ?? WEEK 1 COMPLETION CHECKLIST

- [ ] Notification Entity created
- [ ] All Commands created (Create, MarkAsRead, etc.)
- [ ] All Queries created (GetUserNotifications, etc.)
- [ ] NotificationDto created
- [ ] INotificationRepository interface created
- [ ] NotificationRepository implementation complete
- [ ] NotificationsController complete
- [ ] DbContext updated
- [ ] Dependency Injection updated
- [ ] Database migration applied
- [ ] Unit tests written and passing
- [ ] Integration tests written and passing

---

**Next**: Week 2 - Follow Feature & Advanced Search Implementation

