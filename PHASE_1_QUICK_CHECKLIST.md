## ?? PHASE 1 QUICK ACTION - START NOW!

**Task**: Implement Notifications System (Week 1)  
**Estimated Time**: 5-6 days  
**Difficulty**: Medium  

---

## ? YOUR IMMEDIATE CHECKLIST

### TODAY - FILES TO CREATE

1. **Create Notification Entity**
   ```
   Medhasya.Smriti.Domain/Entities/Notification.cs
   ```

2. **Create Notification Commands**
   ```
   Medhasya.Smriti.Application/Notifications/Commands/CreateNotificationCommand.cs
   Medhasya.Smriti.Application/Notifications/Commands/CreateNotificationCommandHandler.cs
   Medhasya.Smriti.Application/Notifications/Commands/MarkAsReadCommand.cs
   Medhasya.Smriti.Application/Notifications/Commands/MarkAsReadCommandHandler.cs
   ```

3. **Create Notification Queries**
   ```
   Medhasya.Smriti.Application/Notifications/Queries/GetUserNotificationsQuery.cs
   Medhasya.Smriti.Application/Notifications/Queries/GetUserNotificationsQueryHandler.cs
   ```

4. **Create NotificationDto**
 ```
   Medhasya.Smriti.Application/Notifications/Models/NotificationDto.cs
   ```

### TOMORROW

5. **Create Repository Interface & Implementation**
   ```
   Medhasya.Smriti.Application/Repositories/INotificationRepository.cs
   Medhasya.Smriti.Infrastructure/Repositories/NotificationRepository.cs
   ```

6. **Update DbContext**
   ```
   Medhasya.Smriti.Infrastructure/Persistence/ApplicationDbContext.cs
   ```

7. **Update Dependency Injection**
   ```
   Medhasya.Smriti.Infrastructure/DependencyInjection.cs
   ```

### DAY 3

8. **Create Database Migration**
   ```powershell
   dotnet ef migrations add AddNotificationsTable -p Medhasya.Smriti.Infrastructure
   dotnet ef database update -p Medhasya.Smriti.Infrastructure
 ```

9. **Create API Controller**
   ```
   Medhasya.Smriti.Api/Controllers/NotificationsController.cs
   ```

### DAY 4-5

10. **Write Unit Tests**
    ```
    Medhasya.Smriti.Api.UnitTest/NotificationsControllerTests.cs
    Medhasya.Smriti.Api.UnitTest/NotificationServiceTests.cs
    ```

11. **Write Integration Tests**
    ```
    Medhasya.Smriti.Api.IntegrationTest/NotificationsControllerTests.cs
    ```

### DAY 6

12. **Testing & Refinement**
    - Run all tests
    - Fix any issues
 - Code review
    - Merge to develop

---

## ?? DATABASE MIGRATION SQL

```sql
CREATE TABLE Notifications (
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    UserId UNIQUEIDENTIFIER NOT NULL,
    Type NVARCHAR(50) NOT NULL,
    Title NVARCHAR(200) NOT NULL,
    Message NVARCHAR(MAX) NOT NULL,
    Data NVARCHAR(MAX),
    RelatedEntityId UNIQUEIDENTIFIER,
    IsRead BIT DEFAULT 0,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    ReadAt DATETIME2 NULL,
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE,
    INDEX idx_user_created (UserId, CreatedAt DESC),
    INDEX idx_user_unread (UserId, IsRead)
);
```

---

## ?? DEPENDENCY INJECTION TO ADD

```csharp
// In DependencyInjection.cs
services.AddScoped<INotificationRepository, NotificationRepository>();
```

---

## ?? API ENDPOINTS

```
GET    /api/notifications/{userId}     - Get user notifications
GET    /api/notifications/{userId}/unread-count         - Get unread count
PUT    /api/notifications/{notificationId}/read     - Mark as read
PUT    /api/notifications/mark-all-read                 - Mark all as read
DELETE /api/notifications/{notificationId}      - Delete notification
DELETE /api/notifications/{userId}/delete-all         - Delete all
```

---

## ?? TEST COMMANDS

```powershell
# Build
dotnet build

# Create migration
dotnet ef migrations add AddNotificationsTable -p Medhasya.Smriti.Infrastructure

# Update database
dotnet ef database update -p Medhasya.Smriti.Infrastructure

# Run unit tests
dotnet test Medhasya.Smriti.Api.UnitTest

# Run integration tests
dotnet test Medhasya.Smriti.Api.IntegrationTest
```

---

## ? FOLLOW THESE PATTERNS

### Notification Types (Use These)
```
"ConnectionRequest" - Someone wants to connect
"Like" - Someone liked your post
"Comment" - Someone commented on your post
"Share" - Someone shared your post
"Endorsement" - Someone endorsed your skill
"Recommendation" - Someone recommended you
"Message" - Someone sent you a message
"Milestone" - Achievement unlocked
```

### Data JSON Structure (Example)
```json
{
  "sourceUserId": "user-id",
  "sourceName": "John Doe",
  "postId": "post-id",
  "commentId": "comment-id",
  "likeCount": 5
}
```

---

## ?? SUCCESS CRITERIA

- [ ] All files created without errors
- [ ] Database migration applied successfully
- [ ] API endpoints return correct responses
- [ ] Unit tests pass (100%)
- [ ] Integration tests pass
- [ ] No build errors or warnings
- [ ] Code review passed
- [ ] Merged to develop branch

---

## ?? QUICK REFERENCE

**Entity**: Notification  
**Repository**: INotificationRepository / NotificationRepository  
**Controller**: NotificationsController  
**Tests**: NotificationsControllerTests  
**Migration**: AddNotificationsTable  

---

**Ready?** Start with creating the Notification Entity in `Medhasya.Smriti.Domain/Entities/Notification.cs`

Then follow the detailed guide in `PHASE_1_WEEK1_NOTIFICATIONS_DETAILED.md`

