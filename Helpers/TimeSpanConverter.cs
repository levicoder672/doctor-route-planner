using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace DoctorRoutePlanner.Helpers
{
    // This class teaches the JSON serializer how to read/write the "HH:mm" format
    public class TimeSpanConverter : JsonConverter<TimeSpan>
    {
        public override TimeSpan Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var value = reader.GetString();
            return TimeSpan.ParseExact(value!, "g", CultureInfo.InvariantCulture);
        }

        public override void Write(Utf8JsonWriter writer, TimeSpan value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString("g", CultureInfo.InvariantCulture));
        }
    }
}