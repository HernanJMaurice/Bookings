namespace Bookings.Domain.DomainExceptions
{
    public sealed class StartInPastException : DomainException
    {
        public StartInPastException()
            : base(BookingErrors.StartInPast) { }
    }
}
