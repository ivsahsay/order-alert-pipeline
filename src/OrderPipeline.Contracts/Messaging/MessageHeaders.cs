using System.Text;

namespace OrderPipeline.Contracts.Messaging;

/// <summary>Custom AMQP header names, plus a helper to read them back.</summary>
public static class MessageHeaders
{
    public const string RetryCount = "x-retry-count";
    public const string ErrorType = "x-error-type";
    public const string ErrorMessage = "x-error-message";
    public const string FailedAtUtc = "x-failed-at-utc";

    /// <summary>RabbitMQ delivers string headers as UTF-8 byte arrays; this turns them back into strings.</summary>
    public static string? GetString(IDictionary<string, object?>? headers, string key) =>
        headers is not null && headers.TryGetValue(key, out var value)
            ? value switch
            {
                byte[] bytes => Encoding.UTF8.GetString(bytes),
                null => null,
                _ => value.ToString(),
            }
            : null;

    public static int GetInt(IDictionary<string, object?>? headers, string key) =>
        headers is not null && headers.TryGetValue(key, out var value)
            ? value switch
            {
                int i => i,
                long l => (int)l,
                byte[] bytes when int.TryParse(Encoding.UTF8.GetString(bytes), out var parsed) => parsed,
                _ => 0,
            }
            : 0;
}