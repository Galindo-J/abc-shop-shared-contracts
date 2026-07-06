# abc-shop-shared-contracts

Shared integration contracts for the ABC Shop order-processing platform: the integration event and DTO shapes that services publish, consume, or exchange over HTTP.

This library has no runtime dependencies on any single service — it exists so that `abc-shop-ordering-service`, `abc-shop-inventory-service`, and `abc-shop-notification-service` can agree on message shapes without coupling to each other's internals.

## Consumers

- `abc-shop-ordering-service` — publishes `OrderCreatedEvent`
- `abc-shop-inventory-service` — consumes `OrderCreatedEvent`, publishes `StockUpdatedEvent`
- `abc-shop-notification-service` — consumes `OrderCreatedEvent` and `StockUpdatedEvent`
- `abc-shop-ordering-service` — consumes `ProductDto` responses from `abc-shop-catalog-service`

## Target framework

.NET 10 (`net10.0`), pinned via `global.json` / `Directory.Build.props`.

Find me before passing
