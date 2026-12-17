using RabbitMQ.Client;

namespace OrderPipeline.Contracts.Messaging;

/// <summary>
/// Names and declaration of every exchange and queue in the pipeline.
/// Every service calls DeclareAsync on start-up.
/// Declarations are idempotent, so it does not matter which service starts first.
/// </summary>
public static class Topology
{
    public const string OrdersExchange = "orders";
    public const string OrderSubmittedRoutingKey = "order.submitted";
    public const string ProcessingQueue = "orders.processing";

    public const string RetryExchange = "orders.retry";
    public const string RetryQueue = "orders.retry.wait";

    public const string DeadLetterExchange = "orders.dead-letter";
    public const string FailedQueue = "orders.failed";

    public static async Task DeclareAsync(IChannel channel, CancellationToken ct = default)
    {
        // Main path: a direct exchange routes order.submitted events to the processing queue.
        await channel.ExchangeDeclareAsync(OrdersExchange, ExchangeType.Direct, durable: true, cancellationToken: ct);
        await channel.ExchangeDeclareAsync(RetryExchange, ExchangeType.Direct, durable: true, cancellationToken: ct);
        await channel.ExchangeDeclareAsync(DeadLetterExchange, ExchangeType.Fanout, durable: true, cancellationToken: ct);

        // Messages rejected from the processing queue (e.g. unreadable JSON) go to the dead-letter exchange.
        await channel.QueueDeclareAsync(ProcessingQueue, durable: true, exclusive: false, autoDelete: false,
            arguments: new Dictionary<string, object?>
            {
                ["x-dead-letter-exchange"] = DeadLetterExchange,
            },
            cancellationToken: ct);
        await channel.QueueBindAsync(ProcessingQueue, OrdersExchange, OrderSubmittedRoutingKey, cancellationToken: ct);

        // Retry "waiting room": nobody consumes this queue. Each message carries an expiration (TTL);
        // when it expires RabbitMQ dead-letters it back to the main exchange, which redelivers it.
        await channel.QueueDeclareAsync(RetryQueue, durable: true, exclusive: false, autoDelete: false,
            arguments: new Dictionary<string, object?>
            {
                ["x-dead-letter-exchange"] = OrdersExchange,
                ["x-dead-letter-routing-key"] = OrderSubmittedRoutingKey,
            },
            cancellationToken: ct);
        await channel.QueueBindAsync(RetryQueue, RetryExchange, OrderSubmittedRoutingKey, cancellationToken: ct);

        // Final stop for orders that could not be processed. The Alerting service consumes it.
        await channel.QueueDeclareAsync(FailedQueue, durable: true, exclusive: false, autoDelete: false,
            arguments: null, cancellationToken: ct);
        await channel.QueueBindAsync(FailedQueue, DeadLetterExchange, routingKey: string.Empty, cancellationToken: ct);
    }
}