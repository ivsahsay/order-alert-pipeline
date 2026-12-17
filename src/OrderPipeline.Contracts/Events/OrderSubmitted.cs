namespace OrderPipeline.Contracts.Events;

/// <summary>
/// The event published when a customer submits an order.
/// An event describes something that already happened, so it is named in the past tense
/// and is immutable (a record with init-only properties).
/// </summary>
public sealed record OrderSubmitted
{
    public required Guid OrderId { get; init; }
    public required string CustomerId { get; init; }
    public required IReadOnlyList<OrderLine> Lines { get; init; }
    public required DateTimeOffset SubmittedAtUtc { get; init; }

    public decimal Total => Lines.Sum(l => l.Quantity * l.UnitPrice);
}

public sealed record OrderLine(string Sku, int Quantity, decimal UnitPrice);