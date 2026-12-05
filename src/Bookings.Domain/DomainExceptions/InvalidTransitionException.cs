namespace Bookings.Domain.DomainExceptions
{
    public sealed class InvalidTransitionException : DomainException
    {
        public InvalidTransitionException()
            : base(BookingErrors.InvalidTransition) { }
    }
}
