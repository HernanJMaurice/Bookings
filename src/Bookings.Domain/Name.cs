using Bookings.Domain.DomainExceptions;

namespace Bookings.Domain
{
    public sealed record Name
    {
        public const int MaxLength = 100;

        public string Value { get; }
        private Name(string value) => Value = value;
        public static Name Create(string value) {
            if (string.IsNullOrWhiteSpace(value) || value.Trim().Length > MaxLength) 
                throw new InvalidNameException();
            
            return new Name(value.Trim()); 
        }
    }
}
