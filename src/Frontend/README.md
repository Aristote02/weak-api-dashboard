# Aurora Meters — Angular 22 frontend

Real-time meter reading dashboard ported from the React Aurora Meters POC.
Uses GraphQL (`@apollo/client`) with mock fallback, SignalR live stream, Chart.js
area charts, and Tailwind CSS v4 with the aurora glass design tokens.

```bash
npm install
npm start      # http://localhost:4200
npm run build
npm test
```

## Environment

| Key | Development | Production |
|---|---|---|
| `graphqlUrl` | `http://localhost:5003/graphql` | `/graphql` |
| `signalrHubUrl` | `http://localhost:5004/hubs/notifications` | `/hubs/notifications` |

When GraphQL or SignalR is unreachable, the UI falls back to local mock data / a
mock event stream so the dashboard remains usable during development.

## Structure

```
src/
├── app/
│   ├── core/
│   │   ├── models/meter-reading.ts
│   │   ├── services/graphql-api.service.ts
│   │   ├── services/notification-hub.service.ts
│   │   └── utils/          # mock-data, export-csv, chart-series
│   ├── features/dashboard/ # route + hero, filters, live feed, chart, aggregations
│   ├── shared/components/  # aurora-background, scroll-reveal
│   ├── app.ts              # router-outlet only
│   ├── app.config.ts
│   └── app.routes.ts
├── environments/
└── styles.scss             # design tokens + Tailwind + glass/aurora utilities
```
