# shared-contracts

Shared integration contracts for the order-processing platform: the integration event and DTO shapes that services publish, consume, or exchange over HTTP.

This library has no runtime dependencies on any single service — it exists so that `ordering-service`, `inventory-service`, and `notification-service` can agree on message shapes without coupling to each other's internals.

## Consumers

- `ordering-service` — publishes `OrderCreatedEvent`
- `inventory-service` — consumes `OrderCreatedEvent`, publishes `StockUpdatedEvent`
- `notification-service` — consumes `OrderCreatedEvent` and `StockUpdatedEvent`
- `ordering-service` — consumes `ProductDto` responses from `catalog-service`

## Target framework

.NET 8 (`net8.0`), pinned via `global.json` / `Directory.Build.props`.
