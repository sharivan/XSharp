using System.Text.Json;
using System.Text.Json.Serialization;
using System.Globalization;
using XSharp.Math.Fixed;

namespace XSharp.Exporter.JSON;

internal class FixedSingleConverter : JsonConverter<FixedSingle>
{
    public override FixedSingle Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var valueStr = reader.GetString();
        if (valueStr.Contains('_'))
        {
            var parts = valueStr.Split('_', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 2) throw new JsonException("Invalid legacy fixed-point value.");
            int pixel = int.Parse(parts[0], CultureInfo.InvariantCulture);
            double subPixel = double.Parse(parts[1], CultureInfo.InvariantCulture);
            return new FixedSingle(pixel, subPixel);
        }

        return new FixedSingle(double.Parse(valueStr, CultureInfo.InvariantCulture));
    }

    public override void Write(Utf8JsonWriter writer, FixedSingle value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString());
    }
}
