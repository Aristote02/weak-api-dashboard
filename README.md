# Weak API Dashboard

Microservices dashboard that consumes an unstable external API, processes data via a message queue, and exposes it through GraphQL with real-time SignalR notifications.

> **Aurora Meters** is the Angular frontend of this project.

## Status

- ✅ End-to-end pipeline working locally: unstable API → Data Ingestor → RabbitMQ → Data Processor → Postgres → GraphQL Gateway → SignalR → Angular
- ✅ Per-service CI (build, tests, architecture tests, Docker) and Gitleaks secret scanning
- 🚧 Frontend runs locally (`npm start`) and is not yet part of `docker compose`

## Screenshots

**Live overview**

![Live overview](docs/images/hero.png)

| Live feed (SignalR) | Trends per utility |
|---|---|
| ![Live feed](docs/images/live-feed.png) | ![Trends](docs/images/trends.png) |

## Architecture

| Service | Responsibility |
|---|---|
| **Data Ingestor** | Fetches data from the unstable API and publishes to the queue |
| **Data Processor** | Consumes queue messages and persists them to the database |
| **GraphQL Gateway** | Strongly-typed GraphQL API with filtering, pagination, and aggregations |
| **Notification Service** | Real-time updates to clients via SignalR/WebSockets |
| **Frontend** | Angular 22 dashboard (charts, latest values, aggregations) |

## Repository layout

```
├── docker-compose.yml
├── .env.example
├── src/
│   ├── Services/
│   │   ├── DataIngestor/
│   │   │   └── DataIngestor.slnx     # open this in Visual Studio
│   │   ├── DataProcessor/
│   │   │   └── DataProcessor.slnx
│   │   ├── GraphQLGateway/
│   │   │   └── GraphQLGateway.slnx
│   │   └── NotificationService/
│   │       └── NotificationService.slnx
│   ├── Frontend/                   # Angular 22 (local dev; not in compose yet)
│   ├── Shared/
│   │   ├── Shared.slnx
│   │   ├── Contracts/              # Shared message contracts (RabbitMQ events)
│   │   ├── BuildingBlocks/
│   │   └── SharedKernel/
│   └── Infrastructure/
│       ├── docker/                 # Per-service folders (DataIngestor/Dockerfile, …)
│       ├── postgres/               # DB init scripts
│       ├── rabbitmq/               # Broker config + queue definitions
│       ├── prometheus/             # Metrics scrape config
│       └── grafana/                # Dashboards + provisioning
├── docs/
└── .github/workflows/              # One pipeline per service + frontend
    ├── frontend.yml
    ├── ingestor.yml
    ├── processor.yml
    ├── graphql.yml
    └── notification.yml
    └── secret-scan.yml
```

## Prerequisites

- .NET 10 SDK
- Docker / Docker Compose
- Node.js 24+ (for the Angular frontend)

## Getting started

```bash
# Copy environment template and set local credentials (never commit .env)
cp .env.example .env

# Clone WeakApp once (required — remote git build contexts fail on Windows Docker)
git clone --depth 1 https://github.com/nantonov/WeakApp.git vendor/WeakApp

# Run backend + infrastructure (reads variables from .env)
docker compose up --build

# In a second terminal — Angular frontend (not in compose yet)
cd src/Frontend
npm install
npm start
```

`WEAK_API_KEY` in `.env` must match WeakApp (`supersecret` in the upstream demo).
`vendor/WeakApp/` is gitignored; re-clone if you delete it.

## Recommended implementation order

Build and verify incrementally — each stage should be a working milestone:

```
Infrastructure (Weak API, Postgres, RabbitMQ, Prometheus/Grafana)
    → Data Ingestor → RabbitMQ
    → Data Processor → Postgres
    → GraphQL Gateway
    → Notification Service
    → Angular frontend (wire into compose last)
```

## Secrets & configuration

- **Never commit** `.env`, `appsettings.Local.json`, certificates, or API keys.
- Copy `.env.example` → `.env` and set your local values before `docker compose up`.
- For .NET services, use **User Secrets** locally (`dotnet user-secrets`) or environment variables in Docker/CI.
- Running **Data Ingestor** with `dotnet run` (outside Docker) against local RabbitMQ:

  ```bash
  cd src/Services/DataIngestor/DataIngestor.Api
  dotnet user-secrets set "ConnectionStrings:RabbitMq" "amqp://weakapi:YOUR_PASSWORD@localhost:5672/"
  ```

- Running **Data Processor** with `dotnet run` (outside Docker):

  ```bash
  cd src/Services/DataProcessor/DataProcessor.Api
  dotnet user-secrets set "ConnectionStrings:Postgres" "Host=localhost;Port=5432;Database=weakapi;Username=weakapi;Password=YOUR_PASSWORD"
  dotnet user-secrets set "ConnectionStrings:RabbitMq" "amqp://weakapi:YOUR_PASSWORD@localhost:5672/"
  ```

- Running **GraphQL Gateway** with `dotnet run` (outside Docker):

  ```bash
  cd src/Services/GraphQLGateway/GraphQLGateway.API
  dotnet user-secrets set "ConnectionStrings:Postgres" "Host=localhost;Port=5432;Database=weakapi;Username=weakapi;Password=YOUR_PASSWORD"
  ```

- Running **Notification Service** with `dotnet run` (outside Docker):

  ```bash
  cd src/Services/NotificationService/NotificationService.Api
  dotnet user-secrets set "ConnectionStrings:RabbitMq" "amqp://weakapi:YOUR_PASSWORD@localhost:5672/"
  ```

  Use the same credentials as in your `.env`. In Docker Compose, connection strings are injected automatically.
- A **Gitleaks** workflow (`.github/workflows/secret-scan.yml`) scans every push and PR.

## Layer dependencies

Clean Architecture microservices follow:

```
Api → Application, Infrastructure
Infrastructure → Application, Domain
Application → Domain
Domain → (none)
```

Notification Service (N-Layer):

```
Api → BusinessLogic
BusinessLogic → (none)
```

**ArchUnitNET** architecture tests in each `*.Tests` project enforce these rules in CI.

## CI/CD

Each microservice and the frontend has a dedicated GitHub Actions workflow under `.github/workflows/`.
Path filters ensure only the changed project's pipeline runs (build, lint, unit + architecture tests, Docker image).

| Workflow | Purpose |
|---|---|
| `ingestor.yml` / `processor.yml` / `graphql.yml` / `notification.yml` | Per-service build, tests, Docker |
| `frontend.yml` | Angular lint, test, build, Docker |
| `secret-scan.yml` | Gitleaks secret detection |

## Local ports

| Service | URL |
|---|---|
| Frontend | http://localhost:4200 (`npm start` — not in compose yet) |
| GraphQL Gateway | http://localhost:5003 |
| Notification Service | http://localhost:5004 |
| Data Ingestor | http://localhost:5001 |
| Data Processor | http://localhost:5002 |
| WeakApp (unstable API) | http://localhost:8080 |
| Postgres | localhost:5432 |
| RabbitMQ management | http://localhost:15672 |
| Prometheus | http://localhost:9090 |
| Grafana | http://localhost:3000 |

Credentials are defined in your local `.env` file (see `.env.example`).

## Unstable external API

See [nantonov/WeakApp](https://github.com/nantonov/WeakApp). Set `WEAK_API_KEY` in `.env` (the public WeakApp demo uses header `X-Api-Key`).
