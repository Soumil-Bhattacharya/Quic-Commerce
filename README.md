# Commerce API

A .NET Web API implementing a Product Management system with JWT authentication, role-based authorization, validation, and Clean Architecture principles.

## Key Features

- JWT Authentication
    - Secure login & token-based access
- Role-Based Authorization
    - Admin → full CRUD
    - User → read-only
- Product Management APIs
    - Create, Read, Update, Delete
- Pagination Support
    - Efficient data retrieval with metadata
- Validation
    - Implemented with FluentValidation
- Global Error Handling
    - Centralized middleware for consistent responses
- In-Memory Storage
    - Simplified for demonstration (no DB dependency)
- Unit Testing
    - Covers services and validation logic


## Architecture

```
src/
│
├── Commerce.API            → Controllers, Middleware
├── Commerce.Application    → Services, DTOs, Interfaces, Validators
├── Commerce.Domain         → Entities, Enums
└── Commerce.Infrastructure → Repositories, Auth (JWT)
```

The project follows Clean Architecture to ensure separation of concerns and maintainability.

```
API Layer          -> Controllers, Middleware
Application Layer  -> Business Logic, DTOs, Validators
Domain Layer       -> Entities
Infrastructure     -> Repositories, JWT Auth
```

## Design Decisions

### DTO-Based API Contract

- Controllers use DTOs instead of domain entities
- Prevents over-posting and improves API safety

### Manual Validation with FluentValidation

- Validators are implemented using FluentValidation
- Validation is invoked explicitly in controllers
- Validation errors are handled centrally via middleware

### Centralized Exception Handling

Middleware (ExceptionMiddleware) ensures:

- Consistent error responses
- Proper HTTP status codes
- Logging of all exceptions

### In-Memory Repositories

- Used for simplicity and faster setup
- Registered as Singleton to maintain state during runtime

### Dependency Injection

Interface-based DI for:

- Services
- Repositories
- JWT service


Improves testability and decoupling

# Setup Instructions

## Prerequisites

- .NET SDK (8+ recommended)

## Clone and Run

```
git clone https://github.com/Soumil-Bhattacharya/Quic-Commerce.git
cd Quic-Commerce
dotnet restore
dotnet run --project src/Commerce.API
```

## Access Swagger

Open in browser: http://localhost:5270/swagger

## Default Users


| Role  | Email           | Password  |
|-------|-----------------|-----------|
| Admin | admin@store.com | Admin@123 |
| User  | user@store.com  | User@123  |

## Steps

1. POST /api/auth/login
2. Copy token from response
3. Click Authorize in Swagger
4. Enter:

```
Bearer <token>
```

## API Endpoints

Products

| Method | Endpoint           | Access        |
|--------|--------------------|---------------|
| GET    | /api/products      | Authenticated |
| GET    | /api/products/{id} | Authenticated |
| POST   | /api/products      | Admin         |
| PUT    | /api/products/{id} | Admin         |
| DELETE | /api/products/{id} | Admin         |


## Pagination

```
GET /api/products?page=1&pageSize=10
```

Response format:

```json
{
  "data": [...],
  "page": 1,
  "pageSize": 10,
  "totalCount": 0,
  "totalPages": 0
}

```

## Error Handling

Handled via global middleware.

| Code | Scenario          |
|------|-------------------|
| 400  | Validation errors |
| 401  | Unauthorized      |
| 403  | Forbidden         |
| 404  | Not Found         |
| 500  | Server Error      |

## Running Tests


