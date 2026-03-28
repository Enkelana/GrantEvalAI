# GrantEval AI

GrantEval AI is a decision-support platform for the preliminary evaluation of grant and program applications.

The platform allows users to register, log in, create grant applications, and manage their submissions through a structured workflow. It is designed as an MVP that combines authentication, application management, and a scalable architecture for future AI-assisted evaluation and scoring.

## Features

- User registration and login with JWT authentication
- Role-based structure: Admin, Evaluator, Applicant
- Grant application CRUD operations
- Clean Architecture structure
- SQL Server database integration
- Swagger API documentation
- Basic frontend integrated into the ASP.NET Core API

## Tech Stack

- ASP.NET Core Web API
- C#
- Entity Framework Core
- SQL Server
- JWT Authentication
- HTML, CSS, JavaScript
- Visual Studio / VS Code
- SQL Server Management Studio

## Project Structure

- `GrantEvalAI.Domain` - entities, enums, core models
- `GrantEvalAI.Application` - DTOs, interfaces, business contracts
- `GrantEvalAI.Infrastructure` - DbContext, services, authentication logic
- `GrantEvalAI.API` - controllers, configuration, Swagger, frontend

## Current Modules

- Authentication
  - Register
  - Login
  - Current user endpoint
- Grant Applications
  - Create
  - Read
  - Update
  - Delete

## Planned Modules

- Evaluation Criteria management
- Rule-based scoring engine
- AI summary and recommendations
- Evaluation reporting
- Readiness and risk analysis

## How to Run

1. Clone the repository
2. Open the solution in Visual Studio
3. Configure the SQL Server connection string in `appsettings.json`
4. Run the API project
5. Open the app in the browser
6. Use Swagger at `/swagger` for API testing

## API Endpoints

### Auth
- `POST /api/Auth/register`
- `POST /api/Auth/login`
- `GET /api/Auth/me`

### Applications
- `GET /api/Applications`
- `GET /api/Applications/{id}`
- `POST /api/Applications`
- `PUT /api/Applications/{id}`
- `DELETE /api/Applications/{id}`

## Purpose

This project was built as a portfolio-ready full-stack application to demonstrate backend development, structured architecture, authentication, database integration, and the foundation for AI-assisted grant evaluation.

## Author

Enkelana
