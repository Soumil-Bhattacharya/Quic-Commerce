# .NET Backend Developer Assessment - Product Management API

## Overview

This assessment evaluates your ability to design and implement a secure,
production-ready RESTful API using modern .NET practices. Expected
completion time: **4-6 hrs**.

## Problem Statement

Build a **Product Management API** for an e-commerce system that
demonstrates your knowledge of authentication, authorization, clean
architecture, and API best practices.

## Business Requirements

Create a system where:

- **Admins** can create, read, update, and delete products

- **Users** can only view products

- All endpoints require authentication

- Product data includes: Name, Description, Price, Category, Stock
  Quantity

## Data Models & Validation Requirements

### Product Object Structure

> *{*
>
> *"id": "string (GUID)",*
>
> *"name": "string",*
>
> *"description": "string",*
>
> *"price": "decimal",*
>
> *"category": "string",*
>
> *"stockQuantity": "integer",*
>
> *"createdAt": "datetime",*
>
> *"updatedAt": "datetime"*
>
> *}*

### Product Validation Rules

| **Field** | **Rules** | **Example** |
|----|----|----|
| **Name** | Required, 3-100 characters, no special chars except spaces and hyphens | "Wireless Mouse" |
| **Description** | Optional, max 500 characters | "High-precision wireless mouse with ergonomic design" |
| **Price** | Required, must be \> 0, max 2 decimal places | 29.99 |
| **Category** | Required, must be from predefined list: Electronics, Clothing, Books, Home, Sports | "Electronics" |
| **StockQuantity** | Required, must be \>= 0, integer only | 150 |

### User Object Structure

> *{*
>
> *"id": "string (GUID)",*
>
> *"email": "string",*
>
> *"passwordHash": "string",*
>
> *"role": "string (Admin/User)",*
>
> *"createdAt": "datetime"*
>
> *}*

### User Registration Request

> *{*
>
> *"email": "user@example.com",*
>
> *"password": "string",*
>
> *"role": "User"*
>
> *}*

### User Registration Validation Rules

| **Field** | **Rules** | **Example** |
|----|----|----|
| **Email** | Required, valid email format, unique | "<admin@store.com>" |
| **Password** | Required, min 8 characters, must contain: 1 uppercase, 1 lowercase, 1 number, 1 special character | "SecureP@ss123" |
| **Role** | Required, must be either "Admin" or "User" | "Admin" |

### Login Request

> *{*
>
> *"email": "user@example.com",*
>
> *"password": "string"*
>
> *}*

### Login Response

> *{*
>
> *"token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",*
>
> *"email": "user@example.com",*
>
> *"role": "User",*
>
> *"expiresAt": "datetime"*
>
> *}*

### Validation Error Response Format

When validation fails, return **400 Bad Request** with detailed errors:

> *{*
>
> *"type": "ValidationError",*
>
> *"title": "One or more validation errors occurred",*
>
> *"status": 400,*
>
> *"errors": {*
>
> *"Name": \["Product name is required", "Name must be between 3 and 100
> characters"\],*
>
> *"Price": \["Price must be greater than 0"\],*
>
> *"Category": \["Category must be one of: Electronics, Clothing, Books,
> Home, Sports"\]*
>
> *}*
>
> *}*

## Functional Requirements

1\. Authentication Endpoints

**POST /api/auth/register**

- Request: User registration object

- Response: 201 Created with user details (exclude password)

- Validation: Email format, password strength, unique email

- Example Response:

> *{*
>
> *"id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",*
>
> *"email": "admin@store.com",*
>
> *"role": "Admin",*
>
> *"createdAt": "2025-01-15T10:30:00Z"*
>
> *}*

**POST /api/auth/login**

- Request: Login credentials

- Response: 200 OK with JWT token

- Error: 401 if credentials invalid

2\. Product Management Endpoints

**GET /api/products**

- Query params: page (default: 1), pageSize (default: 10, max: 100)

- Response: 200 OK with paginated product list

- Example Response:

> *{*
>
> *"data": \[*
>
> *{*
>
> *"id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",*
>
> *"name": "Wireless Mouse",*
>
> *"description": "High-precision wireless mouse",*
>
> *"price": 29.99,*
>
> *"category": "Electronics",*
>
> *"stockQuantity": 150,*
>
> *"createdAt": "2025-01-15T10:30:00Z",*
>
> *"updatedAt": "2025-01-15T10:30:00Z"*
>
> *}*
>
> *\],*
>
> *"page": 1,*
>
> *"pageSize": 10,*
>
> *"totalCount": 1,*
>
> *"totalPages": 1*
>
> *}*

**GET /api/products/{id}**

- Response: 200 OK with product details

- Error: 404 if product not found

**POST /api/products** (Admin only)

- Request: Product object (without id, createdAt, updatedAt)

- Response: 201 Created with full product object

- Validation: Apply all product validation rules

- Error: 403 if User role attempts this

**PUT /api/products/{id}** (Admin only)

- Request: Product object (id in URL, update fields in body)

- Response: 200 OK with updated product

- Validation: Apply all product validation rules

- Error: 404 if product not found, 403 if User role

**DELETE /api/products/{id}** (Admin only)

- Response: 204 No Content

- Error: 404 if product not found, 403 if User role

3\. Error Handling

Implement proper HTTP status codes:

- **400 Bad Request**: Validation failures with detailed error messages

- **401 Unauthorized**: Missing/invalid/expired JWT token

- **403 Forbidden**: Valid token but insufficient permissions

- **404 Not Found**: Resource doesn't exist

- **500 Internal Server Error**: Unexpected errors

## Technical Requirements

Must Have:

1.  **.NET 8 or .NET 10** with ASP.NET Core Web API

2.  **Clean Architecture** (separate layers: API, Application, Domain,
    Infrastructure)

3.  **JWT Authentication** with role-based authorization

4.  **Repository Pattern** for data access

5.  **Dependency Injection** throughout the application

6.  **In-Memory Data Storage** (no database required - use in-memory
    collections or EF Core InMemory provider)

7.  **Password Hashing** (use BCrypt, PBKDF2, or built-in ASP.NET Core
    Identity hashing)

8.  **Swagger/OpenAPI** documentation with JWT authentication support

9.  **Input Validation** using FluentValidation or Data Annotations -
    implement ALL validation rules specified above

10. **File-Based Logging** - Log requests, errors, and important
    operations to local disk files

11. **Unit Tests** for at least 2-3 service layer methods including
    validation scenarios

### Nice to Have (Stretch Goals):

- Response caching for GET endpoints

- Global exception handling middleware

- API versioning (v1)

- Structured logging with Serilog to file

- Integration tests

- Custom validation attributes

- **Dockerfile**

## Evaluation Criteria

You will be assessed on:

| **Criterion** | **Weight** | **Focus Areas** |
|----|----|----|
| **Architecture & Design** | 25% | Clean separation of concerns, SOLID principles, proper layering |
| **Security Implementation** | 20% | JWT implementation, password hashing, authorization logic |
| **Code Quality** | 20% | Readability, naming conventions, DRY principle, error handling |
| **API Design** | 15% | RESTful conventions, appropriate HTTP methods/status codes, proper validation |
| **Documentation** | 10% | Swagger configuration, README with setup instructions, code comments |
| **Testing** | 10% | Unit test coverage, validation test cases, test quality and assertions |

### Deliverables

1.  **Source Code**

    - Complete Visual Studio solution/project structure

    - All source files organized by architectural layer

    - Validation logic properly implemented

2.  **README.md** including:

    - Project description and architecture overview

    - Prerequisites (SDK version, tools)

    - Step-by-step setup/run instructions

    - How to test authentication flow

    - API endpoint usage examples with sample payloads

    - Location of log files

    - List of validation rules implemented

3.  **Swagger Documentation**

    - Accessible at /swagger when running

    - Configured for JWT bearer token authentication

    - Include example request/response bodies for all endpoints

    - Document validation rules in schema descriptions

4.  **Sample Data**

    - Seed at least one Admin user: admin@store.com / Admin@123

    - Seed at least one User: user@store.com / User@123

    - Seed 3-5 sample products across different categories

    - Include all credentials in README for testing

5.  **Log Files**

    - Application should generate log files in a /logs directory

    - Logs should capture: API requests, authentication attempts,
      validation failures, errors, CRUD operations

Getting Started Tips

1.  Start with the domain models (Product, User entities) with
    validation attributes

2.  Implement validation logic early (FluentValidation recommended)

3.  Implement authentication before authorization

4.  Use in-memory collections or EF Core InMemory provider (no database
    setup needed)

5.  Configure file logging early (ILogger or Serilog)

6.  Test validation scenarios in Swagger as you build

7.  Write unit tests for validation logic

8.  Don't over-engineer - focus on demonstrating core concepts clearly

9.  Dockerfile is optional - only attempt if time permits

Submission

Provide a ZIP file containing the complete solution

**Ensure the application runs successfully on first attempt with clear
setup instructions.**

------------------------------------------------------------------------

Good luck! Focus on demonstrating solid fundamentals, especially proper
validation and error handling. **Remember: No database setup required -
keep it simple with in-memory storage.**
