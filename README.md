# EventPulse API

**Local Event Ticketing & Venue Booking REST API** built with **.NET 10 (LTS)**, **ASP.NET Core Web API (Controllers)**, **EF Core 10**, and **PostgreSQL 18** (`uuidv7()` primary keys).

## Team & Module Ownership

| Member | Role | DI Module File |
| :--- | :--- | :--- |
| **Burak Dursun** (`1031510048`) | Security, Auth & Core Infrastructure | `src/EventPulse.Api/Extensions/SecurityExtensions.cs` |
| **Muhammed Emin Aydın** (`1031510042`) | Catalog, Venues, Events, EF Core PG18 & Output Caching | `src/EventPulse.Api/Extensions/CatalogExtensions.cs` |
| **Yiğithan Karabel** (`1031510043`) | Ticketing, Reviews, SignalR & DevOps | `src/EventPulse.Api/Extensions/TicketingExtensions.cs` |

## Architecture

```text
EventPulse.sln
├── src/EventPulse.Domain          # Entities, Enums, Domain Exceptions (zero external deps)
├── src/EventPulse.Application     # Abstractions, DTOs, Validators, Services, Options
├── src/EventPulse.Infrastructure  # EF Core 10 (PostgreSQL 18), Migrations, Seeder, Security
├── src/EventPulse.Api             # Controllers, SignalR Hub, Middleware, Module Extensions
└── tests/EventPulse.Tests         # xUnit tests
```

## Quickstart

```bash
dotnet restore
dotnet tool restore
dotnet build
dotnet test
```

Configure local secrets (never commit real secrets to `appsettings.json`):
```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<PG18_CONNECTION_STRING>" --project src/EventPulse.Api
dotnet user-secrets set "Jwt:SecretKey" "<AT_LEAST_32_CHAR_SECRET_KEY>" --project src/EventPulse.Api
```

## Git Workflow
- Branches: `main` (protected) ← `develop` ← `feature/<member>/<task>`
- Every PR targets `develop` and requires at least 1 teammate approval.
- Ensure `git config user.email` matches your GitHub account email before committing.
