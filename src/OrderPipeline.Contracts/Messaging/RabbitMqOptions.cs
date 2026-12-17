namespace OrderPipeline.Contracts.Messaging;

/// <summary>Connection and tuning settings, bound from the "RabbitMq" section of appsettings.json.</summary>
public sealed class RabbitMqOptions
{
    public const string SectionName = "RabbitMq";

    public string HostName { get; set; } = "localhost";
    public int Port { get; set; } = 5672;
    public string UserName { get; set; } = "guest";
    public string Password { get; set; } = "guest";
    public string VirtualHost { get; set; } = "/";

    /// <summary>How many unacknowledged messages a consumer may hold at once (back-pressure).</summary>
    public ushort PrefetchCount { get; set; } = 10;

    /// <summary>How many times a transient failure is retried before the order is dead-lettered.</summary>
    public int MaxRetryAttempts { get; set; } = 3;

    /// <summary>How long a failed message waits in the retry queue before it is redelivered.</summary>
    public int RetryDelayMs { get; set; } = 5000;
}