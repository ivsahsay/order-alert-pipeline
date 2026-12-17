using Microsoft.Extensions.Logging;
using RabbitMQ.Client;

namespace OrderPipeline.Contracts.Messaging;

/// <summary>
/// Opens a connection to RabbitMQ, retrying while the broker is still starting
/// (common with docker compose, where apps can start before the broker is ready).
/// </summary>
public static class RabbitMqConnector
{
    public static async Task<IConnection> ConnectAsync(
        RabbitMqOptions options, string clientName, ILogger logger, CancellationToken ct)
    {
        var factory = new ConnectionFactory
        {
            HostName = options.HostName,
            Port = options.Port,
            UserName = options.UserName,
            Password = options.Password,
            VirtualHost = options.VirtualHost,
            ClientProvidedName = clientName,          // shows up in the management UI
            AutomaticRecoveryEnabled = true,          // reconnect automatically if the network drops
            TopologyRecoveryEnabled = true,           // re-create consumers after reconnecting
        };

        var delay = TimeSpan.FromSeconds(1);
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                var connection = await factory.CreateConnectionAsync(ct);
                logger.LogInformation("Connected to RabbitMQ at {Host}:{Port} as {Client}",
                    options.HostName, options.Port, clientName);
                return connection;
            }
            catch (Exception ex) when (ex is not OperationCanceledException && attempt < 10)
            {
                logger.LogWarning("RabbitMQ not reachable (attempt {Attempt}): {Error}. Retrying in {Delay}s",
                    attempt, ex.Message, delay.TotalSeconds);
                await Task.Delay(delay, ct);
                delay = TimeSpan.FromSeconds(Math.Min(delay.TotalSeconds * 2, 30));
            }
        }
    }
}