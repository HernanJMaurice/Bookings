using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace Bookings.Api.Json
{
    // Exige que las fechas del JSON lleguen en ISO 8601 con offset (Z o ±hh:mm). Sin offset → JsonException → 400.
    public sealed class StrictDateTimeOffsetConverter : JsonConverter<DateTimeOffset>
    {
        private static readonly Regex OffsetAtEnd = new(@"(Z|[+-]\d{2}:\d{2})$", RegexOptions.Compiled | RegexOptions.IgnoreCase, TimeSpan.FromMilliseconds(100));

        public override DateTimeOffset Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) {
            if (reader.TokenType != JsonTokenType.String)
                throw new JsonException("La fecha debe ser un texto en formato ISO 8601 con offset.");

            string? value = reader.GetString();

            if (string.IsNullOrWhiteSpace(value)
                || !OffsetAtEnd.IsMatch(value)
                || !DateTimeOffset.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTimeOffset result))
                throw new JsonException("La fecha debe estar en formato ISO 8601 con offset, por ejemplo 2026-12-10T10:00:00+01:00 o 2026-12-10T09:00:00Z.");

            return result;
        }

        public override void Write(Utf8JsonWriter writer, DateTimeOffset value, JsonSerializerOptions options) =>
            writer.WriteStringValue(value.ToString("O", CultureInfo.InvariantCulture));
    }
}
