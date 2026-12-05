namespace Bookings.Domain.DomainExceptions
{
    public sealed class InvalidResourceException : DomainException
    {
        public InvalidResourceException()
            : base(BookingErrors.InvalidResource) { }
    }
}
