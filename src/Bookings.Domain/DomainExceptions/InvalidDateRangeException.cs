namespace Bookings.Domain.DomainExceptions
{
    public sealed class InvalidDateRangeException : DomainException
    {
        public InvalidDateRangeException()
            : base(BookingErrors.InvalidDateRange) { }
    }
}
