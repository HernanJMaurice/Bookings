using Bookings.Api.Json;

namespace Bookings.Api.Binding
{
    public readonly record struct IsoDateTimeOffset(DateTimeOffset Value)
    {
        public static bool TryParse(string? value, IFormatProvider? provider, out IsoDateTimeOffset result) {
            if (IsoDateTimeOffsetFormat.TryParse(value, out DateTimeOffset parsed)) {
                result = new IsoDateTimeOffset(parsed);
                return true;
            }

            result = default;
            return false;
        }
    }
}
