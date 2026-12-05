namespace Bookings.Domain.DomainExceptions
{
    public sealed class InvalidBookingIdException : DomainException
    {
        public InvalidBookingIdException()
            : base(BookingErrors.InvalidId) { }
    }
}
