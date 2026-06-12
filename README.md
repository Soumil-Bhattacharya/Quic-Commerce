#  Commerce API

##  Overview

This project is a **.NET Web API for Product Management**, built using **Clean Architecture principles**. It supports **secure product operations** with JWT authentication, role-based authorization, validation, and structured error handling.


##  Key Features

-  **JWT Authentication**
  - Secure login & token-based access
-  **Role-Based Authorization**
  - Admin → full CRUD
  - User → read-only
-  **Product Management APIs**
  - Create, Read, Update, Delete
-  **Pagination Support**
  - Efficient data retrieval with metadata
-  **Validation**
  - Implemented with FluentValidation
-  **Global Error Handling**
  - Centralized middleware for consistent responses
-  **In-Memory Storage**
  - Simplified for demonstration (no DB dependency)
-  **Unit Testing**
  - Covers services and validation logic


##  Architecture

The project follows **Clean Architecture** to ensure separation of concerns and maintainability.

```
API Layer          → Controllers, Middleware
Application Layer  → Business Logic, DTOs, Validators
Domain Layer       → Entities
Infrastructure     → Repositories, JWT Auth
```

###  Dependency Flow

```
API → Application → Domain
API → Infrastructure
Infrastructure → Application
```


##  Design Decisions

###  1. DTO-Based API Contract

- Controllers use DTOs instead of domain entities
- Prevents over-posting and improves API safety


###  2. Manual Validation with FluentValidation

- Validators are implemented using FluentValidation
- Validation is invoked explicitly in controllers
- Validation errors are handled centrally via middleware


###  3. Centralized Exception Handling

- Custom middleware (`ExceptionMiddleware`) ensures:
  - Consistent error responses
  - Proper HTTP status codes
  - Logging of all exceptions


###  4. In-Memory Repositories

- Used for simplicity and faster setup
- Registered as `Singleton` to maintain state during runtime


###  5. Dependency Injection

- Interface-based DI for:
  - Services
  - Repositories
  - JWT service
- Improves testability and decoupling


##  Authentication & Authorization

###  Flow

1. Login via:
   ```
   POST /api/auth/login
   ```
2. Receive JWT token
3. Use token in Swagger:
   ```
   Bearer <token>
   ```
4. Access secured endpoints


###  Default Credentials

| Role  | Email             | Password   |
| ----- | ----------------- | ---------- |
| Admin | <admin@store.com> | Admin\@123 |
| User  | <user@store.com>  | User\@123  |


##  API Endpoints

###  Products

| Method | Endpoint             | Description            |
| ------ | -------------------- | ---------------------- |
| GET    | `/api/products`      | List products (paged)  |
| GET    | `/api/products/{id}` | Get product by ID      |
| POST   | `/api/products`      | Create product (Admin) |
| PUT    | `/api/products/{id}` | Update product (Admin) |
| DELETE | `/api/products/{id}` | Delete product (Admin) |


##  Pagination

```
GET /api/products?page=1&pageSize=10
```

Response format:

```json
{
  "data": [...],
  "page": 1,
  "pageSize": 10,
  "totalCount": 25,
  "totalPages": 3
}
```


##  Error Handling

Handled centrally via middleware.

###  Response Format

```json
{
  "type": "ValidationError",
  "title": "One or more validation errors occurred",
  "status": 400,
  "errors": {
    "Name": ["Name is required"]
  }
}
```


###  Status Codes

| Code | Meaning           |
| ---- | ----------------- |
| 400  | Validation errors |
| 401  | Unauthorized      |
| 403  | Forbidden         |
| 404  | Not Found         |
| 500  | Server error      |


##  Testing

Run unit tests:

```bash
dotnet test
```

Covers:

- Product Service
- Auth Service
- Validators


##  Setup Instructions

```bash
git clone <repo>
cd CommerceAPI

dotnet restore
dotnet run --project src/Commerce.API
```

Swagger:

```
http://localhost:5270/swagger
```


##  Future Improvements

- Replace in-memory storage with a database (EF Core)
- Add integration tests
- Introduce caching
- Implement API versioning


##  Interview Talking Points

- Why Clean Architecture?
- Why DTOs over entities?
- How is validation handled?
- Why middleware for error handling?
- Why Singleton for in-memory repository?
- How is JWT integrated?


##  Author

Soumil Saumyendu Bhattacharya
