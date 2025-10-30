dotnet restore
dotnet build
dotnet run --project .\GakushūHub.Api.csproj

# GakushūHub

Clean-architecture ASP.NET Core Web API skeleton.

This repository provides a small, opinionated starting point using Clean Architecture split into Api / Application / Domain / Infrastructure projects, Autofac for DI, and simple in-memory implementations so you can develop code-first before wiring a real database.

## Project layout

- `src/GakushūHub.Api` — ASP.NET Core Web API (entry point). Contains `Program.cs`, `appsettings.json`, Swagger and Dockerfile.
- `src/GakushūHub.Application` — Application layer: DTOs, interfaces, application services (e.g., `UserService`).
- `src/GakushūHub.Domain` — Domain entities (e.g., `User`).
- `src/GakushūHub.Infrastructure` — Infrastructure: repository implementations, UnitOfWork placeholders, third-party client scaffolds, and an Autofac module that centralizes DI registrations.
- `MyProject.sln` — solution file (created during setup).
- `docker-compose.yml` — brings up MySQL + the API (optional).

## What this skeleton includes

- Autofac DI (module in `src/GakushūHub.Infrastructure/DI/InfrastructureModule.cs`).
- `IUserRepository` + `InMemoryUserRepository` (development-friendly, no DB required).
- `IUnitOfWork` + `InMemoryUnitOfWork` (placeholder for transactional behavior).
- `IThirdPartyClient` + placeholder client (keep external integrations separated).
- Example controller: `GET /api/users` returning in-memory users.
- Dockerfile for the API and `docker-compose.yml` including a MySQL service (for when you enable DB).

## Requirements

- .NET SDK 8.x installed (global.json pins a compatible SDK). Verify with `dotnet --list-sdks`.
- Docker & Docker Compose if you plan to run the stack in containers.

## Run locally (dotnet)

1. From a PowerShell terminal at the repository root:

```powershell
cd "d:\FPTU_LearningMaterial\Semester 9\MyProject\src\GakushūHub.Api"
dotnet restore
dotnet build
dotnet run --project .\GakushūHub.Api.csproj
```

2. Open the Swagger UI (when running in Development):

https://localhost:5001/swagger

The `GET /api/users` endpoint uses the in-memory repository by default.

## Run with Docker (API + MySQL)

The repository contains a `Dockerfile` for the API and `docker-compose.yml` that defines two services:

- `mysqldb` — MySQL 8.0 (container name `gakushuhub_mysql`).
- `api` — builds the API container and depends on `mysqldb`.

To run the stack:

```powershell
cd "d:\FPTU_LearningMaterial\Semester 9\MyProject"
docker-compose up --build
```

- Host port mapping: API container port 80 -> host port 5000 (see `docker-compose.yml`).
- MySQL: exposed on 3306. Connection string in `src/GakushūHub.Api/appsettings.json` points to `Server=mysqldb;Port=3306;Database=gakushuhub;User=root;Password=SecretPwd!`.

Note: the project currently uses the in-memory repository for runtime. If you want the API to talk to the MySQL service from Docker, follow the section "Enable MySQL repository" below.

## Enable MySQL repository (optional)

If you want to switch to a real MySQL-backed repository (Dapper or EF Core), do the following:

1. Add the database driver packages in `src/GakushūHub.Infrastructure/GakushūHub.Infrastructure.csproj` (examples):

- For Dapper + MySqlConnector: `Dapper` and `MySqlConnector`.
- For EF Core: `Microsoft.EntityFrameworkCore`, `Pomelo.EntityFrameworkCore.MySql` (or official provider).

2. Implement the concrete repository (e.g., `MySqlUserRepository`) and an actual `UnitOfWork`/`DbContext` if using EF Core.

3. Update the Autofac module `src/GakushūHub.Infrastructure/DI/InfrastructureModule.cs` to register the MySQL repository instead of the in-memory one:

```csharp
// before
builder.RegisterType<InMemoryUserRepository>().As<IUserRepository>().InstancePerLifetimeScope();

// after (example - choose the real implementation you add)
builder.RegisterType<MySqlUserRepository>().As<IUserRepository>().InstancePerLifetimeScope();
```

4. Ensure the connection string in `appsettings.json` is correct (or provide it via environment variables when running containers).

5. If using EF Core, create and apply migrations:

```powershell
cd src\GakushūHub.Infrastructure
dotnet ef migrations add InitialCreate -p ..\GakushūHub.Infrastructure.csproj -s ..\GakushūHub.Api\GakushūHub.Api.csproj
dotnet ef database update -p ..\GakushūHub.Infrastructure.csproj -s ..\GakushūHub.Api\GakushūHub.Api.csproj
```

## Dependency Injection (Autofac)

- Autofac is configured in `Program.cs` with `UseServiceProviderFactory` and loads `InfrastructureModule` from the Infrastructure project.
- `InfrastructureModule` centralizes registrations (repositories, unit-of-work, third-party clients, and scans application services).

## Configuration

- `src/GakushūHub.Api/appsettings.json` contains the `DefaultConnection` connection string used by repository implementations if you enable them. When running in Docker the MySQL container hostname is `mysqldb`.
- The project contains `global.json` pinning the SDK version used during development. Change it if you want to use a different installed SDK.

## Tests and CI

- There is no test project yet. Recommended next steps: add `tests/GakushūHub.Application.Tests` (xUnit), write unit tests for `UserService` and a few integration tests for controllers using TestServer.

## Next steps and recommendations

- Implement a real persistence layer (EF Core or Dapper) and integrate migrations for code-first development.
- Add configuration-driven repository selection (e.g., `UseInMemory=true/false`) so dev can keep in-memory while staging/prod use MySQL.
- Add logging, health checks, and readiness probes for container deployments.
- Add unit and integration tests and a CI pipeline to run them.

## Troubleshooting

- If `dotnet` complains about SDK version, check `global.json` and `dotnet --list-sdks`. You can edit `global.json` or install the required SDK.
- If NuGet restore fails for specific packages (e.g., some providers), ensure your development machine has internet access to nuget.org or a configured internal feed.

---

If you want, I can: (A) scaffold EF Core (Pomelo) with DbContext + migrations, (B) add a config toggle to select repository implementation at runtime, or (C) add basic unit tests next. Tell me which and I'll implement it.
