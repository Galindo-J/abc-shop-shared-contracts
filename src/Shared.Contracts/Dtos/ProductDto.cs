namespace Shared.Contracts.Dtos;

/// <summary>
/// Returned by catalog-service's public API and consumed by ordering-service
/// when validating line items on a new order.
/// </summary>
public record ProductDto
{
    public Guid Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public string Sku { get; init; } = string.Empty;

    public decimal Price { get; init; }

    public bool IsActive { get; init; }
}
