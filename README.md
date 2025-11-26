# Medhasya.Smriti

A modern .NET 9 social networking application built using Clean Architecture principles.

## Architecture Overview

The solution follows Clean Architecture with CQRS pattern, organized into the following projects:

```
??? Medhasya.Smriti.Domain# Core entities and business rules
??? Medhasya.Smriti.Application    # Application logic, interfaces, CQRS handlers
??? Medhasya.Smriti.Infrastructure # Data access, external services implementation
??? Medhasya.Smriti.Api        # REST API endpoints and controllers
??? Medhasya.Smriti.ServiceDefaults  # Shared service configuration
??? Medhasya.Smriti.AppHost         # Application host and configuration
??? Tests
    ??? Medhasya.Smriti.Api.UnitTest
    ??? Medhasya.Smriti.Api.IntegrationTest
```

## Architecture Diagram

```mermaid
graph TD
    A[API Layer] --> B[Application Layer]
    B --> C[Domain Layer]
    B --> D[Infrastructure Layer]
    D --> C
    A --> E[Service Defaults]
    
    subgraph API Layer
    A1[Controllers] --> A2[Middleware]
    A2 --> A3[Formatters]
    end
    
    subgraph Application Layer
        B1[Commands] --> B2[Command Handlers]
B3[Queries] --> B4[Query Handlers]
        B5[Interfaces/Repositories]
    end
    
    subgraph Domain Layer
        C1[Entities] --> C2[Value Objects]
        C2 --> C3[Domain Events]
    end
    
  subgraph Infrastructure Layer
        D1[Repositories] --> D2[DbContext]
        D2 --> D3[Entity Configurations]
    end
```

## Key Features

- **Clean Architecture** with CQRS using MediatR
- **Entity Framework Core** with PostgreSQL/SQLite support
- **Post Management** - Create, read, update, delete posts with pagination
- **Like Functionality** - Like/unlike posts, view like counts, check if post is liked
- **Comment System** - Comment on posts with nested replies
- **Social Connections** - Connect with other users
- **User Profiles** - Manage user information, education, experience, and skills
- **Integration Testing** with in-memory database
- **MessagePack Serialization** for efficient data transmission
- **Authentication & Authorization** with Azure AD support
- **Repository Pattern** for data access abstraction

## Implemented Features

### Posts Management
- ? Create posts with optional media
- ? Retrieve single post or feed (paginated)
- ? Update/Delete posts with authorization checks
- ? Search posts by content and author

### Like Functionality ? (NEW)
- ? Like/Unlike posts
- ? Get like count for posts
- ? Check if current user has liked a post
- ? Duplicate like prevention
- ? Full test coverage (14 unit tests + 8 integration tests)

### Coming Soon
- Comments on posts
- User connections/followers
- User profiles with experience & education
- Skills management
- Real-time notifications via SignalR

## Project Structure

### Domain Layer
Contains enterprise business rules and entities:
- User, Post, Comment, Like entities
- Connection, Education, Experience, Skill entities
- Domain events and business rules
- No dependencies on other projects

### Application Layer
Contains business logic and interfaces:
- CQRS command/query handlers for Posts and Users
- Like functionality commands and queries
- DTOs and mapping
- Repository interfaces
- Application services

### Infrastructure Layer
Implements interfaces defined in the Application layer:
- Entity Framework Core implementation
- Repository implementations (Post, User, Like, Comment, etc.)
- Database context with entity configurations
- Memory caching strategy
- Database migrations

### API Layer
Contains API endpoints and presentation logic:
- REST API controllers (Posts, Users)
- Authentication middleware
- Request/response formatters
- Swagger/OpenAPI documentation
- MessagePack content type support

### Testing
- Unit tests with xUnit and Moq
- Integration tests with WebApplicationFactory
- In-memory SQLite database for testing
- Custom test authentication handler
- 22+ test cases for like functionality

## API Endpoints

### Posts
- `GET /api/posts/{id}` - Get post by ID
- `GET /api/posts/feed` - Get user feed (paginated)
- `POST /api/posts` - Create a new post
- `PUT /api/posts/{id}` - Update a post
- `DELETE /api/posts/{id}` - Delete a post

### Likes (NEW)
- `POST /api/posts/{postId}/like` - Like a post
- `DELETE /api/posts/{postId}/like` - Unlike a post
- `GET /api/posts/{postId}/likes/count` - Get like count
- `GET /api/posts/{postId}/likes/is-liked` - Check if current user liked the post

### Users
- `GET /api/users/{id}` - Get user by ID
- `POST /api/users` - Create a new user
- `PUT /api/users/{id}` - Update user information

## Getting Started

### Prerequisites
- .NET 9 SDK
- PostgreSQL or SQLite

### Configuration

Create or update `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=MedhasyaSmritiDb;Username=postgres;Password=postgres"
  },
  "AzureAd": {
    "Instance": "https://login.microsoftonline.com/",
    "Domain": "your-domain.onmicrosoft.com",
    "TenantId": "your-tenant-id",
    "ClientId": "your-client-id",
 "Scopes": "access_as_user",
 "CallbackPath": "/signin-oidc"
  }
}
```

### Running the Application

1. **Install dependencies:**
   ```bash
   dotnet restore
   ```

2. **Run database migrations:**
   ```bash
   dotnet ef database update
   ```

3. **Run the application:**
   ```bash
   dotnet run --project Medhasya.Smriti.Api
   ```

   The API will be available at `https://localhost:5001`

4. **Access Swagger UI:**
   Navigate to `https://localhost:5001/swagger`

## Testing

### Run all tests
```bash
dotnet test
```

### Run specific test project
```bash
dotnet test Medhasya.Smriti.Api.UnitTest
dotnet test Medhasya.Smriti.Api.IntegrationTest
```

### Run tests with coverage
```bash
dotnet test /p:CollectCoverage=true
```

## Documentation

- [COMMENTS_DOCUMENTATION.md](./COMMENTS_DOCUMENTATION.md) - Comprehensive guide to code comments and documentation standards
- [LIKE_FUNCTIONALITY_GUIDE.md](./LIKE_FUNCTIONALITY_GUIDE.md) - Detailed documentation of the like functionality implementation

## Technology Stack

- **.NET 9** - Latest .NET runtime
- **Entity Framework Core** - ORM for database access
- **PostgreSQL / SQLite** - Relational databases
- **MediatR** - CQRS pattern implementation
- **xUnit** - Unit testing framework
- **Moq** - Mocking framework for unit tests
- **MessagePack** - Efficient serialization format
- **Swagger/OpenAPI** - API documentation
- **Azure AD** - Authentication and authorization

## Project Architecture Benefits

? **Separation of Concerns** - Clear boundaries between layers
? **Testability** - Dependency injection and interfaces enable easy testing
? **Maintainability** - CQRS pattern separates read and write operations
? **Scalability** - Repository pattern and caching support future growth
? **Flexibility** - Easy to add new features without affecting existing code

## Contributing

When adding new features:

1. Follow the existing project structure
2. Implement at least one unit test and one integration test
3. Add XML documentation comments to public types and methods
4. Update relevant documentation files
5. Ensure the build succeeds and all tests pass

## License

This project is part of the Medhasya.Smriti social networking platform.