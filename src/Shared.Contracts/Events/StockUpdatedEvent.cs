namespace Shared.Contracts.Events;

/// <summary>
/// Published by inventory-service whenever a product's on-hand quantity changes
/// as a result of order fulfillment. Consumed by notification-service.
/// </summary>
public record StockUpdatedEvent
{
    public Guid ProductId { get; init; }

    public int QuantityOnHand { get; init; }

    public DateTimeOffset UpdatedAtUtc { get; init; }
}
