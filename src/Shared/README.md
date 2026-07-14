# Shared libraries

Cross-service contracts and building blocks used by multiple microservices.

```
Shared/
├── Contracts/          # Message & API contracts (e.g. RabbitMQ events)
│   └── Events/
├── BuildingBlocks/     # Reusable infrastructure helpers
└── SharedKernel/       # Shared domain primitives
```

Reference `Shared.Contracts` from Application layers when defining queue messages so ingestor and processor share the same event shape.
