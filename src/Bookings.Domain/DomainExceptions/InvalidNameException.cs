namespace Bookings.Domain.DomainExceptions
{
    public sealed class InvalidNameException : DomainException
    {
        public InvalidNameException()
            : base(BookingErrors.InvalidName) { }
    }
}
