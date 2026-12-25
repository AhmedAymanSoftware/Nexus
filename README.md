# Nexus — E-Commerce & Inventory Backend

A modular .NET 10 Clean Architecture backend for an e-commerce and inventory management platform, built with Domain-Driven Design (DDD) building blocks, ASP.NET Core Identity role-based access control, and EF Core persistence.

## Architecture Overview

The solution follows a dependency-inverted layout where business rules and domain invariants stay isolated from frameworks, databases, and transport concerns:

* **`Nexus.Domain`** — Pure C# core containing shared DDD building blocks (`Common/`), role/permission constants (`Constants/`), and bounded business modules (`Modules/`).
* **`Nexus.Application`** — Use cases, commands/queries, DTOs, validation, and authorization/pricing orchestration.
* **`Nexus.Infrastructure`** — ASP.NET Core Identity (`RoleManager`, `UserManager`, token/claim issuance), EF Core `DbContext` and Fluent API configurations, seeders, and external integrations.
* **`Nexus.API`** — HTTP controllers/endpoints, authentication/authorization middleware, and request/response mapping.

### `Nexus.Domain` Structure

```text
Nexus.Domain/
├── Common/
│   ├── Abstractions/
│   │   └── ISoftDeletable.cs
│   ├── Entities/
│   │   ├── AggregateRoot.cs
│   │   └── Entity.cs
│   ├── Events/
│   │   └── DomainEvent.cs
│   ├── Results/
│   │   ├── Error.cs
│   │   └── Result.cs
│   └── ValueObjects/
│       ├── Money.cs
│       └── ValueObject.cs
├── Constants/
│   ├── AppRoles.cs
│   └── Permissions.cs
├── Modules/
│   ├── Cart/
│   │   └── Carts/
│   ├── Catalog/
│   │   ├── Categories/
│   │   ├── Products/
│   │   │   └── Events/
│   │   └── ValueObjects/
│   ├── Identity/
│   │   ├── Users/
│   │   │   └── Events/
│   │   ├── ValueObjects/
│   │   └── VerificationCodes/
│   ├── Inventory/
│   │   ├── Inventories/
│   │   ├── Reservations/
│   │   └── Warehouses/
│   ├── Loyalty/
│   ├── Ordering/
│   │   ├── Orders/
│   │   │   └── Events/
│   │   ├── Services/
│   │   └── ValueObjects/
│   ├── Payments/
│   │   └── Payments/
│   │       └── Events/
│   ├── Promotions/
│   │   ├── Coupons/
│   │   └── Promotions/
│   ├── Returns/
│   │   └── ReturnRequests/
│   │       └── Events/
│   ├── Reviews/
│   │   └── Reviews/
│   │       └── Events/
│   └── Shipping/
│       └── Shipments/
│           └── Events/
└── Nexus.Domain.csproj

```

## Key Design Decisions

* **Roles & Identity:** Coarse roles (`Admin`, `Customer`, `Seller`) live in `Nexus.Domain.Constants.AppRoles`, are seeded at startup via `RoleManager<IdentityRole>`, and are paired with claims/policies for fine-grained authorization.
* **DDD Building Blocks:** `Entity<TId>` and `AggregateRoot<TId>` enforce identity equality and domain-event collection; `ValueObject` provides structural equality; `Result` / `Result<T>` / `Error` handle expected domain failures without exception-driven control flow.
* **Money & Pricing:** `Money` is a value object backed by a `Currency` enum (`EGP`, `USD`, `EUR`, `SAR`) with quantity multiplication (`Multiply(int)`) and rate/factor helpers (`MultiplyBy(decimal)`, `Percentage(decimal)`). Tax, discount, and fee policies stay outside `Money` in pricing/ordering logic.
* **Identity Value Objects:** Concepts with validation or normalization rules (such as `EmailAddress` or immutable order address snapshots) belong in value objects, while ASP.NET Core Identity credential/security fields stay in `Infrastructure`.

## Prerequisites

* [.NET 10 SDK](https://dotnet.microsoft.com/)
* Relational database (e.g., PostgreSQL or SQL Server, matching your `Infrastructure` provider)
* Docker (optional, for local database/containerized runs)

## Getting Started

1. **Clone the repository**
```bash
git clone https://github.com/AhmedAymanSoftware/Nexus.git
cd Nexus

```


2. **Restore and build**
```bash
dotnet restore
dotnet build

```


3. **Configure settings**
Update connection strings, JWT/Identity settings, and environment variables in `appsettings.Development.json` (or user secrets / environment variables).
4. **Apply migrations and run**
```bash
dotnet ef database update --project src/Nexus.Infrastructure --startup-project src/Nexus.API
dotnet run --project src/Nexus.API

```



## Conventions

* Keep `Nexus.Domain` free of ASP.NET Core, EF Core, and transport packages.
* Align folder paths with C# namespaces and group related entities/events under their module.
* Prefer explicit `Result` returns for expected business-rule failures and reserve exceptions for unexpected faults.

## Roadmap

* Complete EF Core `OwnsOne` / complex-property configurations and `Currency` string conversions.
* Add JWT role-claim issuance and admin role-management endpoints.
* Expand automated unit tests for aggregates, value objects, and pricing/discount rules.