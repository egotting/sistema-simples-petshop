using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace desafio_tecnico.domain.model.DTOs.Extensions;

public class JsonParse : JsonConverter<DateTimeOffset>
{
    private const string format = "yyyy-MM-dd HH:mm";

    public override DateTimeOffset Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var str = reader.GetString();
        if (string.IsNullOrEmpty(str))
            return DateTimeOffset.MaxValue;
        return DateTimeOffset.ParseExact(str, format, CultureInfo.InvariantCulture);
    }

    public override void Write(Utf8JsonWriter writer, DateTimeOffset value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString(format));
    }
}