# College

A college-management platform in development, built as a .NET 10 backend with a React and TypeScript frontend. The repository currently contains domain models for academic affairs, attendance, identity, learning management, and payments. The frontend is still a starter screen, and API functionality is under active development.

## Solution overview

```text
src/
├── College.Host/          .NET Aspire AppHost for local development
├── College.Api/           ASP.NET Core API and development API documentation
├── College.Application/   Application services and use cases
├── College.Domain/        Domain entities, value objects, and rules
├── College.Infrastructure/EF Core, PostgreSQL, Redis, identity, and persistence
└── frontend/              React, TypeScript, Vite, Tailwind CSS, and shadcn/ui

test/
├── Application.Tests/
└── Domain.UnitTests/
```

The Aspire AppHost configures PostgreSQL, Redis, RabbitMQ, the API, and the Vite frontend. The API uses Entity Framework Core with PostgreSQL, Redis, ASP.NET Core Identity, and JWT bearer authentication. Database migrations and role seeding run when the API starts.

## Prerequisites

- .NET 10 SDK
- Docker Desktop (or another Docker-compatible engine) for the Aspire-managed services
- Node.js and npm for the frontend

## Run the full application locally

From the repository root, start the Aspire AppHost:

```powershell
dotnet run --project .\src\College.Host\College.Host.csproj
```

The AppHost starts the supporting services and applications. Open the Aspire dashboard URL printed in the terminal to view service status and follow the frontend and API resource links. The first run may take a little longer while Docker downloads container images and the frontend installs its npm dependencies.

For API documentation when running in the Development environment, open the API's **Scalar** endpoint. The Aspire dashboard shows the API URL; append `/scalar` if the resource URL does not already include it.

## Run components separately

### Frontend

```powershell
cd .\src\frontend
npm ci
npm run dev
```

Useful frontend scripts (run from `src/frontend`):

| Command | Purpose |
| --- | --- |
| `npm run dev` | Start the Vite development server |
| `npm run build` | Type-check and create a production build |
| `npm run typecheck` | Run the TypeScript compiler without emitting files |
| `npm run lint` | Run ESLint |
| `npm run preview` | Preview the production build locally |

### API

To run the API without Aspire, start PostgreSQL and Redis yourself, configure the settings below, and run:

```powershell
dotnet run --project .\src\College.Api\College.Api.csproj
```

The API's local launch profile uses `http://localhost:5203` and `https://localhost:7062`. API documentation is enabled in Development; Scalar is available at `/scalar` on the API URL.

## Configuration and secrets

The API requires these configuration values:

- `ConnectionStrings:DefaultConnection` — PostgreSQL connection string
- `ConnectionStrings:Cache` — Redis connection string
- `Jwt:Issuer`, `Jwt:Audience`, and `Jwt:SecretKey` — JWT validation and signing settings
- `Jwt:AccessTokenExpirationMinutes` and `Jwt:RefreshTokenExpirationDays` — token lifetimes

For local development, the Aspire AppHost supplies the PostgreSQL and Redis connections. To run the API directly, use .NET User Secrets or environment variables rather than committing credentials. For example:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=collegedb;Username=postgres;Password=<your-local-password>" --project .\src\College.Api\College.Api.csproj
dotnet user-secrets set "ConnectionStrings:Cache" "localhost:6379" --project .\src\College.Api\College.Api.csproj
dotnet user-secrets set "Jwt:SecretKey" "<a-long-random-secret>" --project .\src\College.Api\College.Api.csproj
```

The checked-in configuration includes development defaults. Do not use development credentials or secrets in a deployed environment.

## Build and test

Run from the repository root:

```powershell
dotnet build .\College.slnx
dotnet test .\College.slnx
```

Run frontend checks from `src/frontend`:

```powershell
npm run typecheck
npm run lint
npm run build
```

## Current development status

This repository is an active work in progress. The domain and infrastructure projects define a broad set of college-related models, but the application workflows and frontend are not yet complete. Review the current API routes and frontend screens before relying on any feature being available.
