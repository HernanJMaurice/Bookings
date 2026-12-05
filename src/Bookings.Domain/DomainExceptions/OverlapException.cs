namespace Bookings.Domain.DomainExceptions
{
    public sealed class OverlapException : DomainException
    {
        public OverlapException()
            : base(BookingErrors.Overlap) { }
    }
}
