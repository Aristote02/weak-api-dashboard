# Infrastructure

Compose configs and runtime assets used by `docker-compose.yml` at the repo root.

| Folder | Purpose |
|---|---|
| `docker/` | One folder per service (`DataIngestor/Dockerfile`, …) — room for `Dockerfile.dev` / `Dockerfile.prod` later |
| `postgres/` | Database bootstrap (`init.sql`) |
| `rabbitmq/` | Broker config, plugins, and queue/exchange definitions |
| `prometheus/` | Scrape configuration for service metrics |
| `grafana/` | Provisioned datasource + overview dashboard |

## Docker layout

```text
docker/
├── DataIngestor/Dockerfile
├── DataProcessor/Dockerfile
├── GraphQLGateway/Dockerfile
├── NotificationService/Dockerfile
└── Frontend/Dockerfile          # ready for later — not in compose yet
```

Build context is the repo root (`.`) with `.dockerignore` keeping images lean.

Credentials for local compose are defined in `.env` (copy from `.env.example`). Never commit `.env`.
