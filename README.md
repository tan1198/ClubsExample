# Game Clubs Management API

A RESTful API for managing game clubs and their events, built with .NET 8, Entity Framework Core, JWT Authentication, and following Repository and Unit of Work patterns.

## ?? Quick Start Guide

### Prerequisites

Before running this project, ensure you have the following installed:

#### 1. Install .NET 8 SDK (Latest Version)
- **Download**: Visit [https://dotnet.microsoft.com/download/dotnet/8.0](https://dotnet.microsoft.com/download/dotnet/8.0)
- **Install**: Download and install the latest .NET 8 SDK for your operating system
- **Verify Installation**: 
  ```bash
  dotnet --version
  ```
  Should show version 8.0.x or higher

#### 2. Install SQL Server
- **SQL Server Express** (free): [Download here](https://www.microsoft.com/en-us/sql-server/sql-server-downloads)
- **SQL Server LocalDB** (alternative): Included with Visual Studio
- **Docker SQL Server** (alternative):
  ```bash
  docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=YourPassword123!" -p 1433:1433 --name sqlserver -d mcr.microsoft.com/mssql/server:2022-latest
  ```

#### 3. Install Entity Framework Tools (Global Tool)
```bash
dotnet tool install --global dotnet-ef
```

#### 4. Verify All Prerequisites
```bash
# Check .NET version
dotnet --version

# Check EF Tools installation
dotnet ef --version

# Check SQL Server connection (update connection string as needed)
```

### ????? Running the Project

#### 1. Clone and Navigate to Project
```bash
git clone <repository-url>
cd Clubs
```

#### 2. Update Connection String
Edit `Clubs\appsettings.json` and update the connection string:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=MyAppDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

**Alternative connection strings:**
- **SQL Server Express**: `Server=localhost\\SQLEXPRESS;Database=MyAppDB;Trusted_Connection=True;TrustServerCertificate=True;`
- **With Username/Password**: `Server=localhost;Database=MyAppDB;User Id=sa;Password=YourPassword123!;TrustServerCertificate=True;`

#### 3. Restore Dependencies
```bash
dotnet restore
```

#### 4. Create and Update Database
```bash
# Create/Update database with migrations
dotnet ef database update --project EFCoreCommon --startup-project Clubs
```

#### 5. Build the Project
```bash
dotnet build
```

#### 6. Run the Application
```bash
dotnet run --project Clubs
```

#### 7. Access the Application
Once the application starts, you can access:

- **?? Frontend**: [https://localhost:5001](https://localhost:5001) or [http://localhost:5000](http://localhost:5000)
- **?? Swagger API Documentation**: [https://localhost:5001/swagger](https://localhost:5001/swagger)
- **?? API Base URL**: [https://localhost:5001/api](https://localhost:5001/api)

### ?? First Steps After Running

#### 1. Register a New User
```bash
POST https://localhost:5001/api/auth/register
Content-Type: application/json

{
  "username": "admin",
  "email": "admin@example.com",
  "password": "password123",
  "firstName": "Admin",
  "lastName": "User"
}
```

#### 2. Login to Get JWT Token
```bash
POST https://localhost:5001/api/auth/login
Content-Type: application/json

{
  "username": "admin",
  "password": "password123"
}
```

#### 3. Use Token for Protected Endpoints
Add the token to Authorization header:
```bash
Authorization: Bearer <your-jwt-token>
```

---

## ?? Features

- **??? Game Club Management**
  - Create new game clubs
  - Search clubs by name or description
  - Get all clubs with their events
  - Unique club name validation

- **?? Event Management**
  - Create events for specific clubs
  - Get all events for a club
  - Get upcoming events
  - Event scheduling validation

- **?? Authentication & Security**
  - JWT-based authentication
  - User registration and login
  - Password hashing with BCrypt
  - Protected API endpoints

- **??? Architecture Patterns**
  - Repository Pattern for data access abstraction
  - Unit of Work Pattern for transaction management
  - Service Layer for business logic
  - Dependency Injection for loose coupling
  - AutoMapper for object mapping
  - Clean Architecture principles

## ?? API Endpoints

### ?? Authentication (Public)
- `POST /api/auth/register` - Register a new user
- `POST /api/auth/login` - Login and get JWT token

### ??? Game Clubs (Protected - Requires JWT Token)
- `POST /api/clubs` - Create a new game club
- `GET /api/clubs` - Get all clubs (supports search query parameter)
- `GET /api/clubs/all` - Get all clubs without filtering
- `GET /api/clubs/{id}` - Get specific club by ID

### ?? Events (Protected - Requires JWT Token)
- `POST /api/clubs/{id}/events` - Create an event for a specific club
- `GET /api/clubs/{id}/events` - Get all events for a specific club
- `GET /api/clubs/{clubId}/events/{eventId}` - Get specific event
- `GET /api/clubs/events/upcoming` - Get all upcoming events

## ??? Project Structure

### EFCoreCommon Project
- **Models**: Entity classes (GameClub, ClubEvent, User, BaseEntity)
- **DbContext**: Database context configuration
- **Repositories**: Data access layer implementation
  - `IRepository<T>` - Generic repository interface
  - `IGameClubRepository` - Game club specific operations
  - `IClubEventRepository` - Club event specific operations
  - `IUserRepository` - User management operations
- **UnitOfWork**: Transaction and repository coordination

### Clubs Project (API)
- **Controllers**: API endpoints (ClubsController, AuthController)
- **Services**: Business logic layer
- **DTOs**: Data transfer objects for API requests/responses
- **Mapping**: AutoMapper configuration
- **wwwroot**: Frontend application

## ?? Architecture Overview

```
Controller ? Service ? UnitOfWork ? Repository ? DbContext ? Database
```

### Benefits of This Architecture

1. **Separation of Concerns**: Each layer has a specific responsibility
2. **Testability**: Easy to unit test with dependency injection
3. **Maintainability**: Changes to data access don't affect business logic
4. **Flexibility**: Easy to swap implementations (e.g., different databases)
5. **Transaction Management**: Unit of Work ensures data consistency
6. **Security**: JWT-based authentication with proper authorization

## ??? Database Configuration

The application uses SQL Server with Entity Framework Core Code-First approach:

- Connection string in `appsettings.json`
- Migrations for database schema management
- Automatic timestamp management for entities
- User authentication with secure password hashing

## ?? Frontend Features

The included frontend provides:
- Browse and search game clubs
- Create new clubs
- Schedule events for clubs
- View upcoming events
- User authentication (login/register)
- Responsive design
- JWT token management

## ? Validation & Error Handling

- **Input Validation**: Required field validation, string length limits
- **Business Rules**: Unique club name validation, future date validation for events
- **Security**: Password strength requirements, JWT token validation
- **HTTP Status Codes**: Proper status codes (200, 201, 400, 401, 404, 409)
- **Error Responses**: Meaningful error messages
- **Transaction Management**: Automatic rollback on failures

## ?? Dependencies

### EFCoreCommon
- Microsoft.EntityFrameworkCore.SqlServer
- Microsoft.EntityFrameworkCore.Tools
- Microsoft.Extensions.Configuration

### Clubs API
- Microsoft.AspNetCore.Authentication.JwtBearer
- System.IdentityModel.Tokens.Jwt
- BCrypt.Net-Next
- AutoMapper
- Swashbuckle.AspNetCore (Swagger)

## ??? Troubleshooting

### Common Issues:

#### Database Connection Issues:
```bash
# Check SQL Server is running
# Verify connection string
# Ensure database exists or can be created
```

#### Migration Issues:
```bash
# Remove last migration
dotnet ef migrations remove --project EFCoreCommon --startup-project Clubs

# Add new migration
dotnet ef migrations add <MigrationName> --project EFCoreCommon --startup-project Clubs
```

#### Port Already in Use:
```bash
# Change ports in Properties/launchSettings.json
# Or use different port: dotnet run --urls "https://localhost:5002;http://localhost:5003"
```

## ?? Security Configuration

### JWT Settings (appsettings.json):
- **SecretKey**: 32+ character secret key for token signing
- **Issuer**: Token issuer identifier
- **Audience**: Token audience identifier
- **Expiration**: Tokens expire after 24 hours

### Password Requirements:
- Minimum 6 characters
- BCrypt hashing for secure storage
- No plain text passwords stored

This implementation provides a solid foundation for a scalable, secure game club management system with clean architecture and industry best practices.