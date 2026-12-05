namespace Bookings.Domain.DomainExceptions
{
    public sealed class InvalidCancellationReasonException : DomainException
    {
        public InvalidCancellationReasonException()
            : base(BookingErrors.InvalidCancellationReason) { }
    }
}
