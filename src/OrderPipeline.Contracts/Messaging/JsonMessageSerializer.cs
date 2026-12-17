using System.Text.Json;

namespace OrderPipeline.Contracts.Messaging;

/// <summary>One place that defines how events are turned into bytes on the wire and back.</summary>
public static class JsonMessageSerializer
{
    public const string ContentType = "application/json";

    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    public static byte[] Serialize<T>(T message) => JsonSerializer.SerializeToUtf8Bytes(message, Options);

    public static T Deserialize<T>(ReadOnlySpan<byte> body) =>
        JsonSerializer.Deserialize<T>(body, Options)
        ?? throw new JsonException($"Message body was empty or null; expected {typeof(T).Name}.");
}