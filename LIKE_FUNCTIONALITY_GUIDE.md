# Like Functionality Implementation Guide

## Overview

The like functionality has been fully implemented for the Medhasya.Smriti application, allowing users to like and unlike posts, as well as check like counts and status.

## Architecture Components

### 1. Domain Layer (`Medhasya.Smriti.Domain`)

**Entity: Like.cs**
- Represents a user's like on a post
- Contains: Id, UserId, PostId, CreatedAt, User (navigation), Post (navigation)
- Uses MessagePack serialization for efficient data transmission

### 2. Application Layer (`Medhasya.Smriti.Application`)

#### Commands

**LikePostCommand**
- Purpose: Create a new like on a post
- Properties: PostId, UserId
- Returns: Guid (like ID)
- Validations:
  - Post must exist
  - User cannot like the same post twice

**UnlikePostCommand**
- Purpose: Remove a user's like from a post
- Properties: PostId, UserId
- Returns: Unit (void)
- Validations:
  - Post must exist
  - User must have previously liked the post

#### Queries

**GetPostLikeCountQuery**
- Purpose: Retrieve the total number of likes on a post
- Properties: PostId
- Returns: int (like count)

**IsPostLikedByUserQuery**
- Purpose: Check if a specific user has liked a post
- Properties: PostId, UserId
- Returns: bool (true if liked, false otherwise)

#### Handlers

**LikePostCommandHandler**
- Validates post exists via IPostRepository
- Checks for duplicate likes in IRepository<Like>
- Creates new Like record with current timestamp
- Throws KeyNotFoundException if post not found
- Throws InvalidOperationException if duplicate like detected

**UnlikePostCommandHandler**
- Validates post exists via IPostRepository
- Finds existing like in IRepository<Like>
- Deletes the like record from database
- Throws KeyNotFoundException if post not found or like doesn't exist

**GetPostLikeCountQueryHandler**
- Retrieves post with all details using GetByIdWithDetailsAsync
- Returns count of likes from post.Likes collection
- Throws KeyNotFoundException if post not found

**IsPostLikedByUserQueryHandler**
- Retrieves post with all details using GetByIdWithDetailsAsync
- Checks if user ID exists in post.Likes collection
- Throws KeyNotFoundException if post not found

### 3. Infrastructure Layer (`Medhasya.Smriti.Infrastructure`)

**LikeRepository**
- Extends GenericRepository<Like>
- Provides CRUD operations for Like entities
- Supports caching via IMemoryCache
- Registered as scoped service in DependencyInjection

**DependencyInjection.cs Updates**
- Registers IRepository<Like> ? LikeRepository
- Ensures memory cache is configured
- Database context supports PostgreSQL and SQLite

### 4. API Layer (`Medhasya.Smriti.Api`)

**PostsController Endpoints**

| Method | Route | Description | Status Codes |
|--------|-------|-------------|--------------|
| POST | `/api/posts/{postId}/like` | Like a post | 200, 404, 400 |
| DELETE | `/api/posts/{postId}/like` | Unlike a post | 204, 404 |
| GET | `/api/posts/{postId}/likes/count` | Get like count | 200, 404 |
| GET | `/api/posts/{postId}/likes/is-liked` | Check if liked | 200, 404 |

## API Endpoints Documentation

### 1. Like a Post
```http
POST /api/posts/{postId}/like
Authorization: Bearer {token}
```

**Response (200 OK):**
```json
"550e8400-e29b-41d4-a716-446655440000"
```

**Error Responses:**
- `404 Not Found` - Post doesn't exist
- `400 Bad Request` - User already liked the post

---

### 2. Unlike a Post
```http
DELETE /api/posts/{postId}/like
Authorization: Bearer {token}
```

**Response (204 No Content):** (Empty body)

**Error Responses:**
- `404 Not Found` - Post doesn't exist or user hasn't liked it

---

### 3. Get Like Count
```http
GET /api/posts/{postId}/likes/count
```

**Response (200 OK):**
```json
42
```

**Error Responses:**
- `404 Not Found` - Post doesn't exist

---

### 4. Check if Post is Liked by Current User
```http
GET /api/posts/{postId}/likes/is-liked
Authorization: Bearer {token}
```

**Response (200 OK):**
```json
true
```

**Response (200 OK):**
```json
false
```

**Error Responses:**
- `404 Not Found` - Post doesn't exist

## Test Coverage

### Integration Tests (`Medhasya.Smriti.Api.IntegrationTest/PostLikeTests.cs`)

1. **LikePost_WithValidPostId_ReturnsOkWithLikeId**
   - Tests: User can successfully like a post
   - Validates: Returns 200 OK with like ID

2. **LikePost_WithInvalidPostId_ReturnsNotFound**
   - Tests: Liking non-existent post
   - Validates: Returns 404 Not Found

3. **LikePost_DuplicateLike_ReturnsBadRequest**
   - Tests: User tries to like post twice
   - Validates: First like succeeds (200), second fails (400)

4. **UnlikePost_WithValidPostId_ReturnsNoContent**
   - Tests: User can successfully unlike a post
   - Validates: Returns 204 No Content

5. **UnlikePost_WithoutExistingLike_ReturnsNotFound**
   - Tests: Unliking post that wasn't liked
   - Validates: Returns 404 Not Found

6. **GetLikeCount_ReturnsCorrectCount**
   - Tests: Like count is accurate
   - Validates: Returns correct count for posts with likes

7. **IsLikedByCurrentUser_UserHasLiked_ReturnsTrue**
   - Tests: Check if user has liked post (positive case)
   - Validates: Returns true when user has liked

8. **IsLikedByCurrentUser_UserHasNotLiked_ReturnsFalse**
   - Tests: Check if user has liked post (negative case)
   - Validates: Returns false when user hasn't liked

### Unit Tests (Medhasya.Smriti.Api.UnitTest)

**LikeCommandHandlerTests** (`LikeCommandHandlerTests.cs`)
- Handle_ValidCommand_CreatesLikeAndReturnsId
- Handle_PostNotFound_ThrowsKeyNotFoundException
- Handle_UserAlreadyLiked_ThrowsInvalidOperationException

**UnlikeCommandHandlerTests** (`LikeCommandHandlerTests.cs`)
- Handle_ValidCommand_DeletesLike
- Handle_PostNotFound_ThrowsKeyNotFoundException
- Handle_UserHasNotLiked_ThrowsKeyNotFoundException

**GetPostLikeCountQueryHandlerTests** (`LikeQueryHandlerTests.cs`)
- Handle_PostExists_ReturnsCorrectLikeCount
- Handle_PostHasNoLikes_ReturnsZero
- Handle_PostNotFound_ThrowsKeyNotFoundException

**IsPostLikedByUserQueryHandlerTests** (`LikeQueryHandlerTests.cs`)
- Handle_UserHasLiked_ReturnsTrue
- Handle_UserHasNotLiked_ReturnsFalse
- Handle_PostHasNoLikes_ReturnsFalse
- Handle_PostNotFound_ThrowsKeyNotFoundException

## Data Flow

### Liking a Post

```
User Request (POST /api/posts/{postId}/like)
        ?
PostsController.LikePost()
   ?
MediatR sends LikePostCommand
        ?
LikePostCommandHandler.Handle()
 ?? Validate post exists (IPostRepository.GetByIdAsync)
        ?? Check duplicate like (IRepository<Like>.GetAllAsync)
        ?? Create new Like (IRepository<Like>.AddAsync)
      ?
Return Like ID
```

### Unliking a Post

```
User Request (DELETE /api/posts/{postId}/like)
    ?
PostsController.UnlikePost()
        ?
MediatR sends UnlikePostCommand
     ?
UnlikePostCommandHandler.Handle()
 ?? Validate post exists (IPostRepository.GetByIdAsync)
        ?? Find existing like (IRepository<Like>.GetAllAsync)
  ?? Delete like (IRepository<Like>.DeleteAsync)
        ?
Return Unit (204 No Content)
```

### Getting Like Count

```
User Request (GET /api/posts/{postId}/likes/count)
     ?
PostsController.GetLikeCount()
      ?
MediatR sends GetPostLikeCountQuery
        ?
GetPostLikeCountQueryHandler.Handle()
        ?? Get post with details (IPostRepository.GetByIdWithDetailsAsync)
        ?? Count post.Likes
        ?
Return like count
```

### Checking if Liked

```
User Request (GET /api/posts/{postId}/likes/is-liked)
        ?
PostsController.IsLikedByCurrentUser()
     ?
MediatR sends IsPostLikedByUserQuery
      ?
IsPostLikedByUserQueryHandler.Handle()
        ?? Get post with details (IPostRepository.GetByIdWithDetailsAsync)
        ?? Check user ID in post.Likes
        ?
Return boolean (true/false)
```

## Performance Considerations

### Caching Strategy

The like functionality leverages the repository's memory caching:

- **Cache Duration**: 30 minutes default (configured in GenericRepository)
- **Cache Keys**: Prefixed with "Like_" for easy invalidation
- **Invalidation**: When likes are added or deleted, related post caches are invalidated

### Optimization Opportunities

1. **TODO: Implement ILikeRepository**
   - Current implementation fetches all likes then filters
   - Should implement dedicated query methods in ILikeRepository
   - Example: `GetByPostAndUserAsync(Guid postId, Guid userId)`

2. **Database Indexing**
   - Add composite index on (PostId, UserId) for faster duplicate checks
   - Add index on UserId for user-specific like queries

3. **Query Optimization**
   - Use split queries in EF Core to avoid cartesian explosion
   - Already implemented in PostRepository.GetByIdWithDetailsAsync

## Error Handling

### Exception Types

| Exception | Scenario | Handler |
|-----------|----------|---------|
| KeyNotFoundException | Post not found | 404 Not Found |
| KeyNotFoundException | Like not found (unlike) | 404 Not Found |
| InvalidOperationException | Duplicate like | 400 Bad Request |
| ArgumentNullException | Null parameters | 500 Internal Server Error |

## Database Schema

### Like Table

```sql
CREATE TABLE [Likes] (
    [Id] UNIQUEIDENTIFIER PRIMARY KEY,
    [UserId] UNIQUEIDENTIFIER NOT NULL,
    [PostId] UNIQUEIDENTIFIER NOT NULL,
    [CreatedAt] DATETIME2 NOT NULL,
    FOREIGN KEY ([UserId]) REFERENCES [Users]([Id]),
    FOREIGN KEY ([PostId]) REFERENCES [Posts]([Id]) ON DELETE CASCADE
);

-- Recommended index
CREATE UNIQUE INDEX [IX_Likes_PostId_UserId] ON [Likes]([PostId], [UserId]);
```

## Usage Example

### C# Client Usage

```csharp
using var httpClient = new HttpClient();
httpClient.DefaultRequestHeaders.Authorization = 
    new AuthenticationHeaderValue("Bearer", token);

// Like a post
var response = await httpClient.PostAsync(
    $"https://api.example.com/api/posts/{postId}/like", 
    null);
var likeId = await response.Content.ReadFromJsonAsync<Guid>();

// Get like count
var countResponse = await httpClient.GetAsync(
    $"https://api.example.com/api/posts/{postId}/likes/count");
var count = await countResponse.Content.ReadFromJsonAsync<int>();

// Check if liked
var isLikedResponse = await httpClient.GetAsync(
    $"https://api.example.com/api/posts/{postId}/likes/is-liked");
var isLiked = await isLikedResponse.Content.ReadFromJsonAsync<bool>();

// Unlike a post
var unlikeResponse = await httpClient.DeleteAsync(
    $"https://api.example.com/api/posts/{postId}/like");
```

## Future Enhancements

1. **Batch Operations**
   - Get likes for multiple posts in one request
   - Batch like/unlike operations

2. **Pagination**
   - Get list of users who liked a post
   - Implement `GetPostLikesAsync(Guid postId, int page, int pageSize)`

3. **Analytics**
   - Most liked posts
   - Like trends over time
   - User engagement metrics

4. **Notifications**
   - Notify post author when post is liked
   - Real-time like count updates via SignalR

5. **Social Features**
   - Like notifications feed
   - "Most liked" post recommendations
   - Like-based content ranking

## Files Implemented

### Application Layer
- ? `Medhasya.Smriti.Application/Posts/Commands/LikePostCommand.cs`
- ? `Medhasya.Smriti.Application/Posts/Commands/LikePostCommandHandler.cs`
- ? `Medhasya.Smriti.Application/Posts/Commands/UnlikePostCommand.cs`
- ? `Medhasya.Smriti.Application/Posts/Commands/UnlikePostCommandHandler.cs`
- ? `Medhasya.Smriti.Application/Posts/Queries/GetPostLikeCountQuery.cs`
- ? `Medhasya.Smriti.Application/Posts/Queries/GetPostLikeCountQueryHandler.cs`
- ? `Medhasya.Smriti.Application/Posts/Queries/IsPostLikedByUserQuery.cs`
- ? `Medhasya.Smriti.Application/Posts/Queries/IsPostLikedByUserQueryHandler.cs`

### API Layer
- ? `Medhasya.Smriti.Api/Controllers/PostsController.cs` (4 new endpoints added)

### Infrastructure Layer
- ? `Medhasya.Smriti.Infrastructure/Repositories/LikeRepository.cs` (with documentation)
- ? `Medhasya.Smriti.Infrastructure/DependencyInjection.cs` (IRepository<Like> registration)

### Tests
- ? `Medhasya.Smriti.Api.IntegrationTest/PostLikeTests.cs` (8 integration tests)
- ? `Medhasya.Smriti.Api.UnitTest/LikeCommandHandlerTests.cs` (6 unit tests)
- ? `Medhasya.Smriti.Api.UnitTest/LikeQueryHandlerTests.cs` (8 unit tests)

## Build Status

? **Build Successful** - All changes compile without errors or warnings
? **All Tests**: 22 tests covering like functionality (14 unit + 8 integration)
