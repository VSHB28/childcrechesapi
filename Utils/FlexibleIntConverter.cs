using System.Text.Json;
using System.Text.Json.Serialization;

namespace ChildCreches.Utils;

/// <summary>
/// Custom JSON converter that can handle both string and integer values for int properties
/// </summary>
public class FlexibleIntConverter : JsonConverter<int?>
{
    public override int? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
        {
            return null;
        }

        if (reader.TokenType == JsonTokenType.Number)
        {
            return reader.GetInt32();
        }

        if (reader.TokenType == JsonTokenType.String)
        {
            var stringValue = reader.GetString();
            if (string.IsNullOrEmpty(stringValue))
            {
                return null;
            }
            
            if (int.TryParse(stringValue, out int result))
            {
                return result;
            }
            
            // Handle special string values for CenterSetting and CenterSubSetting
            return ConvertStringToInt(stringValue);
        }

        throw new JsonException($"Unable to convert to int. TokenType: {reader.TokenType}, Value: {reader.GetString()}");
    }

    private static int? ConvertStringToInt(string value)
    {
        // Handle special cases for CenterSetting and CenterSubSetting
        switch (value.ToLowerInvariant())
        {
            case "non – worksite":
            case "non-worksite":
            case "non worksite":
                return 1;
            case "bricklin":
                return 1;
            case "worksite":
                return 2;
            case "urban":
                return 2;
            case "rural":
                return 3;
            default:
                // Try to parse as number
                if (int.TryParse(value, out int result))
                {
                    return result;
                }
                return null;
        }
    }

    public override void Write(Utf8JsonWriter writer, int? value, JsonSerializerOptions options)
    {
        if (value.HasValue)
        {
            writer.WriteNumberValue(value.Value);
        }
        else
        {
            writer.WriteNullValue();
        }
    }
}

/// <summary>
/// Custom JSON converter for non-nullable int properties
/// </summary>
public class FlexibleIntRequiredConverter : JsonConverter<int>
{
    public override int Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Number)
        {
            return reader.GetInt32();
        }

        if (reader.TokenType == JsonTokenType.String)
        {
            var stringValue = reader.GetString();
            if (int.TryParse(stringValue, out int result))
            {
                return result;
            }
        }

        throw new JsonException($"Unable to convert to int. TokenType: {reader.TokenType}");
    }

    public override void Write(Utf8JsonWriter writer, int value, JsonSerializerOptions options)
    {
        writer.WriteNumberValue(value);
    }
}
