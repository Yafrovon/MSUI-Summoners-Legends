using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace ScrollsAndSlots.PackBuilder.Packaging;

public static class JsonSupport
{
    public static JsonSerializerOptions SerializerOptions { get; } = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = false,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        RespectNullableAnnotations = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    public static byte[] SerializeCanonical<T>(T value)
    {
        JsonNode node = JsonSerializer.SerializeToNode(value, SerializerOptions)
            ?? throw new InvalidOperationException("The JSON value cannot be null.");

        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream, new JsonWriterOptions
        {
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            Indented = false,
        }))
        {
            WriteCanonical(writer, node);
        }

        return stream.ToArray();
    }

    public static T DeserializeStrict<T>(ReadOnlySpan<byte> utf8)
    {
        return JsonSerializer.Deserialize<T>(WithoutUtf8Bom(utf8), SerializerOptions)
            ?? throw new InvalidDataException("JSON document was null.");
    }

    public static byte[] CanonicalizeDocument(ReadOnlySpan<byte> utf8)
    {
        JsonNode node = JsonNode.Parse(WithoutUtf8Bom(utf8))
            ?? throw new InvalidDataException("JSON document was null.");

        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream, new JsonWriterOptions
        {
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            Indented = false,
        }))
        {
            WriteCanonical(writer, node);
        }

        return stream.ToArray();
    }

    private static ReadOnlySpan<byte> WithoutUtf8Bom(ReadOnlySpan<byte> utf8) =>
        utf8.Length >= 3 && utf8[0] == 0xef && utf8[1] == 0xbb && utf8[2] == 0xbf
            ? utf8[3..]
            : utf8;

    private static void WriteCanonical(Utf8JsonWriter writer, JsonNode? node)
    {
        switch (node)
        {
            case null:
                writer.WriteNullValue();
                return;
            case JsonObject jsonObject:
                writer.WriteStartObject();
                foreach ((string propertyName, JsonNode? propertyValue) in jsonObject
                    .OrderBy(static property => property.Key, StringComparer.Ordinal))
                {
                    writer.WritePropertyName(propertyName);
                    WriteCanonical(writer, propertyValue);
                }

                writer.WriteEndObject();
                return;
            case JsonArray jsonArray:
                writer.WriteStartArray();
                foreach (JsonNode? item in jsonArray)
                {
                    WriteCanonical(writer, item);
                }

                writer.WriteEndArray();
                return;
            case JsonValue jsonValue:
                jsonValue.WriteTo(writer, SerializerOptions);
                return;
            default:
                throw new InvalidDataException($"Unsupported JSON node type {node.GetType().Name}.");
        }
    }
}
