## ?? PHASE 1 IMPLEMENTATION - NOTIFICATIONS, FOLLOW & ADVANCED SEARCH

**Timeline**: 2-3 weeks  
**Priority**: HIGH  
**Status**: STARTING NOW  

---

## ?? PHASE 1 OVERVIEW

### What We're Building
```
Week 1: Notifications System Foundation
?? Notification Entity & Repository
?? Notification Service
?? Notification API Endpoints
?? Basic Email Service

Week 2: Follow Feature & Advanced Search
?? Follow Entity & Repository
?? Follow Service & API
?? Advanced Search Filters
?? Search Optimization

Week 3: Integration & Testing
?? Unit Tests
?? Integration Tests
?? Performance Optimization
?? Documentation
```

---

## ?? FEATURE 1: NOTIFICATIONS SYSTEM

### Architecture

```
Domain Layer:
?? Notification Entity
?  ?? Id (Guid)
?  ?? UserId (Guid)
?  ?? Type (ConnectionRequest, Like, Comment, Message, etc.)
?  ?? Title (string)
?  ?? Message (string)
?  ?? Data (JSON - dynamic data)
?  ?? RelatedEntityId (Guid - post, comment, etc.)
?  ?? IsRead (bool)
?  ?? CreatedAt (DateTime)
?  ?? ReadAt (DateTime?)

Application Layer (CQRS):
?? Commands
?  ?? CreateNotificationCommand
?  ?? MarkAsReadCommand
?  ?? MarkAllAsReadCommand
?  ?? DeleteNotificationCommand
?  ?? DeleteAllNotificationsCommand
?? Queries
   ?? GetUserNotificationsQuery
   ?? GetUnreadNotificationsQuery
   ?? GetNotificationByIdQuery

Infrastructure Layer:
?? NotificationRepository
?? NotificationService
?? EmailNotificationService
?? NotificationMapper

API Layer:
?? NotificationsController
?? Endpoints:
?  ?? GET /api/notifications
?  ?? GET /api/notifications/unread
?  ?? PUT /api/notifications/{id}/read
?  ?? DELETE /api/notifications/{id}
?  ?? POST /api/notifications/mark-all-read
```

### Implementation Steps

**Step 1: Create Domain Entity**
```csharp
// Medhasya.Smriti.Domain/Entities/Notification.cs
public class Notification
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Type { get; set; } // ConnectionRequest, Like, Comment, etc.
public string Title { get; set; }
    public string Message { get; set; }
    public string? Data { get; set; } // JSON
 public Guid? RelatedEntityId { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ReadAt { get; set; }
    
    // Navigation
    public User User { get; set; } = null!;
}
```

**Step 2: Create Commands & Queries**
```csharp
// CQRS Commands
CreateNotificationCommand
MarkAsReadCommand
MarkAllAsReadCommand
DeleteNotificationCommand

// CQRS Queries
GetUserNotificationsQuery
GetUnreadNotificationsQuery
GetNotificationByIdQuery
```

**Step 3: Create Repository**
```csharp
// Interface: INotificationRepository
// Implementation: NotificationRepository
```

**Step 4: Create Service**
```csharp
// NotificationService - Business Logic
// EmailNotificationService - Email Notifications
```

**Step 5: Create API Controller**
```csharp
// NotificationsController
```

---

## ?? FEATURE 2: FOLLOW FEATURE

### Architecture

```
Domain Layer:
?? Follow Entity
?  ?? Id (Guid)
?  ?? FollowerId (Guid) - User doing the following
?  ?? FollowingId (Guid) - User being followed
?  ?? CreatedAt (DateTime)
?  ?? IsActive (bool)

Application Layer (CQRS):
?? Commands
?  ?? FollowUserCommand
?  ?? UnfollowUserCommand
?  ?? BlockUserCommand
?? Queries
   ?? GetUserFollowersQuery
   ?? GetUserFollowingQuery
   ?? IsFollowingQuery
   ?? GetFollowerCountQuery

Infrastructure Layer:
?? FollowRepository
?? FollowService
?? FollowMapper

API Layer:
?? FollowsController
?? Endpoints:
?  ?? POST /api/follows/{userId}
?  ?? DELETE /api/follows/{userId}
?  ?? GET /api/follows/followers/{userId}
?  ?? GET /api/follows/following/{userId}
?  ?? GET /api/follows/is-following/{userId}
?  ?? GET /api/follows/count/{userId}
```

### Implementation Steps

**Step 1: Create Domain Entity**
```csharp
public class Follow
{
    public Guid Id { get; set; }
    public Guid FollowerId { get; set; }
    public Guid FollowingId { get; set; }
    public DateTime CreatedAt { get; set; }
public bool IsActive { get; set; }
    
    // Navigation
    public User Follower { get; set; } = null!;
    public User Following { get; set; } = null!;
}
```

**Step 2: Create Commands & Queries**
```csharp
FollowUserCommand
UnfollowUserCommand
GetUserFollowersQuery
GetUserFollowingQuery
IsFollowingQuery
```

**Step 3: Create Repository & Service**

**Step 4: Create API Controller**

---

## ?? FEATURE 3: ADVANCED SEARCH FILTERS

### Current Search
```
? Basic user search (name, email, headline)
? Basic post search (content)
```

### Adding Advanced Filters

```
People Search:
?? Location Filter
?? Industry/Domain Filter
?? Company Filter
?? Skills Filter
?? Experience Level (Junior, Mid, Senior)
?? Education Filter
?? Sorting (Relevance, Recent, Most Connected)

Post Search:
?? Date Range Filter
?? Engagement Filter (Likes, Comments, Shares)
?? Content Type (Text, Image, Video)
?? Author Filter
?? Sorting Options
```

### Implementation

**Step 1: Create Search Filter DTOs**
```csharp
public class PeopleSearchFilter
{
    public string? SearchTerm { get; set; }
    public string? Location { get; set; }
    public string? Industry { get; set; }
    public string? Company { get; set; }
    public List<string>? Skills { get; set; }
    public string? ExperienceLevel { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string SortBy { get; set; } = "Relevance";
}

public class PostSearchFilter
{
    public string? SearchTerm { get; set; }
    public DateTime? StartDate { get; set; }
 public DateTime? EndDate { get; set; }
    public int? MinLikes { get; set; }
    public int? MinComments { get; set; }
  public string? ContentType { get; set; }
    public Guid? AuthorId { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
```

**Step 2: Update Search Queries**
```csharp
AdvancedPeopleSearchQuery
AdvancedPostSearchQuery
```

**Step 3: Update Search Service**

**Step 4: Update Search API Endpoints**

---

## ?? FOLDER STRUCTURE TO CREATE

```
Medhasya.Smriti.Domain/Entities/
?? Notification.cs (NEW)
?? Follow.cs (NEW)

Medhasya.Smriti.Application/
?? Notifications/ (NEW)
?  ?? Commands/
?  ?  ?? CreateNotificationCommand.cs
?  ?  ?? CreateNotificationCommandHandler.cs
?  ?  ?? MarkAsReadCommand.cs
?  ?  ?? MarkAsReadCommandHandler.cs
?  ?  ?? ...
?  ?? Queries/
?  ?  ?? GetUserNotificationsQuery.cs
?  ?  ?? GetUserNotificationsQueryHandler.cs
?  ?  ?? ...
?  ?? Models/
?  ?  ?? NotificationDto.cs
?  ?? Repositories/
? ?? INotificationRepository.cs
?? Follows/ (NEW)
?  ?? Commands/
?  ?  ?? FollowUserCommand.cs
?  ?  ?? FollowUserCommandHandler.cs
?  ?  ?? UnfollowUserCommand.cs
?  ?? Queries/
?  ?  ?? GetUserFollowersQuery.cs
?  ?  ?? GetUserFollowingQuery.cs
?  ?  ?? ...
?  ?? Models/
?  ?  ?? FollowDto.cs
?  ?? Repositories/
?     ?? IFollowRepository.cs
?? Search/ (UPDATE)
   ?? Queries/
   ?  ?? AdvancedPeopleSearchQuery.cs
   ?  ?? AdvancedPostSearchQuery.cs
   ?? Models/
      ?? PeopleSearchFilter.cs
      ?? PostSearchFilter.cs

Medhasya.Smriti.Infrastructure/Repositories/
?? NotificationRepository.cs (NEW)
?? FollowRepository.cs (NEW)

Medhasya.Smriti.Infrastructure/Services/
?? NotificationService.cs (NEW)
?? EmailNotificationService.cs (NEW)

Medhasya.Smriti.Api/Controllers/
?? NotificationsController.cs (NEW)
?? FollowsController.cs (NEW)

Medhasya.Smriti.Api.UnitTest/
?? NotificationsControllerTests.cs (NEW)
?? FollowsControllerTests.cs (NEW)
```

---

## ?? DATABASE MIGRATIONS

### New Tables

```sql
-- Notifications Table
CREATE TABLE Notifications (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
 UserId UNIQUEIDENTIFIER NOT NULL,
    Type NVARCHAR(50) NOT NULL,
    Title NVARCHAR(200) NOT NULL,
    Message NVARCHAR(MAX) NOT NULL,
    Data NVARCHAR(MAX),
    RelatedEntityId UNIQUEIDENTIFIER,
    IsRead BIT DEFAULT 0,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    ReadAt DATETIME2,
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE,
    INDEX idx_user_created (UserId, CreatedAt DESC),
    INDEX idx_user_unread (UserId, IsRead)
);

-- Follows Table
CREATE TABLE Follows (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    FollowerId UNIQUEIDENTIFIER NOT NULL,
    FollowingId UNIQUEIDENTIFIER NOT NULL,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    IsActive BIT DEFAULT 1,
    FOREIGN KEY (FollowerId) REFERENCES Users(Id) ON DELETE CASCADE,
    FOREIGN KEY (FollowingId) REFERENCES Users(Id),
    UNIQUE KEY unique_follow (FollowerId, FollowingId),
    INDEX idx_follower (FollowerId),
    INDEX idx_following (FollowingId)
);
```

---

## ?? IMPLEMENTATION CHECKLIST

### Week 1: Notifications System

- [ ] Create Notification Entity
- [ ] Create Notification Commands
  - [ ] CreateNotificationCommand
  - [ ] MarkAsReadCommand
  - [ ] MarkAllAsReadCommand
  - [ ] DeleteNotificationCommand
- [ ] Create Notification Queries
  - [ ] GetUserNotificationsQuery
  - [ ] GetUnreadNotificationsQuery
  - [ ] GetNotificationByIdQuery
- [ ] Create NotificationRepository
- [ ] Create NotificationService
- [ ] Create EmailNotificationService
- [ ] Create NotificationsController
- [ ] Create Database Migration
- [ ] Add Unit Tests
- [ ] Add Integration Tests

### Week 2: Follow Feature & Advanced Search

- [ ] Create Follow Entity
- [ ] Create Follow Commands
  - [ ] FollowUserCommand
  - [ ] UnfollowUserCommand
- [ ] Create Follow Queries
  - [ ] GetUserFollowersQuery
  - [ ] GetUserFollowingQuery
  - [ ] IsFollowingQuery
  - [ ] GetFollowerCountQuery
- [ ] Create FollowRepository
- [ ] Create FollowService
- [ ] Create FollowsController
- [ ] Create Database Migration (Follows Table)
- [ ] Create Advanced Search Filter DTOs
- [ ] Update Search Queries (Advanced)
- [ ] Update Search Service
- [ ] Update Search API Endpoints
- [ ] Add Unit Tests for Follows
- [ ] Add Unit Tests for Advanced Search
- [ ] Add Integration Tests

### Week 3: Testing & Refinement

- [ ] Run all unit tests
- [ ] Run all integration tests
- [ ] Performance testing
- [ ] Load testing (if needed)
- [ ] Code review
- [ ] Documentation
- [ ] Merge to develop branch

---

## ?? DETAILED IMPLEMENTATION - START HERE

### STEP 1: Create Notification Entity

```csharp
// File: Medhasya.Smriti.Domain/Entities/Notification.cs
```

### STEP 2: Update DbContext

```csharp
// Add DbSet<Notification> to ApplicationDbContext
// Add DbSet<Follow> to ApplicationDbContext
```

### STEP 3: Create EF Core Migration

```powershell
dotnet ef migrations add AddNotificationsAndFollows -p Medhasya.Smriti.Infrastructure
```

### STEP 4: Create Repository Interfaces

```csharp
// INotificationRepository
// IFollowRepository
```

### STEP 5: Implement Repositories

```csharp
// NotificationRepository
// FollowRepository
```

Continue with next steps...

---

## ?? DEPENDENCY INJECTION

Add to DependencyInjection.cs:

```csharp
// Notifications
services.AddScoped<INotificationRepository, NotificationRepository>();
services.AddScoped<INotificationService, NotificationService>();
services.AddScoped<IEmailNotificationService, EmailNotificationService>();

// Follows
services.AddScoped<IFollowRepository, FollowRepository>();
services.AddScoped<IFollowService, FollowService>();

// Search
services.AddScoped<IAdvancedSearchService, AdvancedSearchService>();
```

---

## ?? UNIT TESTS STRUCTURE

```csharp
// NotificationsControllerTests
// FollowsControllerTests
// AdvancedSearchTests

// Each controller test includes:
- Create notification/follow
- Read notification/follow
- Update notification/follow
- Delete notification/follow
- Error handling
- Authorization checks
```

---

## ?? NEXT IMMEDIATE ACTIONS

1. **Start creating entities** in Domain layer
2. **Create database migrations**
3. **Implement repositories** in Infrastructure
4. **Create CQRS commands/queries** in Application
5. **Create API controllers** in Api layer
6. **Write unit tests** in UnitTest project
7. **Write integration tests** in IntegrationTest project

---

## ?? TIME ESTIMATE

```
Notifications System: 5-6 days
?? Entity & Migrations: 1 day
?? Repository & Service: 1.5 days
?? CQRS (Commands/Queries): 1.5 days
?? Controller & API: 1 day
?? Tests: 1 day

Follow Feature: 3-4 days
?? Entity & Migrations: 0.5 days
?? Repository & Service: 1 day
?? CQRS (Commands/Queries): 1 day
?? Controller & API: 0.5 days
?? Tests: 0.5 days

Advanced Search: 2-3 days
?? Filter DTOs: 0.5 days
?? Query Updates: 1 day
?? Service Updates: 0.5 days
?? API Updates: 0.5 days
?? Tests: 0.5 days

TOTAL: 10-13 days (2-3 weeks) ?
```

---

**Status**: Ready to implement  
**Next Step**: Start with Step 1 below

