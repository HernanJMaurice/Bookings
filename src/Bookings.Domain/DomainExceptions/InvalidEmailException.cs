namespace Bookings.Domain.DomainExceptions
{
    public sealed class InvalidEmailException : DomainException
    {
        public InvalidEmailException()
            : base(BookingErrors.InvalidEmail) { }
    }
}
