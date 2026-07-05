namespace Shared.Contracts.Events;

/// <summary>
/// Published by ordering-service after an order is persisted. Consumed by
/// inventory-service (to decrement stock) and notification-service (to notify the customer).
/// </summary>
public record OrderCreatedEvent
{
    public Guid OrderId { get; init; }

    public Guid CustomerId { get; init; }

    public DateTimeOffset CreatedAtUtc { get; init; }

    public IReadOnlyCollection<OrderLineItem> Items { get; init; } = Array.Empty<OrderLineItem>();

    public decimal TotalAmount { get; init; }
}

public record OrderLineItem
{
    public Guid ProductId { get; init; }

    public int Quantity { get; init; }

    public decimal UnitPrice { get; init; }
}
