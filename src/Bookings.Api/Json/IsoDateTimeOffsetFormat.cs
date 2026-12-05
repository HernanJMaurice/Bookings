using System.Globalization;
using System.Text.RegularExpressions;

namespace Bookings.Api.Json
{
    public static class IsoDateTimeOffsetFormat
    {
        public const string Example = "2027-03-01T10:00:00+01:00 o 2027-03-01T09:00:00Z";

        private static readonly Regex OffsetAtEnd = new(@"(Z|[+-]\d{2}:\d{2})$", RegexOptions.Compiled | RegexOptions.IgnoreCase, TimeSpan.FromMilliseconds(100));

        public static bool TryParse(string? value, out DateTimeOffset result) {
            result = default;

            return !string.IsNullOrWhiteSpace(value)
                && OffsetAtEnd.IsMatch(value)
                && DateTimeOffset.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out result);
        }
    }
}
