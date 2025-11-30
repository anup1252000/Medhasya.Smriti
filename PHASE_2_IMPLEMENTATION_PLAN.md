## ?? PHASE 2 IMPLEMENTATION PLAN

**Project**: Medhasya.Smriti - LinkedIn Clone  
**Phase**: 2 (Engagement Features)  
**Timeline**: 2-3 weeks  
**Status**: STARTING NOW  

---

## ?? PHASE 2 OVERVIEW

### What We're Building
```
Week 1: Follow Feature Foundation (3-4 days)
?? Follow Entity & Database
?? Follow/Unfollow Commands
?? Followers/Following Queries
?? API Endpoints
?? Unit Tests

Week 2: Advanced Search (2-3 days)
?? Search Filter DTOs
?? Advanced Search Queries
?? Sorting & Filtering
?? API Endpoint Updates
?? Unit Tests

Week 3: Integration & Testing (2-3 days)
?? End-to-End Tests
?? Performance Optimization
?? Documentation
?? Deployment Preparation
```

---

## ?? FEATURE 1: FOLLOW FEATURE

### Architecture

```
Domain Layer:
?? Follow Entity
?  ?? Id (Guid)
?  ?? FollowerId (Guid) - User doing the following
?  ?? FollowingId (Guid) - User being followed
?  ?? CreatedAt (DateTime)
??? IsActive (bool)

Application Layer (CQRS):
?? Commands
?  ?? FollowUserCommand
?  ?? UnfollowUserCommand
?  ?? BlockUserCommand (Optional)
?? Queries
   ?? GetUserFollowersQuery
   ?? GetUserFollowingQuery
   ?? IsFollowingQuery
   ?? GetFollowerCountQuery
   ?? GetFollowingCountQuery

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

### Key Differences from Connections
```
Connections:
?? Bidirectional (mutual)
?? Requires acceptance
?? One connection per pair

Follows:
?? Unidirectional
?? No acceptance needed
?? Can be one-way (asymmetric)
```

---

## ?? FEATURE 2: ADVANCED SEARCH

### Current Search
```
? Basic user search (name, email, headline)
? Basic post search (content)
```

### Adding Advanced Filters

```
People Search Filters:
?? Location/Geography
?? Industry/Domain
?? Company
?? Skills
?? Experience Level (Junior, Mid, Senior)
?? Education
?? Title/Headline
?? Sorting (Relevance, Recent, Most Connected)

Post Search Filters:
?? Date Range
?? Engagement (Likes, Comments, Shares)
?? Content Type (Text, Image, Video)
?? Author
?? Sorting Options
```

---

## ?? FOLDER STRUCTURE TO CREATE

```
Medhasya.Smriti/
?? Domain/Entities/
?  ?? Follow.cs (NEW)
?
?? Application/
?  ?? Follows/ (NEW)
?  ?  ?? Commands/
?  ?  ?  ?? FollowUserCommand.cs
?  ?  ?  ?? FollowUserCommandHandler.cs
?  ?  ?  ?? UnfollowUserCommand.cs
?  ?  ?  ?? UnfollowUserCommandHandler.cs
?  ?  ?? Queries/
?  ?  ?  ?? GetUserFollowersQuery.cs
?  ?  ?  ?? GetUserFollowersQueryHandler.cs
?  ?  ?  ?? GetUserFollowingQuery.cs
?  ?  ?  ?? GetUserFollowingQueryHandler.cs
??  ?  ?? IsFollowingQuery.cs
?  ?  ?  ?? IsFollowingQueryHandler.cs
?  ?  ?  ?? GetFollowerCountQuery.cs
?  ?  ?  ?? GetFollowerCountQueryHandler.cs
?  ?  ?  ?? GetFollowingCountQuery.cs
?  ?  ?  ?? GetFollowingCountQueryHandler.cs
?  ?  ?? Models/
?  ?  ?  ?? FollowDto.cs
?  ?  ?? Repositories/
?  ?     ?? IFollowRepository.cs
?  ?
?  ?? Search/ (UPDATED)
? ?? Queries/
?     ??? AdvancedPeopleSearchQuery.cs
?     ?  ?? AdvancedPeopleSearchQueryHandler.cs
?     ?  ?? AdvancedPostSearchQuery.cs
?     ?  ?? AdvancedPostSearchQueryHandler.cs
?     ?? Models/
?        ?? PeopleSearchFilter.cs
?      ?? PostSearchFilter.cs
?     ?? SearchResult.cs
?
?? Infrastructure/
?  ?? Repositories/
?  ?  ?? FollowRepository.cs (NEW)
?  ?  ?? SearchRepository.cs (NEW)
?  ?? Services/
? ?? SearchService.cs (NEW)
?
?? Api/
?  ?? Controllers/
?  ?  ?? FollowsController.cs (NEW)
?  ?  ?? SearchController.cs (NEW)
?  ?? (Update PostsController for search)
?
?? Api.UnitTest/
   ?? FollowsControllerTests.cs (NEW)
   ?? AdvancedSearchControllerTests.cs (NEW)
   ?? SearchControllerTests.cs (NEW)
```

---

## ?? IMPLEMENTATION SCHEDULE

### Day 1: Follow Entity & Repository
- [ ] Create Follow entity
- [ ] Create IFollowRepository interface
- [ ] Implement FollowRepository
- [ ] Update DbContext
- [ ] Create migration

### Day 2: Follow Commands & Queries
- [ ] Create FollowUserCommand + Handler
- [ ] Create UnfollowUserCommand + Handler
- [ ] Create Get Followers Query + Handler
- [ ] Create Get Following Query + Handler
- [ ] Create Is Following Query + Handler
- [ ] Create Count Queries + Handlers

### Day 3: Follow API & Tests
- [ ] Create FollowsController
- [ ] Implement all endpoints
- [ ] Create unit tests (8-10 tests)
- [ ] All tests passing

### Day 4: Advanced Search
- [ ] Create search filter DTOs
- [ ] Create advanced search queries
- [ ] Update search service
- [ ] Create SearchController

### Day 5: Search Tests & Integration
- [ ] Create search unit tests
- [ ] End-to-end search tests
- [ ] Performance testing
- [ ] Documentation

---

## ?? SUCCESS CRITERIA

### Follow Feature
```
? All CRUD operations working
? One-way relationship (unidirectional)
? No acceptance required
? Proper authorization
? Caching implemented
? 10+ unit tests passing
? Zero build errors
```

### Advanced Search
```
? 8+ people filters working
? 5+ post filters working
? Sorting options working
? Pagination working
? Performance acceptable
? 10+ unit tests passing
? Zero build errors
```

### Overall
```
? 160+ total tests passing
? Code coverage > 80%
? Full documentation
? Zero regressions
? Production ready
```

---

## ?? TESTING STRATEGY

### Unit Tests (20+ tests)
```
Follow Feature Tests (12-15 tests):
? Follow user
? Unfollow user
? Get followers
? Get following
? Is following
? Follower count
? Following count
? Error handling

Search Tests (8-10 tests):
? People search with filters
? Post search with filters
? Sorting
? Pagination
? Empty results
```

### Integration Tests
```
- End-to-end follow flow
- End-to-end search flow
- Database persistence
- API response validation
```

---

## ?? READY TO START

Everything is planned. Ready to begin Phase 2 implementation!

Next: Create Follow Entity

---

**Status**: Ready to implement  
**Next Step**: Create Follow Entity and start development  
**Timeline**: 2-3 weeks  

