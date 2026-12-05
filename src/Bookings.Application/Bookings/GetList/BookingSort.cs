using System.Diagnostics.CodeAnalysis;

namespace Bookings.Application.Bookings.GetList
{
    public sealed record BookingSort(BookingSortField Field, bool Descending)
    {
        private static readonly Dictionary<string, BookingSortField> FieldsByName = new Dictionary<string, BookingSortField>(StringComparer.OrdinalIgnoreCase)
        {
            ["resourceId"] = BookingSortField.ResourceId,
            ["status"] = BookingSortField.Status,
            ["start"] = BookingSortField.Start,
            ["end"] = BookingSortField.End
        };

        public static BookingSort Default { get; } = new BookingSort(BookingSortField.Start, false);

        public static bool TryParse(string? value, [NotNullWhen(true)] out BookingSort? sort) {
            sort = null;

            if (string.IsNullOrWhiteSpace(value)) {
                sort = Default;
                return true;
            }

            string[] parts = value.Trim().Split(':');

            if (parts.Length > 2 || !FieldsByName.TryGetValue(parts[0].Trim(), out BookingSortField field))
                return false;

            bool descending = false;

            if (parts.Length == 2) {
                string direction = parts[1].Trim();

                if (direction.Equals("desc", StringComparison.OrdinalIgnoreCase))
                    descending = true;
                else if (!direction.Equals("asc", StringComparison.OrdinalIgnoreCase))
                    return false;
            }

            sort = new BookingSort(field, descending);
            return true;
        }
    }
}
