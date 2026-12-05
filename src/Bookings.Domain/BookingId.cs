using Bookings.Domain.DomainExceptions;

namespace Bookings.Domain
{
    public sealed record BookingId
    {
        public Guid Value { get; }

        private BookingId(Guid value) => Value = value;

        public static BookingId New() => new(Guid.NewGuid());

        public static BookingId Create(Guid value) {
            if (value == Guid.Empty)
                throw new InvalidBookingIdException();

            return new BookingId(value);
        }

        public override string ToString() => Value.ToString();
    }
}
