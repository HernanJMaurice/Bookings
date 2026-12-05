using Bookings.Domain.DomainExceptions;

namespace Bookings.Domain
{
    public sealed record DateRange
    {
        public DateTimeOffset Start { get; }
        public DateTimeOffset End { get; }

        private DateRange(DateTimeOffset start, DateTimeOffset end) { 
            Start = start;
            End = end;
        }

        public static DateRange Create(DateTimeOffset start, DateTimeOffset end) {
            if (start >= end)
                throw new InvalidDateRangeException();

            return new DateRange(start.ToUniversalTime(), end.ToUniversalTime());
        }

        public bool Overlaps(DateRange other) {
            ArgumentNullException.ThrowIfNull(other);

            return Start < other.End && other.Start < End;
        }
    }
}
