## ?? PHASE 1 - START HERE (YOUR NEXT STEPS)

**What**: Implement Notifications System, Follow Feature, & Advanced Search  
**When**: Start immediately  
**Timeline**: 2-3 weeks  
**Status**: ? READY TO START  

---

## ?? YOUR IMMEDIATE ACTIONS (DO THESE NOW!)

### ACTION 1: Create Notification Entity
**File**: `Medhasya.Smriti.Domain/Entities/Notification.cs`

```csharp
using System;

namespace Medhasya.Smriti.Domain.Entities;

public class Notification
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public string Type { get; set; } = string.Empty; // e.g., "Like", "Comment", "ConnectionRequest"
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? Data { get; set; } // JSON data
    public Guid? RelatedEntityId { get; set; }
    public bool IsRead { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReadAt { get; set; }
    
    public User User { get; set; } = null!;
}
```

**? Done?** Move to ACTION 2

---

### ACTION 2: Create Commands Directory & Files

**Directory**: `Medhasya.Smriti.Application/Notifications/Commands/`

**File 1**: `CreateNotificationCommand.cs`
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

**File 2**: `CreateNotificationCommandHandler.cs`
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

**? Done?** Continue...

---

### ACTION 3: Create Queries Directory & Files

**Directory**: `Medhasya.Smriti.Application/Notifications/Queries/`

**File**: `GetUserNotificationsQuery.cs`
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

---

### ACTION 4: Create DTO

**Directory**: `Medhasya.Smriti.Application/Notifications/Models/`

**File**: `NotificationDto.cs`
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

### ACTION 5: Create Repository Interface

**Directory**: `Medhasya.Smriti.Application/Repositories/`

**File**: `INotificationRepository.cs`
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

### ACTION 6: Implement Repository

**Directory**: `Medhasya.Smriti.Infrastructure/Repositories/`

**File**: `NotificationRepository.cs`

See detailed implementation in `PHASE_1_WEEK1_NOTIFICATIONS_DETAILED.md`

---

### ACTION 7: Create API Controller

**Directory**: `Medhasya.Smriti.Api/Controllers/`

**File**: `NotificationsController.cs`

See detailed implementation in `PHASE_1_WEEK1_NOTIFICATIONS_DETAILED.md`

---

### ACTION 8: Update DbContext

**File**: `Medhasya.Smriti.Infrastructure/Persistence/ApplicationDbContext.cs`

Add:
```csharp
public DbSet<Notification> Notifications { get; set; }
```

In `OnModelCreating()`:
```csharp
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
    
    entity.HasIndex(e => new { e.UserId, e.CreatedAt });
    entity.HasIndex(e => new { e.UserId, e.IsRead });
});
```

---

### ACTION 9: Update Dependency Injection

**File**: `Medhasya.Smriti.Infrastructure/DependencyInjection.cs`

Add to `AddInfrastructureServices()`:
```csharp
services.AddScoped<INotificationRepository, NotificationRepository>();
```

---

### ACTION 10: Create Database Migration

```powershell
dotnet ef migrations add AddNotificationsTable -p Medhasya.Smriti.Infrastructure
dotnet ef database update -p Medhasya.Smriti.Infrastructure
```

---

## ?? COMPREHENSIVE CHECKLIST

### Day 1-2: Foundation
- [ ] Notification Entity created
- [ ] CreateNotificationCommand & Handler
- [ ] GetUserNotificationsQuery & Handler
- [ ] MarkAsReadCommand & Handler
- [ ] NotificationDto created
- [ ] INotificationRepository interface

### Day 3: Infrastructure
- [ ] NotificationRepository implemented
- [ ] DbContext updated
- [ ] DependencyInjection updated
- [ ] Database migration created & applied

### Day 4: API
- [ ] NotificationsController created
- [ ] GET /api/notifications/{userId}
- [ ] PUT /api/notifications/{id}/read
- [ ] DELETE /api/notifications/{id}

### Day 5: Tests
- [ ] Unit tests for controller
- [ ] Unit tests for commands/queries
- [ ] Integration tests
- [ ] All tests passing

### Day 6: Polish
- [ ] Code review
- [ ] Documentation
- [ ] Swagger documentation
- [ ] Merge to develop

---

## ?? FOLLOW-UP FEATURES (Week 2-3)

After completing notifications, move to:
1. **Follow Feature** (Similar pattern to notifications)
2. **Advanced Search** (Extend existing search)

---

## ?? COMPLETE DOCUMENTATION

All detailed code is in:
- `PHASE_1_WEEK1_NOTIFICATIONS_DETAILED.md` ? DETAILED CODE
- `PHASE_1_MASTER_GUIDE.md` ? FULL OVERVIEW
- `PHASE_1_QUICK_CHECKLIST.md` ? QUICK REFERENCE

---

## ? READY TO START?

**Option 1**: Create files manually following this guide  
**Option 2**: Use the detailed guide with copy-paste code  
**Option 3**: Ask me to create the files for you  

---

**Status**: ? EVERYTHING IS PLANNED  
**Next**: Start creating Notification Entity  
**Questions?**: Refer to detailed guides above  

?? **YOU GOT THIS! BEGIN NOW!** ??

