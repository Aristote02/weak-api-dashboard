# Weak API Dashboard — Angular 22 frontend

```bash
npm install
npm start      # http://localhost:4200
npm run build
npm test
```

## Structure

```
src/
├── app/
│   ├── core/           # models, API + SignalR service stubs
│   ├── features/
│   │   └── dashboard/  # main dashboard route
│   ├── shared/         # shared components / utils
│   ├── app.ts
│   ├── app.config.ts
│   └── app.routes.ts
└── environments/       # prod + development endpoints
```
