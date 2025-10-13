using System.Text.Json;
using System.Text.Json.Serialization;

namespace ChildCreches.Utils;

public class DateTimeConverter : JsonConverter<DateTime>
{
    public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String)
        {
            string dateString = reader.GetString() ?? string.Empty;
            if (DateTime.TryParse(dateString, out DateTime result))
            {
                return result;
            }
        }
        else if (reader.TokenType == JsonTokenType.Number)
        {
            // Handle Unix timestamp
            long unixTime = reader.GetInt64();
            return DateTimeOffset.FromUnixTimeSeconds(unixTime).DateTime;
        }
        
        throw new JsonException($"Unable to convert \"{reader.GetString()}\" to DateTime.");
    }

    public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
    {
        // Format: "2025-10-08T13:17:03.207372"
        string formattedDateTime = value.ToString("yyyy-MM-ddTHH:mm:ss.ffffff");
        writer.WriteStringValue(formattedDateTime);
    }
}

public class DateTimeNullableConverter : JsonConverter<DateTime?>
{
    public override DateTime? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
        {
            return null;
        }
        
        if (reader.TokenType == JsonTokenType.String)
        {
            string dateString = reader.GetString() ?? string.Empty;
            if (string.IsNullOrEmpty(dateString))
            {
                return null;
            }
            
            if (DateTime.TryParse(dateString, out DateTime result))
            {
                return result;
            }
        }
        else if (reader.TokenType == JsonTokenType.Number)
        {
            // Handle Unix timestamp
            long unixTime = reader.GetInt64();
            return DateTimeOffset.FromUnixTimeSeconds(unixTime).DateTime;
        }
        
        throw new JsonException($"Unable to convert \"{reader.GetString()}\" to DateTime?.");
    }

    public override void Write(Utf8JsonWriter writer, DateTime? value, JsonSerializerOptions options)
    {
        if (value.HasValue)
        {
            // Format: "2025-10-08T13:17:03.207372"
            string formattedDateTime = value.Value.ToString("yyyy-MM-ddTHH:mm:ss.ffffff");
            writer.WriteStringValue(formattedDateTime);
        }
        else
        {
            writer.WriteNullValue();
        }
    }
}
