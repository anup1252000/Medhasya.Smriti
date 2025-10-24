# Medhasya.Smriti

A modern .NET 9 social networking application built using Clean Architecture principles.

## Architecture Overview

The solution follows Clean Architecture with CQRS pattern, organized into the following projects:

```
??? Medhasya.Smriti.Domain           # Core entities and business rules
??? Medhasya.Smriti.Application      # Application logic, interfaces, CQRS handlers
??? Medhasya.Smriti.Infrastructure   # Data access, external services implementation
??? Medhasya.Smriti.Api             # REST API endpoints and controllers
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

- Clean Architecture with CQRS using MediatR
- Entity Framework Core with PostgreSQL/SQLite
- Integration testing with in-memory database
- MessagePack for serialization
- Authentication and Authorization
- Repository pattern for data access

## Project Structure

### Domain Layer
Contains enterprise business rules and entities:
- User, Post, Comment, Like entities
- Domain events and business rules
- No dependencies on other projects

### Application Layer
Contains business logic and interfaces:
- CQRS command/query handlers
- DTOs and mapping
- Repository interfaces
- Application services

### Infrastructure Layer
Implements interfaces defined in the Application layer:
- Entity Framework Core implementation
- Repository implementations
- External service integrations
- Database migrations

### API Layer
Contains API endpoints and presentation logic:
- REST API controllers
- Authentication middleware
- Request/response formatters
- Swagger configuration

### Testing
- Unit tests with xUnit
- Integration tests with WebApplicationFactory
- In-memory database for testing
- Custom test authentication handler

## Getting Started

1. Prerequisites:
   - .NET 9 SDK
   - PostgreSQL or SQLite

2. Configuration:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Your connection string here"
     }
   }
   ```

3. Run Migrations:
   ```bash
   dotnet ef database update
   ```

4. Run the application:
   ```bash
   dotnet run
   ```

## Testing

Run unit tests:
```bash
dotnet test Medhasya.Smriti.Api.UnitTest
```

Run integration tests:
```bash
dotnet test Medhasya.Smriti.Api.IntegrationTest
```

## Technology Stack

- .NET 9
- Entity Framework Core
- MediatR
- xUnit
- MessagePack
- PostgreSQL/SQLite