namespace Bookings.Domain.DomainExceptions
{
    public abstract class DomainException : Exception
    {
        public string Code { get; }
        protected DomainException(DomainError error) : base(error.Message) {
            Code = error.Code;
        }
    }
}
