# StockSentry

![Status](https://img.shields.io/badge/status-work%20in%20progress-yellow)
![.NET](https://img.shields.io/badge/.NET-10-512BD4)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16-4169E1)
![Kafka](https://img.shields.io/badge/Kafka-KRaft-231F20)

> 🚧 This project is under active development. Features described below are being implemented incrementally — see [Roadmap](#roadmap) for current progress.

## About

**StockSentry** is a warehouse inventory management API with automatic low-stock alerting, built as a portfolio project to demonstrate backend development skills with **ASP.NET Core Web API** and **EF Core** — using an event-driven architecture powered by **Apache Kafka**.

The core idea: every stock movement (in/out/adjustment) recalculates the current quantity for a product at a warehouse. When quantity drops below a configured reorder threshold, the API publishes an event to Kafka. A separate, decoupled worker service consumes that event, persists a low-stock alert, and logs it — simulating a notification to the purchasing department without depending on real email delivery.

## Tech Stack

**In use now**

- **.NET 10**, ASP.NET Core Web API (controller-based)
- **EF Core** + **PostgreSQL** (Fluent API configuration, migrations, seed data)
- **Swagger UI** (Swashbuckle)
- **Docker Compose** for the local infrastructure: PostgreSQL, Kafka (KRaft mode, no Zookeeper), pgAdmin, Kafka UI

**Planned**

- **Apache Kafka** producer in the API and consumer in a separate worker project
- **JWT** authentication with role-based authorization (Admin / Manager / Viewer)
- **FluentValidation**, **Serilog**
- **xUnit** (unit + integration tests)
- **GitHub Actions** for CI (build + tests on every push)

## Architecture

The solution follows a layered architecture, with an intentionally separate consumer service:

```
StockSentry/
├── src/
│   ├── Api/               # Controllers, Program.cs
│   ├── Application/       # DTOs, service interfaces
│   ├── Domain/            # Entities, enums
│   ├── Infrastructure/    # DbContext, migrations, service implementations
│   └── AlertWorker/       # Standalone Kafka consumer worker (planned)
├── tests/                 # Unit and integration tests (planned)
└── docker-compose.yml
```

Controllers depend only on the interfaces from `Application`. The implementations live in `Infrastructure` and use EF Core, so the HTTP layer knows nothing about the database.

Splitting `AlertWorker` into its own process is a deliberate choice — it demonstrates designing a decoupled service rather than handling everything inline in the API.

## API

Categories, suppliers and warehouses have the same set of endpoints:

| Method | Endpoint | Responses |
|---|---|---|
| `GET` | `/api/{resource}` | 200 |
| `GET` | `/api/{resource}/{id}` | 200, 404 |
| `POST` | `/api/{resource}` | 201, 400 |
| `PUT` | `/api/{resource}/{id}` | 204, 400, 404 |
| `DELETE` | `/api/{resource}/{id}` | 204, 404, 409 |

`DELETE` returns 409 when other records still use the item:

| Resource | Fields | 409 when it still has |
|---|---|---|
| `categories` | `name` | products |
| `suppliers` | `name`, `contactEmail`, `phone` | products |
| `warehouses` | `name`, `location` | stock items or low-stock alerts |

Products are next. Sample requests are in [`src/Api/Api.http`](src/Api/Api.http).

## Planned Features

- **Inventory tracking**: products, categories, suppliers, warehouses, and per-warehouse stock levels
- **Stock movements**: recording in/out/adjustment operations with full history and audit trail
- **Automatic low-stock alerts**: threshold-based, event-driven via Kafka, with manual resolution
- **Role-based access control**: Admin / Manager / Viewer via JWT
- **Filtering & pagination** on all list endpoints
- **Centralized error handling**, request validation, and structured logging
- **Full Docker setup**: the API and the worker start together with the infrastructure

## Roadmap

- [x] Project & solution structure
- [x] Docker Compose skeleton (PostgreSQL + Kafka, KRaft mode)
- [x] Database connection & first migration
- [x] Domain entities, DbContext configuration & seed data
- [ ] Core CRUD API — in progress: categories, suppliers and warehouses are implemented; products are next
- [ ] Stock movement logic & threshold checks
- [ ] Kafka producer/consumer & alert persistence
- [ ] JWT authentication & role-based authorization
- [ ] Cross-cutting concerns (error handling, validation, logging)
- [ ] Test coverage (unit + integration)
- [ ] Full Docker setup & demo data
- [ ] CI pipeline & documentation polish

## Running Locally

You need the .NET 10 SDK, Docker, and the EF Core tools (`dotnet tool install --global dotnet-ef`).

1. Create a `.env` file next to `docker-compose.yml`:

   ```env
   POSTGRES_PASSWORD=your_password
   PGADMIN_EMAIL=you@example.com
   PGADMIN_PASSWORD=your_pgadmin_password
   ```

2. Create `src/Api/appsettings.Development.json` with the same database password:

   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Host=localhost;Port=5432;Database=stocksentry;Username=stocksentry;Password=your_password"
     }
   }
   ```

3. Start the infrastructure, apply the migrations and run the API:

   ```bash
   docker compose up -d
   dotnet ef database update --project src/Infrastructure --startup-project src/Api
   dotnet run --project src/Api
   ```

The API adds seed data on the first start. Swagger UI is at `http://localhost:5139/swagger`, pgAdmin at `http://localhost:5050`, Kafka UI at `http://localhost:8080`.

Both files with passwords are in `.gitignore`.

---

*This is a learning/portfolio project — feedback and suggestions are welcome.*
